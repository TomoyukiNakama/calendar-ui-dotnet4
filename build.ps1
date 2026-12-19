# Build and test the whole solution and check the documentation links (CI equivalent).
#   ./build.ps1               Debug build + all tests
#   ./build.ps1 -Configuration Release
#   ./build.ps1 -Configuration Release -Pack    also creates the NuGet packages in artifacts/
param([string]$Configuration = "Debug", [switch]$Pack)
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

dotnet build CalendarUI.sln -c $Configuration
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test CalendarUI.sln -c $Configuration --no-build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# Broken links in README.md / docs (tools/docs/check-docs.ps1)
& "$PSScriptRoot/tools/docs/check-docs.ps1"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if ($Pack) {
    dotnet pack CalendarUI.sln -c $Configuration --no-build -o artifacts
}
exit $LASTEXITCODE
