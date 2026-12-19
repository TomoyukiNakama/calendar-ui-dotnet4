# Checks the links of the Markdown documentation (README.md, README.ja.md, src/*/README.md, docs/**/*.md). Exit code 1 when something is broken.
#   ./tools/docs/check-docs.ps1
# Checked:
#   - a relative link points to a file that exists, and its #anchor to a heading of that file
#   - a link to this repository on GitHub (.../blob/master/<path>) points to a file that exists here
#   - an image on raw.githubusercontent.com (.../master/<path>, the READMEs) points to a file that exists here
#   - a link to the published site (GitHub Pages) has its page in docs/site
#   - src/*/README.md have no relative links: they are packed into the NuGet packages, where they lead nowhere
#   - the documentation site (docs/site) has every page in both languages: <path>.md and ja/<path>.md
#   - in the site, a link that starts with / is a path of the site (docs/site/public/..., or a page)
# Links to other sites are not fetched.
$ErrorActionPreference = "Stop"
$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$repository = "https://github.com/TomoyukiNakama/calendar-ui-dotnet4"
$raw = "https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/"
$published = "https://tomoyukinakama.github.io/calendar-ui-dotnet4/"

$files = @(Get-Item (Join-Path $root "README.md"), (Join-Path $root "README.ja.md"))
$files += Get-Item (Join-Path $root "src\*\README.md")
$files += Get-ChildItem (Join-Path $root "docs") -Recurse -Filter *.md |
    Where-Object { $_.FullName -notmatch '\\(node_modules|\.vitepress)\\' }
$site = Join-Path $root "docs\site"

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
            if ($target.StartsWith($raw)) {
                if (-not (Test-Path (Join-Path $root ([Uri]::UnescapeDataString($target.Substring($raw.Length)))))) { $problems.Add("$where  (no such file in the repository)") }
                continue
            }
            if ($target.StartsWith($published)) {
                $page = Join-Path $root ("docs/site/" + ($target.Substring($published.Length) -replace '#.*$', ''))
                if (-not ((Test-Path "$page.md") -or (Test-Path (Join-Path $page "index.md")))) { $problems.Add("$where  (no such page in docs/site)") }
                continue
            }
            if ($target -match '^[a-z][a-z0-9+.-]*:') { continue }                # other sites, mailto: ...

            if ($relative -match "^src/[^/]+/README\.md$" -and -not $target.StartsWith("#")) {
                $problems.Add("$where  (this README is packed into the NuGet package: use $repository/blob/master/...)")
                continue
            }

            $path, $anchor = $target -split '#', 2
            $full = if ($path) { Join-Path $file.DirectoryName ([Uri]::UnescapeDataString($path)) } else { $file.FullName }
            if ($path.StartsWith("/") -and $file.FullName.StartsWith($site)) {
                # A path of the site: a file of public/, a page, or the index page of a folder
                $inSite = [Uri]::UnescapeDataString($path).TrimStart("/")
                $full = @((Join-Path $site "public\$inSite"), (Join-Path $site "$inSite.md"), (Join-Path $site "$inSite\index.md"), (Join-Path $site $inSite)) |
                    Where-Object { Test-Path $_ -PathType Leaf } | Select-Object -First 1
                if (-not $full) { $problems.Add("$where  (not in docs/site)"); continue }
            }
            if (-not (Test-Path $full)) { $problems.Add("$where  (file not found)"); continue }
            if ($anchor -and (Test-Path $full -PathType Leaf) -and $full -like "*.md") {
                $anchors = Get-Anchors (Resolve-Path $full).Path
                if (-not $anchors.Contains([Uri]::UnescapeDataString($anchor).ToLowerInvariant())) { $problems.Add("$where  (no heading for #$anchor)") }
            }
        }
    }
}

# Both languages of the site have the same pages
if (Test-Path $site) {
    $japanese = Join-Path $site "ja"
    $pages = Get-ChildItem $site -Recurse -Filter *.md |
        Where-Object { $_.FullName -notmatch '\\(node_modules|\.vitepress)\\' -and $_.FullName -ne (Join-Path $site "README.md") }
    foreach ($page in $pages) {
        $isJapanese = $page.FullName.StartsWith("$japanese\")
        $other = if ($isJapanese) { Join-Path $site $page.FullName.Substring($japanese.Length + 1) }
                 else { Join-Path $japanese $page.FullName.Substring($site.Length + 1) }
        if (-not (Test-Path $other)) {
            $problems.Add("docs/site: $($page.FullName.Substring($site.Length + 1).Replace('\', '/')) has no page in the other language")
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
