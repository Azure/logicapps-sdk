#requires -Version 7
<#
.SYNOPSIS
Sends order messages to a deployed sample and measures how long the app takes to process them.
.DESCRIPTION
Run deploy.ps1 first. Your account needs Azure Service Bus Data Sender on the namespace, and for -ClaimCheck,
Storage Blob Data Contributor on the storage account. Every message starts one process-order run, so the script
counts those runs and reports when all of them finish.
#>
param(
    [string]$ResourceGroup = 'rg-lasdk-sb-parallelprocessing',
    [string]$Workflow = 'orders-auto-complete',
    [string]$Queue = 'orders',
    [int]$MessageCount = 1000,
    [int]$SessionCount = 0,
    [switch]$ClaimCheck = $false,
    [int]$TimeoutMinutes = 60
)

$ErrorActionPreference = 'Stop'
$subscription = az account show --query id -o tsv
$app = az resource list -g $ResourceGroup --resource-type Microsoft.Web/sites --query "[0].name" -o tsv
$namespace = az servicebus namespace list -g $ResourceGroup --query "[0].name" -o tsv
$workflowsUri = "https://management.azure.com/subscriptions/$subscription/resourceGroups/$ResourceGroup/providers/Microsoft.Web/sites/$app/hostruntime/runtime/webhooks/workflow/api/management/workflows"
$testId = [guid]::NewGuid().ToString('N').Substring(0, 8)
$regions = 'east', 'west', 'north', 'south'

function Get-Order([int]$Index) {
    @{ orderId = "$testId-$Index"; region = $regions[$Index % 4]; quantity = 1 + $Index % 5; unitPrice = 9.99 } | ConvertTo-Json -Compress
}

function Get-Runs([string]$Name, [DateTime]$Since) {
    $runs = @()
    $armHeaders = @{ Authorization = "Bearer $(az account get-access-token --resource https://management.azure.com --query accessToken -o tsv)" }
    $uri = "$workflowsUri/$Name/runs?api-version=2018-11-01&`$top=250&`$filter=startTime ge $($Since.ToString('yyyy-MM-ddTHH:mm:ssZ'))"
    while ($uri) {
        for ($attempt = 1; ; $attempt++) {
            try { $page = Invoke-RestMethod -Uri $uri -Headers $armHeaders; break }
            catch { if ($attempt -ge 8) { throw }; Start-Sleep -Seconds (5 * $attempt) }
        }
        $runs += $page.value
        $uri = $page.nextLink
    }

    $runs
}

if ($ClaimCheck) {
    $storage = az storage account list -g $ResourceGroup --query "[0].name" -o tsv
    $payloads = Join-Path ([IO.Path]::GetTempPath()) "claims-$testId"
    New-Item -ItemType Directory -Path $payloads | Out-Null
    0..($MessageCount - 1) | ForEach-Object { Set-Content -Path (Join-Path $payloads "$testId-$_.json") -Value (Get-Order $_) -NoNewline }
    az storage blob upload-batch --account-name $storage --auth-mode login -d claims -s $payloads --output none
    if ($LASTEXITCODE) { throw 'Payload upload failed.' }
    Remove-Item $payloads -Recurse
}

$token = az account get-access-token --resource https://servicebus.azure.net --query accessToken -o tsv
$headers = @{ Authorization = "Bearer $token" }
$sendUri = "https://$namespace.servicebus.windows.net/$Queue/messages"

$start = [DateTime]::UtcNow
for ($offset = 0; $offset -lt $MessageCount; $offset += 500) {
    $batch = foreach ($index in $offset..([Math]::Min($offset + 500, $MessageCount) - 1)) {
        $properties = @{ MessageId = "$testId-$index"; ContentType = 'application/json' }
        if ($SessionCount -gt 0) { $properties.SessionId = "$testId-s$($index % $SessionCount)" }
        $body = $ClaimCheck ? (@{ container = 'claims'; blobName = "$testId-$index.json" } | ConvertTo-Json -Compress) : (Get-Order $index)
        @{ Body = $body; BrokerProperties = $properties }
    }

    Invoke-RestMethod -Method Post -Uri $sendUri -Headers $headers -ContentType 'application/vnd.microsoft.servicebus.json' -Body (ConvertTo-Json -InputObject @($batch) -Depth 5) | Out-Null
}

$sent = [DateTime]::UtcNow
Write-Host "Sent $MessageCount messages to '$Queue' in $([int]($sent - $start).TotalSeconds) s."

$deadline = $start.AddMinutes($TimeoutMinutes)
do {
    Start-Sleep -Seconds 20
    $children = @(Get-Runs 'process-order' $start)
    $parents = @(Get-Runs $Workflow $start)
    $done = @($children | Where-Object { $_.properties.status -ne 'Running' })
    $running = @($children + $parents | Where-Object { $_.properties.status -eq 'Running' }).Count
    Write-Host "process-order runs finished: $($done.Count) / $MessageCount. Runs still running: $running."
} while (($done.Count -lt $MessageCount -or $running -gt 0) -and [DateTime]::UtcNow -lt $deadline)

$ends = $children + $parents | Where-Object { $_.properties.endTime } | ForEach-Object { ([DateTime]$_.properties.endTime).ToUniversalTime() }
$lastEnd = ($ends | Measure-Object -Maximum).Maximum
$seconds = ($lastEnd - $start).TotalSeconds
$durations = $done | Where-Object { $_.properties.endTime } | ForEach-Object { (([DateTime]$_.properties.endTime) - ([DateTime]$_.properties.startTime)).TotalMilliseconds } | Sort-Object
$queueCounts = az servicebus queue show -g $ResourceGroup --namespace-name $namespace -n $Queue --query countDetails | ConvertFrom-Json

[pscustomobject]@{
    Workflow = $Workflow
    Messages = $MessageCount
    ChildRunsSucceeded = @($done | Where-Object { $_.properties.status -eq 'Succeeded' }).Count
    ChildRunsFailed = @($done | Where-Object { $_.properties.status -ne 'Succeeded' }).Count
    ParentRuns = $parents.Count
    ParentRunsFailed = @($parents | Where-Object { $_.properties.status -notin 'Succeeded', 'Running' }).Count
    SendSeconds = [Math]::Round(($sent - $start).TotalSeconds, 1)
    EndToEndSeconds = [Math]::Round($seconds, 1)
    MessagesPerSecond = [Math]::Round($done.Count / $seconds, 1)
    ChildRunP50Ms = $durations ? [int]$durations[[int]($durations.Count * 0.5)] : $null
    ChildRunP95Ms = $durations ? [int]$durations[[Math]::Min([int]($durations.Count * 0.95), $durations.Count - 1)] : $null
    ActiveLeft = $queueCounts.activeMessageCount
    DeadLettered = $queueCounts.deadLetterMessageCount
}

