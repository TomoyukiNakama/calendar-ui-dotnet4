# Lists the public API of the built libraries, as the facts to write documentation from.
#   ./tools/docs/api-surface.ps1                         all four libraries
#   ./tools/docs/api-surface.ps1 -Project Wpf            one library (Core, Avalonia, WinForms, Wpf)
#   ./tools/docs/api-surface.ps1 -Type EventCalendar     only types whose name matches (wildcards allowed)
#   ./tools/docs/api-surface.ps1 -Undocumented           only what has no XML documentation comment
#   ./tools/docs/api-surface.ps1 -Summary                counts per library only
# Members marked "!" have no XML documentation comment (so no IntelliSense text for the user). The build fails on a
# missing comment (CS1591), so there should be none, except overrides of Equals / GetHashCode / ToString, which are not listed.
# Build first (./build.ps1): the script reads src/<project>/bin/<Configuration>.
param(
    [string[]]$Project = @("Core", "Avalonia", "WinForms", "Wpf"),
    [string]$Configuration = "Debug",
    [string]$Type = "*",
    [switch]$Undocumented,
    [switch]$Summary
)
$ErrorActionPreference = "Stop"

# The libraries are .NET Framework assemblies: reflect over them in Windows PowerShell (5.1), not in pwsh.
if ($PSVersionTable.PSEdition -eq "Core") {
    $forward = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $PSCommandPath,
        "-Project", ($Project -join ","), "-Configuration", $Configuration, "-Type", $Type)
    if ($Undocumented) { $forward += "-Undocumented" }
    if ($Summary) { $forward += "-Summary" }
    & "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" @forward
    exit $LASTEXITCODE
}
$Project = $Project | ForEach-Object { $_ -split "," }
foreach ($name in $Project) {
    if ($name -notin "Core", "Avalonia", "WinForms", "Wpf") { throw "Unknown project '$name' (Core, Avalonia, WinForms, Wpf)." }
}
$root = Resolve-Path (Join-Path $PSScriptRoot "..\..")

$aliases = @{
    "System.Void" = "void"; "System.Boolean" = "bool"; "System.Int32" = "int"; "System.Int64" = "long"
    "System.Double" = "double"; "System.Single" = "float"; "System.String" = "string"; "System.Object" = "object"
}

function Format-TypeName([Type]$t) {
    if ($t.IsByRef) { return "ref " + (Format-TypeName $t.GetElementType()) }
    if ($t.IsArray) { return (Format-TypeName $t.GetElementType()) + "[]" }
    if ($t.IsGenericParameter) { return $t.Name }
    $underlying = [Nullable]::GetUnderlyingType($t)
    if ($underlying) { return (Format-TypeName $underlying) + "?" }
    if ($t.IsGenericType) {
        $name = $t.Name -replace '`\d+$', ''
        $arguments = ($t.GetGenericArguments() | ForEach-Object { Format-TypeName $_ }) -join ", "
        return "$name<$arguments>"
    }
    if ($t.FullName -and $aliases.ContainsKey($t.FullName)) { return $aliases[$t.FullName] }
    if ($t.IsNested) { return (Format-TypeName $t.DeclaringType) + "." + $t.Name }
    return $t.Name
}

function Format-Parameters($parameters) {
    ($parameters | ForEach-Object {
        $text = (Format-TypeName $_.ParameterType) + " " + $_.Name
        if ($_.IsOptional) { $text += " = ..." }
        $text
    }) -join ", "
}

function Get-TypeKind([Type]$t) {
    if ($t.IsEnum) { return "enum" }
    if ($t.IsInterface) { return "interface" }
    if ($t.IsValueType) { return "struct" }
    if ($t.BaseType -and $t.BaseType.FullName -eq "System.MulticastDelegate") { return "delegate" }
    if ($t.IsAbstract -and $t.IsSealed) { return "static class" }
    return "class"
}

# Overrides of object's members and what the compiler generates for records say nothing a user needs to read
$generated = "Equals", "GetHashCode", "ToString", "Deconstruct"
$flags = [Reflection.BindingFlags]"Public, Instance, Static, DeclaredOnly"
$exit = 0

