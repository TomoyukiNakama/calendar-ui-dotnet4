# Build and test the whole solution (CI equivalent).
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

if ($Pack) {
    dotnet pack CalendarUI.sln -c $Configuration --no-build -o artifacts
}
exit $LASTEXITCODE
