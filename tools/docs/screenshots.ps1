# Renders the screenshots of the documentation site into docs/site/public/images/{en,ja}/<name>.png.
#   ./tools/docs/screenshots.ps1
# The pictures are drawn by the WinForms control with a fixed clock (tools/docs/screenshots/Program.cs),
# so running this again only changes the files when the controls draw differently. Add a picture there.
$ErrorActionPreference = "Stop"
$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$project = Join-Path $PSScriptRoot "screenshots\Screenshots.csproj"

dotnet build $project -c Release -nologo -v q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& (Join-Path $PSScriptRoot "screenshots\bin\Release\net48\Screenshots.exe") (Join-Path $root "docs\site\public\images")
exit $LASTEXITCODE