foreach ($name in $Project) {
    $directory = Get-ChildItem (Join-Path $root "src\CalendarUI.$name\bin\$Configuration") -Directory -ErrorAction SilentlyContinue |
        Select-Object -First 1
    $dll = if ($directory) { Join-Path $directory.FullName "CalendarUI.$name.dll" }
    if (-not $dll -or -not (Test-Path $dll)) {
        Write-Warning "CalendarUI.$name is not built for $Configuration (run ./build.ps1)."
        $exit = 1
        continue
    }

    # Member ids that have a documentation comment (the .xml next to the assembly is what IntelliSense shows)
    $documented = New-Object "System.Collections.Generic.HashSet[string]"
    $xml = [IO.Path]::ChangeExtension($dll, ".xml")
    if (Test-Path $xml) {
        foreach ($member in ([xml](Get-Content $xml -Raw -Encoding UTF8)).doc.members.member) {
            $id = $member.name
            [void]$documented.Add($id)
            # Any overload counts, and a generic method is M:Type.Name``1(...)
            if ($id.StartsWith("P:")) { [void]$documented.Add(($id -replace '\(.*$', '')) }   # an indexer is P:Type.Item(...)
            if ($id.StartsWith("M:")) { [void]$documented.Add((($id -replace '\(.*$', '') -replace '``\d+$', '')) }
        }
    }

    $assembly = [Reflection.Assembly]::LoadFrom($dll)
    try { $types = $assembly.GetExportedTypes() }
    catch [Reflection.ReflectionTypeLoadException] { $types = $_.Exception.Types | Where-Object { $_ -and $_.IsVisible } }

    $total = 0
    $missing = 0
    $lines = New-Object "System.Collections.Generic.List[string]"

    foreach ($t in ($types | Where-Object { $_.Name -like $Type -and $_.Namespace -ne "CompiledAvaloniaXaml" } | Sort-Object FullName)) {
        $typeId = $t.FullName.Replace("+", ".")
        $entries = New-Object "System.Collections.Generic.List[object]"

        if ($t.IsEnum) {
            foreach ($value in [Enum]::GetNames($t)) { $entries.Add(@("F:$typeId.$value", $value)) }
        }
        elseif ((Get-TypeKind $t) -ne "delegate") {
            foreach ($c in $t.GetConstructors($flags) | Where-Object { -not $_.IsStatic }) {
                # A constructor the compiler adds has no comment of its own: the type's one is shown
                if ($c.GetParameters().Count -eq 0 -and -not $documented.Contains("M:$typeId.#ctor")) { continue }
                $entries.Add(@("M:$typeId.#ctor", "new $(Format-TypeName $t)($(Format-Parameters $c.GetParameters()))"))
            }
            foreach ($p in $t.GetProperties($flags) | Sort-Object Name) {
                $accessors = @()
                if ($p.GetGetMethod()) { $accessors += "get;" }
                if ($p.GetSetMethod()) { $accessors += "set;" }
                $static = if (($p.GetAccessors($false) | Select-Object -First 1).IsStatic) { "static " } else { "" }
                $entries.Add(@("P:$typeId.$($p.Name)", "$static$(Format-TypeName $p.PropertyType) $($p.Name) { $($accessors -join ' ') }"))
            }
            foreach ($e in $t.GetEvents($flags) | Sort-Object Name) {
                $entries.Add(@("E:$typeId.$($e.Name)", "event $(Format-TypeName $e.EventHandlerType) $($e.Name)"))
            }
            foreach ($m in $t.GetMethods($flags) | Where-Object { -not $_.IsSpecialName -and $_.Name -notmatch '^<' -and $_.Name -notin $generated } | Sort-Object Name) {
                $static = if ($m.IsStatic) { "static " } else { "" }
                $generic = if ($m.IsGenericMethod) { "<" + (($m.GetGenericArguments() | ForEach-Object Name) -join ", ") + ">" } else { "" }
                $entries.Add(@("M:$typeId.$($m.Name)", "$static$(Format-TypeName $m.ReturnType) $($m.Name)$generic($(Format-Parameters $m.GetParameters()))"))
            }
            foreach ($f in $t.GetFields($flags) | Where-Object { -not $_.IsSpecialName } | Sort-Object Name) {
                $kind = if ($f.IsLiteral) { "const " } elseif ($f.IsStatic) { "static " } else { "" }
                $entries.Add(@("F:$typeId.$($f.Name)", "$kind$(Format-TypeName $f.FieldType) $($f.Name)"))
            }
        }

        $typeDocumented = $documented.Contains("T:$typeId")
        $total += 1 + $entries.Count
        if (-not $typeDocumented) { $missing++ }
        $body = New-Object "System.Collections.Generic.List[string]"
        foreach ($entry in $entries) {
            $has = $documented.Contains($entry[0])
            if (-not $has) { $missing++ }
            if ($Undocumented -and $has) { continue }
            $body.Add(("  {0} {1}" -f $(if ($has) { " " } else { "!" }), $entry[1]))
        }
        if ($Undocumented -and $typeDocumented -and $body.Count -eq 0) { continue }

        $base = if ($t.BaseType -and $t.BaseType.FullName -notin "System.Object", "System.ValueType", "System.Enum", "System.MulticastDelegate") {
            " : " + (Format-TypeName $t.BaseType)
        } else { "" }
        $lines.Add("")
        $lines.Add(("{0} {1} {2}{3}   [{4}]" -f $(if ($typeDocumented) { " " } else { "!" }), (Get-TypeKind $t), (Format-TypeName $t), $base, $t.Namespace))
        $lines.AddRange($body)
    }

    $percent = if ($total) { [math]::Round(100 * ($total - $missing) / $total) } else { 100 }
    "## CalendarUI.$name  ($total public types and members, $missing without a documentation comment, $percent% documented)"
    if (-not $Summary) { $lines; "" }
}

exit $exit
