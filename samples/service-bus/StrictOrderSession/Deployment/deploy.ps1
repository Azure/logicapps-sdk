[CmdletBinding()]
param(
    [string] $ResourceGroup,
    [string] $Location = 'eastus2'
)

$ErrorActionPreference = 'Stop'
$scenarioRoot = Split-Path -Parent $PSScriptRoot
$scenario = Split-Path -Leaf $scenarioRoot
$appRoot = Join-Path $scenarioRoot 'LogicApp'
if (-not $ResourceGroup) { $ResourceGroup = "rg-lasdk-sb-$($scenario.ToLower())" }

az group create --name $ResourceGroup --location $Location --output none
if ($LASTEXITCODE) { throw 'Resource group creation failed.' }

$outputs = az deployment group create `
    --resource-group $ResourceGroup `
    --template-file (Join-Path $PSScriptRoot 'main.bicep') `
    --parameters "@$(Join-Path $PSScriptRoot 'main.parameters.json')" `
    --query properties.outputs --output json | ConvertFrom-Json
if ($LASTEXITCODE) { throw 'Infrastructure deployment failed.' }
$logicAppName = $outputs.logicAppName.value

Push-Location $appRoot
try {
    dotnet build --configuration Release
    if ($LASTEXITCODE) { throw 'Build failed.' }
}
finally {
    Pop-Location
}

# The zip mirrors what the Logic Apps extension deploys: the project folder with lib/codeful, minus local-only files.
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$zipPath = Join-Path ([IO.Path]::GetTempPath()) "$scenario.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath }
$excluded = '^(bin|obj|\.vscode)([\\/]|$)|(^|[\\/])local\.settings\.json$'
$zip = [IO.Compression.ZipFile]::Open($zipPath, 'Create')
try {
    Get-ChildItem $appRoot -Recurse -File -Force | ForEach-Object {
        $relative = [IO.Path]::GetRelativePath($appRoot, $_.FullName)
        if ($relative -notmatch $excluded -and $relative -notmatch '\.(cs|csproj)$') {
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $_.FullName, $relative.Replace('\', '/'))
        }
    }
}
finally {
    $zip.Dispose()
}

az functionapp deployment source config-zip --resource-group $ResourceGroup --name $logicAppName --src $zipPath --output none
if ($LASTEXITCODE) { throw 'Zip deployment failed.' }

Write-Host "Deployed '$scenario' to Logic App '$logicAppName' in resource group '$ResourceGroup'."
