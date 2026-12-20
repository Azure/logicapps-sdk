#requires -Version 7
# Copyright (c) Microsoft Corporation. All rights reserved.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$workflowsUri = 'https://example.invalid/workflows'
$Workflow = 'sample'
$start = [DateTime]::UtcNow

function global:Invoke-TestAzureCli {
    if ($args[0] -eq 'account') { return 'test-token' }
    if ($args[1] -eq 'list') { return 'test-account' }
    'https://example.invalid/'
}

Set-Alias -Name az -Value Invoke-TestAzureCli -Scope Script

function Invoke-RestMethod {
    param($Uri, $Headers, $Method, $ContentType, $Body, $ResponseHeadersVariable)
    $script:Calls.Add($Uri)
    if ($script:Mode -eq 'failure') { throw 'Expected transport failure.' }
    if ($script:Mode -like 'cosmos*') {
        $index = $script:Calls.Count - 1
        if ($index -eq 1 -and $Headers['x-ms-continuation'] -ne 'next-documents') {
            throw 'Missing Cosmos continuation.'
        }
        $responseHeaders = $index -eq 0 ? @{ 'x-ms-continuation' = 'next-documents' } : @{}
        Set-Variable -Name $ResponseHeadersVariable -Value $responseHeaders -Scope 1
        $id = "$testId-$index"
        $total = $ClaimCheck ? 9.99 : ($index + 1) * 9.99
        if ($script:Mode -eq 'cosmos-bad-total') { $total = 0 }
        if ($script:Mode -eq 'cosmos-bad-id') { $id = 'another-test-0' }
        if ($script:Mode -eq 'cosmos-bad-index') { $id = "$testId-2" }
        return @{ Documents = @(@{ id = $id; total = $total; processedAtUtc = [DateTime]::UtcNow.ToString('o') }) }
    }
    if ($Uri -eq 'next-page') {
        return @{ value = @(@{ properties = @{ status = $script:Mode } }); nextLink = $null }
    }

    return @{ value = @(); nextLink = 'next-page' }
}

foreach ($scenario in 'ParallelProcessing', 'LimitConcurrentRuns', 'LongRunningPeekLock', 'ClaimCheck', 'StrictOrderSession') {
    $file = Join-Path $root "samples\service-bus\$scenario\Deployment\perf-test.ps1"
    $tokens = $null
    $errors = $null
    $ast = [Management.Automation.Language.Parser]::ParseFile($file, [ref]$tokens, [ref]$errors)
    if ($errors) { throw "Runner parse failed: '$scenario'." }
    $function = $ast.FindAll({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq 'Test-RunsActive' }, $true)
    if ($function.Count -ne 1) { throw "Missing active-run check: '$scenario'." }
    Invoke-Expression $function[0].Extent.Text
    function Invoke-WithRetry { param([scriptblock]$Action) & $Action }

    foreach ($script:Mode in 'Running', 'Waiting', 'Accepted', 'Succeeded') {
        $script:Calls = [Collections.Generic.List[string]]::new()
        $actual = Test-RunsActive @{}
        if ($actual -ne ($script:Mode -ne 'Succeeded')) { throw "Active-run pagination failed: '$scenario', '$script:Mode'." }
        if ($script:Calls.Count -ne 2 -or $script:Calls[0] -notmatch 'startTime ge') { throw "Unbounded or incomplete active-run query: '$scenario'." }
    }

    $script:Mode = 'failure'
    $failed = $false
    try { Test-RunsActive @{} | Out-Null } catch { $failed = $_.Exception.Message -eq 'Expected transport failure.' }
    if (-not $failed) { throw "Transport failure was hidden: '$scenario'." }
    $storedOrders = $ast.FindAll({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq 'Get-StoredOrders' }, $true)
    if ($storedOrders.Count -ne 1) { throw "Missing stored-order check: '$scenario'." }
    if ($storedOrders[0].Parent -ne $ast.EndBlock) { throw "Stored-order check is not in runner scope: '$scenario'." }
    Invoke-Expression $storedOrders[0].Extent.Text
    $testId = 'runner'
    $messageCount = 2
    foreach ($ClaimCheck in $false, $true) {
        $script:Mode = 'cosmos'
        $script:Calls = [Collections.Generic.List[string]]::new()
        $orders = @(Get-StoredOrders)
        if ($orders.Count -ne 2 -or $orders[1].id -ne 'runner-1') { throw "Cosmos pagination failed: '$scenario'." }
    }
    foreach ($script:Mode in 'cosmos-bad-total', 'cosmos-bad-id', 'cosmos-bad-index') {
        $script:Calls = [Collections.Generic.List[string]]::new()
        $failed = $false
        try { Get-StoredOrders | Out-Null } catch { $failed = $_.Exception.Message -like 'Stored order*' }
        if (-not $failed) { throw "Invalid stored content was accepted: '$scenario', '$script:Mode'." }
    }
    if (-not $ast.Find({ param($node) $node -is [Management.Automation.Language.TryStatementAst] -and $node.Finally }, $true)) {
        throw "Missing monitor cleanup: '$scenario'."
    }

    if ($scenario -eq 'StrictOrderSession') {
        $orderCheck = $ast.FindAll({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq 'Get-SessionOrderViolations' }, $true)
        if ($orderCheck.Count -ne 1) { throw 'Missing session order check.' }
        if ($orderCheck[0].Parent -ne $ast.EndBlock) { throw 'Session order check is not in runner scope.' }
        Invoke-Expression $orderCheck[0].Extent.Text
        $ordered = @(0..5 | ForEach-Object { @{ id = "runner-$_"; processedAtUtc = $start.AddSeconds($_).ToString('o') } })
        if ((Get-SessionOrderViolations $ordered 2) -ne 0) { throw 'Valid session order was rejected.' }
        $ordered[2].processedAtUtc = $start.AddSeconds(-1).ToString('o')
        if ((Get-SessionOrderViolations $ordered 2) -ne 1) { throw 'Out-of-order processing was accepted.' }
        $ordered[2].processedAtUtc = $null
        $failed = $false
        try { Get-SessionOrderViolations $ordered 2 | Out-Null } catch { $failed = $_.Exception.Message -like '*has no processing timestamp*' }
        if (-not $failed) { throw 'A missing processing timestamp was accepted.' }
    }

    Write-Host "Passed runner regression cases: $scenario"
}
