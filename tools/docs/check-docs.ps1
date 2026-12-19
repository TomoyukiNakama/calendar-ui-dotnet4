# Checks the links of the Markdown documentation (README.md, docs/**/*.md). Exit code 1 when something is broken.
#   ./tools/docs/check-docs.ps1
# Checked:
#   - a relative link points to a file that exists, and its #anchor to a heading of that file
#   - a link to this repository on GitHub (.../blob/master/<path>) points to a file that exists here
#   - README.md has no relative links: it is packed into the NuGet packages, where they lead nowhere
# Links to other sites are not fetched.
$ErrorActionPreference = "Stop"
$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$repository = "https://github.com/TomoyukiNakama/calendar-ui-dotnet4"

$files = @(Get-Item (Join-Path $root "README.md"))
$files += Get-ChildItem (Join-Path $root "docs") -Recurse -Filter *.md

# Markdown without code: fenced blocks and inline code are not links (line numbers are kept)
function Get-ProseLines([string]$path) {
    $inFence = $false
    foreach ($line in [IO.File]::ReadAllLines($path, [Text.Encoding]::UTF8)) {
        if ($line -match '^\s*(```|~~~)') { $inFence = -not $inFence; ""; continue }
        if ($inFence) { "" } else { $line -replace '`[^`]*`', '' }
    }
}

# The anchors GitHub generates for the headings of a file
$anchorCache = @{}
function Get-Anchors([string]$path) {
    if ($anchorCache.ContainsKey($path)) { return ,$anchorCache[$path] }
    $anchors = New-Object "System.Collections.Generic.HashSet[string]"
    $inFence = $false
    foreach ($line in [IO.File]::ReadAllLines($path, [Text.Encoding]::UTF8)) {
        if ($line -match '^\s*(```|~~~)') { $inFence = -not $inFence; continue }
        if ($inFence) { continue }
        foreach ($m in [regex]::Matches($line, '<a\s+(?:id|name)="([^"]+)"')) { [void]$anchors.Add($m.Groups[1].Value) }
        if ($line -notmatch '^#{1,6}\s+(.+?)\s*#*\s*$') { continue }
        $text = $Matches[1] -replace '\[([^\]]*)\]\([^)]*\)', '$1'              # link text only
        $slug = ($text.ToLowerInvariant() -replace '[^\p{L}\p{N}\p{M}_\- ]', '') -replace ' ', '-'
        $candidate = $slug
        $n = 0
        while (-not $anchors.Add($candidate)) { $n++; $candidate = "$slug-$n" }  # repeated headings get -1, -2, ...
    }
    $anchorCache[$path] = $anchors
    return ,$anchors
}

$problems = New-Object "System.Collections.Generic.List[string]"
$count = 0

foreach ($file in $files) {
    $relative = $file.FullName.Substring($root.Length + 1).Replace("\", "/")
    $number = 0
    foreach ($line in Get-ProseLines $file.FullName) {
        $number++
        foreach ($match in [regex]::Matches($line, '!?\[[^\]]*\]\(\s*<?([^)\s>]+)>?(?:\s+"[^"]*")?\s*\)')) {
            $target = $match.Groups[1].Value
            $count++
            $where = "${relative}:${number}: $target"

            if ($target.StartsWith("$repository/blob/master/") -or $target.StartsWith("$repository/tree/master/")) {
                $path = ($target.Substring($repository.Length) -replace '^/(blob|tree)/master/', '') -replace '#.*$', ''
                if (-not (Test-Path (Join-Path $root ([Uri]::UnescapeDataString($path))))) { $problems.Add("$where  (no such file in the repository)") }
                continue
            }
            if ($target -match '^[a-z][a-z0-9+.-]*:') { continue }                # other sites, mailto: ...

            if ($relative -eq "README.md" -and -not $target.StartsWith("#")) {
                $problems.Add("$where  (README.md is packed into the NuGet packages: use $repository/blob/master/...)")
                continue
            }

            $path, $anchor = $target -split '#', 2
            $full = if ($path) { Join-Path $file.DirectoryName ([Uri]::UnescapeDataString($path)) } else { $file.FullName }
            if (-not (Test-Path $full)) { $problems.Add("$where  (file not found)"); continue }
            if ($anchor -and (Test-Path $full -PathType Leaf) -and $full -like "*.md") {
                $anchors = Get-Anchors (Resolve-Path $full).Path
                if (-not $anchors.Contains([Uri]::UnescapeDataString($anchor).ToLowerInvariant())) { $problems.Add("$where  (no heading for #$anchor)") }
            }
        }
    }
}

if ($problems.Count) {
    $problems
    "$($problems.Count) broken link(s) in $($files.Count) files."
    exit 1
}
"Documentation links OK ($count links in $($files.Count) files)."
exit 0
