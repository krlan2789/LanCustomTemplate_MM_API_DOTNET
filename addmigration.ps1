param (
    [Parameter(Mandatory = $true)][string]$ModuleName,
    [Parameter(Mandatory = $true)][string]$MigrationName
)

# Get script directory and compute paths
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$RootDir = Resolve-Path "$ScriptDir"

$ProjectPath = Join-Path $RootDir "Sources\Modules\$ModuleName`Module"
$OutputDir = Join-Path $ProjectPath "Infrastructure\Persistence\Migrations"
$StartupProject = Join-Path $RootDir "WebAPI"
$ContextName = "$ModuleName`DatabaseContext"

Write-Host "📦 Generating migration '$MigrationName' for context '$ContextName'..." -ForegroundColor Cyan

dotnet ef migrations add $MigrationName `
    --context $ContextName `
    --project $ProjectPath `
    --startup-project $StartupProject `
    --output-dir $OutputDir

Write-Host "✅ Migration added at $OutputDir" -ForegroundColor Green