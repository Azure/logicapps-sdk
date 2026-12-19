#requires -Version 7
<#
.SYNOPSIS
Sends order messages to a deployed sample at a fixed rate and measures how the app processes them.
.DESCRIPTION
Run deploy.ps1 first. Your account needs Azure Service Bus Data Sender on the namespace, Reader on the resource
group, and for -ClaimCheck, Storage Blob Data Contributor on the storage account. Every message starts one
process-order run. The script sends at -RatePerSecond for -DurationMinutes, waits up to -DrainMinutes for the queue
and runs to finish, samples queue depth and instance count every 15 seconds, then counts the runs.
#>
param(
    [string]$ResourceGroup = 'rg-lasdk-sb-longrunningpeeklock',
    [string]$Workflow = 'long-running-settle-early',
    [string]$Queue = 'orders-early',
    [int]$RatePerSecond = 2,
    [double]$DurationMinutes = 5,
    [double]$DrainMinutes = 8,
    [int]$SessionCount = 0,
    [switch]$ClaimCheck = $false,
    [int[]]$PayloadSizesKB = @(1024, 2560, 5120)
)

$ErrorActionPreference = 'Stop'
$subscription = az account show --query id -o tsv
$app = az resource list -g $ResourceGroup --resource-type Microsoft.Web/sites --query "[0].name" -o tsv
$namespace = az servicebus namespace list -g $ResourceGroup --query "[0].name" -o tsv
$workflowsUri = "https://management.azure.com/subscriptions/$subscription/resourceGroups/$ResourceGroup/providers/Microsoft.Web/sites/$app/hostruntime/runtime/webhooks/workflow/api/management/workflows"
$testId = [guid]::NewGuid().ToString('N').Substring(0, 8)
$messageCount = [int]($RatePerSecond * $DurationMinutes * 60)
$regions = 'east', 'west', 'north', 'south'

function Get-Order([int]$Index) {
    @{ orderId = "$testId-$Index"; region = $regions[$Index % 4]; quantity = 1 + $Index % 5; unitPrice = 9.99 } | ConvertTo-Json -Compress
}

function Get-ArmHeaders {
    @{ Authorization = "Bearer $(az account get-access-token --resource https://management.azure.com --query accessToken -o tsv)" }
}

function Invoke-WithRetry([scriptblock]$Action) {
    for ($attempt = 1; ; $attempt++) {
        try { return & $Action }
        catch { if ($attempt -ge 8) { throw }; Start-Sleep -Seconds (3 * $attempt) }
    }
}

function Test-RunsActive([hashtable]$Headers) {
    foreach ($name in 'process-order', $Workflow) {
        $uri = "$workflowsUri/$name/runs?api-version=2018-11-01&`$top=1&`$filter=status eq 'Running'"
        if ((Invoke-WithRetry { Invoke-RestMethod -Uri $uri -Headers $Headers }).value.Count) { return $true }
    }

    $false
}

function Get-Runs([string]$Name, [DateTime]$From, [DateTime]$To, [hashtable]$Headers) {
    $windows = for ($time = $From; $time -lt $To; $time = $time.AddMinutes(1)) { $time }
    $windows | ForEach-Object -ThrottleLimit 8 -Parallel {
        $filter = "startTime ge $($_.ToString('yyyy-MM-ddTHH:mm:ssZ')) and startTime lt $($_.AddMinutes(1).ToString('yyyy-MM-ddTHH:mm:ssZ'))"
        $uri = "$using:workflowsUri/$using:Name/runs?api-version=2018-11-01&`$top=250&`$filter=$filter"
        while ($uri) {
            for ($attempt = 1; ; $attempt++) {
                try { $page = Invoke-RestMethod -Uri $uri -Headers $using:Headers; break }
                catch { if ($attempt -ge 8) { throw }; Start-Sleep -Seconds (5 * $attempt) }
            }

            $page.value | ForEach-Object { [pscustomobject]@{ Status = $_.properties.status; Start = $_.properties.startTime; End = $_.properties.endTime } }
            $uri = $page.nextLink
        }
    }
}

