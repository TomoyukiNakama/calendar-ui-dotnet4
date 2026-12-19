# Installation

This page takes you from nothing to a project that references CalendarUI.

The packages are distributed **only on GitHub Releases**. They are not on nuget.org, so you download the files,
put them in a folder, and tell NuGet to use that folder as a package source. There are three steps:

1. Download the `.nupkg` files from [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) into one folder.
2. Register that folder as a package source.
3. Add the package to your project.

## Which packages you need

| Your UI | Package to add | Needed with it |
|---|---|---|
| Avalonia | `CalendarUI.Avalonia` | `CalendarUI.Core`, Avalonia 11.3.x |
| WinForms | `CalendarUI.WinForms` | `CalendarUI.Core` |
| WPF | `CalendarUI.Wpf` (since v1.2) | `CalendarUI.Core` |

- Every UI package depends on `CalendarUI.Core`. You add only the UI package to your project and `CalendarUI.Core`
  comes in automatically, but **the `.nupkg` of `CalendarUI.Core` must be in the same folder**.
- The project must target .NET Framework 4.8.
- The Avalonia package works with Avalonia **11.3.x**. Avalonia 12 and later do not support .NET Framework, so
  `CalendarUI.Avalonia` limits its Avalonia dependency to versions below 12. Avalonia itself comes from nuget.org.
- The WinForms and WPF packages need no other package.

## 1. Download the packages

1. Open the [Releases page](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases).
2. Open "Assets" of the newest release (it carries the "Latest" mark). At the time of writing this is v1.4.0.
3. Download the package of your UI and `CalendarUI.Core`. For WinForms these are
   `CalendarUI.WinForms.<version>.nupkg` and `CalendarUI.Core.<version>.nupkg`. Both must have the same version.
4. Put the files into one folder. This page uses `C:\packages\CalendarUI`.

The assets also contain `.snupkg` files. They hold debugging symbols (PDB). The library works without them, so you
do not need to download them.

::: info Versions
Released so far: v1.1.0, v1.2.0 and v1.4.0. There was no separate v1.3 release; features marked "since v1.3" in this
documentation are in the 1.4.0 packages. A feature marked as newer than the latest release can be used by
building the packages from source, as described at the end of this page.
:::

## 2. Register the folder and add the package

The steps depend on the kind of project you have.

- The project file starts with `<Project Sdk="Microsoft.NET.Sdk">` and lists packages as `PackageReference`:
  use the dotnet CLI.
- The project was created from a Visual Studio template with "(.NET Framework)" in its name and uses
  `packages.config`: use Visual Studio.

In both cases you can instead put the setting into your repository and share it with your team; see
"A nuget.config in your repository" below.

### With the dotnet CLI (PackageReference projects)

1. Register the folder as a package source. This is stored in the user settings of the PC, so you do it once.

   ```powershell
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   ```

2. Check that it worked. The list must contain `CalendarUI`.

   ```powershell
   dotnet nuget list source
   ```

3. In the folder of your project (`.csproj`), add the package of your UI. Run one of these lines.

   ```powershell
   dotnet add package CalendarUI.Avalonia     # Avalonia
   dotnet add package CalendarUI.WinForms     # WinForms
   dotnet add package CalendarUI.Wpf          # WPF
   ```

   Without a version, the newest one in the folder is taken. A line like this is added to the `.csproj`
   (`Version` is the version that was installed):

   ```xml
   <PackageReference Include="CalendarUI.WinForms" Version="..." />
   ```

4. Build and check that there are no errors.

   ```powershell
   dotnet build
   ```

### With Visual Studio (packages.config projects)

1. In the Visual Studio menu open "Tools" → "Options".
2. Select "NuGet Package Manager" → "Package Sources".
3. Press the "+" button at the top right, enter `CalendarUI` as "Name" and `C:\packages\CalendarUI` as "Source",
   press "Update", then close with "OK".
4. In Solution Explorer, right-click the project and open "Manage NuGet Packages".
5. At the top right, select `CalendarUI` as "Package source".
6. On the "Browse" tab, select `CalendarUI.WinForms` (or `CalendarUI.Wpf`).
7. Choose the newest version under "Version" and press "Install". `CalendarUI.Core` is installed with it.
8. Build and check that there are no errors.

Use the Avalonia package in a `PackageReference` project; the steps are in [Quick start: Avalonia](avalonia.md).

### A nuget.config in your repository

Instead of registering the source on every PC, put a `nuget.config` next to your solution (`.sln`). The package source
then works for everyone who gets the repository. The `.nupkg` files go into the repository too.

1. Create a folder `local-packages` in the solution folder and put the downloaded `.nupkg` files into it.

   ```text
   MyApp.sln
   nuget.config
   local-packages\
     CalendarUI.Core.<version>.nupkg
     CalendarUI.WinForms.<version>.nupkg
   ```

2. Create `nuget.config` with this content. `value` is a path relative to the folder of `nuget.config`.

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <packageSources>
       <add key="CalendarUI" value="local-packages" />
     </packageSources>
   </configuration>
   ```

3. Add the package: step 3 of the dotnet CLI steps above, or steps 4 to 8 of the Visual Studio steps.

This only adds `CalendarUI` to the package sources you already have (nuget.org and others), so other packages are
found as before.

::: warning
Do not name the folder `packages`. In `packages.config` projects the `packages` folder of the solution is where
NuGet unpacks the packages.
:::

## Upgrading to a new version

1. Download the `.nupkg` files of the new version from
   [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) into the same folder: the UI package and
   `CalendarUI.Core`, both in the same version. The files of the old version may stay.
2. Update the package in your project.
   - **dotnet CLI**: run `dotnet add package CalendarUI.WinForms` (with the name of your UI package) again.
     The reference changes to the newest version.
   - **Visual Studio**: in "Manage NuGet Packages", open the "Updates" tab, select `CalendarUI` as the package source,
     select the `CalendarUI` package and press "Update".
3. Build and check that there are no errors.

What changed between the versions is listed in the [changelog](../more/changelog.md).

## Building the packages from source

To use something that is not released yet, build the packages from the repository. You need the .NET SDK and the
.NET Framework 4.8 development tools (the ".NET desktop development" workload of Visual Studio).

1. Get the repository.

   ```powershell
   git clone https://github.com/TomoyukiNakama/calendar-ui-dotnet4.git
   cd calendar-ui-dotnet4
   ```

2. Build, test and create the packages.

   ```powershell
   ./build.ps1 -Configuration Release -Pack
   ```

3. The `artifacts` folder now contains the `.nupkg` and `.snupkg` files of the four packages.
   Copy the `.nupkg` files into your package source folder (`C:\packages\CalendarUI`).
4. Continue with step 2 of "Upgrading to a new version".

When you rebuild a package with the **same version number** and replace it, NuGet keeps using the old copy it stored
on the PC. Delete the folders `calendarui.core`, `calendarui.winforms` and so on inside `%USERPROFILE%\.nuget\packages`,
then build again.

## When it does not work

For "package not found" (NU1101), NU1202 and similar errors, see [Troubleshooting](../more/troubleshooting.md).

## Next

Follow the quick start for your UI:

- [Quick start: Avalonia](avalonia.md)
- [Quick start: WinForms](winforms.md)
- [Quick start: WPF](wpf.md)
