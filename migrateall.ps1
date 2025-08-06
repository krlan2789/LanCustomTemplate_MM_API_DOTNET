# Define root location
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$RootDir = Resolve-Path "$ScriptDir"

# Define startup project path
$StartupProject = Join-Path $RootDir "WebAPI"

# Define module mapping
$modules = @(
  "User",
  "Credential",
  "Notification"
)

foreach ($module in $modules) {
    $context = $module "DatabaseContext"
    $projectPath = Join-Path $RootDir "Sources\Modules\$module`Module"

    Write-Host "🔄 Updating $context for module '$module'..." -ForegroundColor Cyan

    dotnet ef database update `
        --context $context `
        --project $projectPath `
        --startup-project $StartupProject
}

Write-Host "`n✅ All module databases updated successfully!" -ForegroundColor Green