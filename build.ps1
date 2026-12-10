# Build and test the whole solution (CI equivalent).
#   ./build.ps1               Debug build + all tests
#   ./build.ps1 -Configuration Release
param([string]$Configuration = "Debug")
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

dotnet build CalendarUI.sln -c $Configuration
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test CalendarUI.sln -c $Configuration --no-build
exit $LASTEXITCODE