if ($ClaimCheck) {
    $storage = az storage account list -g $ResourceGroup --query "[0].name" -o tsv
    $blobUri = "https://$storage.blob.core.windows.net/claims"
    $storageToken = az account get-access-token --resource https://storage.azure.com --query accessToken -o tsv
    $storageHeaders = @{ Authorization = "Bearer $storageToken"; 'x-ms-version' = '2021-08-06'; 'x-ms-blob-type' = 'BlockBlob' }
    foreach ($size in $PayloadSizesKB) {
        $order = @{ orderId = "$testId-template-$size"; region = 'east'; quantity = 1; unitPrice = 9.99; padding = '' } | ConvertTo-Json -Compress
        $padding = 'x' * [Math]::Max(0, $size * 1024 - $order.Length)
        $body = $order.Replace('"padding":""', "`"padding`":`"$padding`"")
        Invoke-RestMethod -Method Put -Uri "$blobUri/$testId-template-$size.json" -Headers $storageHeaders -ContentType 'application/json' -Body $body | Out-Null
    }

    # NOTE: The workflow deletes each blob it reads, so every message needs its own copy.
    0..($messageCount - 1) | ForEach-Object -ThrottleLimit 32 -Parallel {
        $size = ($using:PayloadSizesKB)[$_ % ($using:PayloadSizesKB).Count]
        $headers = $using:storageHeaders + @{
            'x-ms-copy-source' = "$using:blobUri/$using:testId-template-$size.json"
            'x-ms-copy-source-authorization' = "Bearer $using:storageToken"
        }
        for ($attempt = 1; ; $attempt++) {
            try { Invoke-RestMethod -Method Put -Uri "$using:blobUri/$using:testId-$_.json" -Headers $headers | Out-Null; break }
            catch { if ($attempt -ge 5) { throw }; Start-Sleep -Seconds $attempt }
        }
    }

    Write-Host "Staged $messageCount payload blobs in '$storage/claims'."
}

$samples = [System.Collections.Concurrent.ConcurrentBag[object]]::new()
$stop = [System.Threading.ManualResetEventSlim]::new($false)
$monitor = Start-ThreadJob -ArgumentList $ResourceGroup, $app, $namespace, $Queue, $samples, $stop -ScriptBlock {
    param($ResourceGroup, $App, $Namespace, $Queue, $Samples, $Stop)
    do {
        $instances = @(az webapp list-instances -g $ResourceGroup -n $App -o json 2>$null | ConvertFrom-Json).Count
        $counts = az servicebus queue show -g $ResourceGroup --namespace-name $Namespace -n $Queue --query countDetails -o json 2>$null | ConvertFrom-Json
        $Samples.Add([pscustomobject]@{ Time = [DateTime]::UtcNow; Instances = $instances; Active = $counts.activeMessageCount })
    } while (-not $Stop.Wait(15000))
}

$sendUri = "https://$namespace.servicebus.windows.net/$Queue/messages"
$sbHeaders = @{ Authorization = "Bearer $(az account get-access-token --resource https://servicebus.azure.net --query accessToken -o tsv)" }
$start = [DateTime]::UtcNow
$sendErrors = 0
for ($second = 0; $second -lt $DurationMinutes * 60; $second++) {
    $first = $second * $RatePerSecond
    for ($offset = $first; $offset -lt $first + $RatePerSecond; $offset += 500) {
        $batch = foreach ($index in $offset..([Math]::Min($offset + 500, $first + $RatePerSecond) - 1)) {
            $properties = @{ MessageId = "$testId-$index"; ContentType = 'application/json' }
            if ($SessionCount -gt 0) { $properties.SessionId = "$testId-s$($index % $SessionCount)" }
            $body = $ClaimCheck ? (@{ container = 'claims'; blobName = "$testId-$index.json" } | ConvertTo-Json -Compress) : (Get-Order $index)
            @{ Body = $body; BrokerProperties = $properties }
        }

        $json = ConvertTo-Json -InputObject @($batch) -Depth 5
        try { Invoke-WithRetry { Invoke-RestMethod -Method Post -Uri $sendUri -Headers $sbHeaders -ContentType 'application/vnd.microsoft.servicebus.json' -Body $json | Out-Null } }
        catch { $sendErrors += $batch.Count; Write-Warning "Send failed: $($_.Exception.Message)" }
    }

    $wait = $start.AddSeconds($second + 1) - [DateTime]::UtcNow
    if ($wait -gt [TimeSpan]::Zero) { Start-Sleep -Milliseconds $wait.TotalMilliseconds }
    if ($second % 60 -eq 59) { Write-Host "Sent $($first + $RatePerSecond) messages in $([int]([DateTime]::UtcNow - $start).TotalSeconds) s." }
}

$sent = [DateTime]::UtcNow
Write-Host "Sent $messageCount messages to '$Queue' in $([int]($sent - $start).TotalSeconds) s. Draining for up to $DrainMinutes min."

$deadline = $sent.AddMinutes($DrainMinutes)
do {
    Start-Sleep -Seconds 30
    $armHeaders = Get-ArmHeaders
    $active = (az servicebus queue show -g $ResourceGroup --namespace-name $namespace -n $Queue --query countDetails.activeMessageCount -o tsv)
    $running = Test-RunsActive $armHeaders
    Write-Host "$([int]([DateTime]::UtcNow - $sent).TotalSeconds) s after send: active messages $active, runs still running: $running."
} while (($active -ne '0' -or $running) -and [DateTime]::UtcNow -lt $deadline)

$stop.Set()
$monitor | Wait-Job -Timeout 60 | Out-Null
$armHeaders = Get-ArmHeaders
$end = [DateTime]::UtcNow.AddMinutes(1)
$children = @(Get-Runs 'process-order' $start.AddMinutes(-1) $end $armHeaders | Where-Object { [DateTime]$_.Start -ge $start })
$parents = @(Get-Runs $Workflow $start.AddMinutes(-1) $end $armHeaders | Where-Object { [DateTime]$_.Start -ge $start })
$done = @($children | Where-Object { $_.Status -ne 'Running' -and $_.End })
$durations = $done | ForEach-Object { (([DateTime]$_.End) - ([DateTime]$_.Start)).TotalMilliseconds } | Sort-Object
$lastEnd = ($done + $parents | Where-Object End | ForEach-Object { ([DateTime]$_.End).ToUniversalTime() } | Measure-Object -Maximum).Maximum
$seconds = $lastEnd ? ($lastEnd - $start).TotalSeconds : $null
$perMinute = $done | Group-Object { ([DateTime]$_.End).ToUniversalTime().ToString('HH:mm') } | ForEach-Object { $_.Count / 60 } | Sort-Object -Descending
$queueCounts = az servicebus queue show -g $ResourceGroup --namespace-name $namespace -n $Queue --query countDetails | ConvertFrom-Json
$sampled = @($samples.ToArray() | Sort-Object Time)

[pscustomobject]@{
    Workflow = $Workflow
    RatePerSecond = $RatePerSecond
    MessagesSent = $messageCount - $sendErrors
    SendErrors = $sendErrors
    SendSeconds = [Math]::Round(($sent - $start).TotalSeconds, 1)
    ChildRuns = $children.Count
    ChildRunsSucceeded = @($done | Where-Object Status -eq 'Succeeded').Count
    ChildRunsFailed = @($done | Where-Object Status -ne 'Succeeded').Count
    ChildRunsRunning = $children.Count - $done.Count
    ParentRuns = $parents.Count
    ParentRunsFailed = @($parents | Where-Object { $_.Status -notin 'Succeeded', 'Running' }).Count
    EndToEndSeconds = $seconds ? [Math]::Round($seconds, 1) : $null
    MessagesPerSecond = $seconds ? [Math]::Round($done.Count / $seconds, 1) : $null
    PeakMinuteMessagesPerSecond = $perMinute ? [Math]::Round($perMinute[0], 1) : $null
    ChildRunP50Ms = $durations ? [int]$durations[[int]($durations.Count * 0.5)] : $null
    ChildRunP95Ms = $durations ? [int]$durations[[Math]::Min([int]($durations.Count * 0.95), $durations.Count - 1)] : $null
    PeakInstances = ($sampled | Measure-Object Instances -Maximum).Maximum
    PeakBacklog = ($sampled | Measure-Object Active -Maximum).Maximum
    ActiveLeft = $queueCounts.activeMessageCount
    DeadLettered = $queueCounts.deadLetterMessageCount
}
