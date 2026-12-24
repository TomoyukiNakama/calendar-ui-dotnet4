# Installation

This page takes you from nothing to a project that references CalendarUI.

The packages are on [nuget.org](https://www.nuget.org/packages?q=CalendarUI). Add the package of your UI to your
project as you would any other NuGet package:

```powershell
dotnet add package CalendarUI.WinForms     # or CalendarUI.Avalonia, CalendarUI.Wpf
```

## Which package you need

| Your UI | Package to add | Comes in with it |
|---|---|---|
| Avalonia | [`CalendarUI.Avalonia`](https://www.nuget.org/packages/CalendarUI.Avalonia) | `CalendarUI.Core`, Avalonia 11.3.x |
| WinForms | [`CalendarUI.WinForms`](https://www.nuget.org/packages/CalendarUI.WinForms) | `CalendarUI.Core` |
| WPF | [`CalendarUI.Wpf`](https://www.nuget.org/packages/CalendarUI.Wpf) | `CalendarUI.Core` |

- Every UI package depends on `CalendarUI.Core`. You add only the UI package; `CalendarUI.Core` comes in
  automatically.
- The project must target .NET Framework 4.8 or .NET 10 (.NET 10 since v1.5). See [Which framework](#which-framework)
  below.
- The Avalonia package works with Avalonia **11.3.x**. Avalonia 12 and later do not support .NET Framework, so
  `CalendarUI.Avalonia` limits its Avalonia dependency to versions below 12. This is the same on .NET 10.
- The WinForms and WPF packages need no other package.

## Which framework

Since v1.5 the packages work in **.NET Framework 4.8** and **.NET 10** applications. One package serves both: it
contains a build for each framework, and NuGet picks the one that fits your project. The package names and the
install command are the same.

| Your UI | .NET Framework 4.8 | .NET 10 (since v1.5) |
|---|---|---|
| Avalonia | `<TargetFramework>net48</TargetFramework>` | `<TargetFramework>net10.0</TargetFramework>` |
| WinForms | `net48`. Visual Studio template "Windows Forms App (.NET Framework)" | `net10.0-windows` with `<UseWindowsForms>true</UseWindowsForms>`. Template "Windows Forms App" |
| WPF | `net48` with `<UseWPF>true</UseWPF>`. Template "WPF App (.NET Framework)" | `net10.0-windows` with `<UseWPF>true</UseWPF>`. Template "WPF Application" |

- The API and the drawing are the same on both frameworks. Code written for one works on the other.
- Applications on .NET 11 use the .NET 10 build.
- .NET 8 and .NET 9 are not supported. Use .NET 10 or .NET Framework 4.8.
- The project templates of .NET 10 turn on nullable reference types and implicit `using` lines. The examples of this
  documentation compile there as they are; the compiler may show nullable warnings for some of them.
- In the designers of Visual Studio, a few extras are for .NET Framework projects only; see
  [Designer support](../more/designer.md#net-10-projects).

The quick starts ([Avalonia](avalonia.md), [WinForms](winforms.md), [WPF](wpf.md)) show the project file for both.

## Add the package

The steps depend on the kind of project you have.

- The project file starts with `<Project Sdk="Microsoft.NET.Sdk">` and lists packages as `PackageReference`:
  use the dotnet CLI.
- The project was created from a Visual Studio template with "(.NET Framework)" in its name and uses
  `packages.config`: use Visual Studio.

Every .NET 10 project is of the first kind. In Visual Studio, "Manage NuGet Packages" works for it too.

### With the dotnet CLI (PackageReference projects)

1. In the folder of your project (`.csproj`), add the package of your UI. Run one of these lines.

   ```powershell
   dotnet add package CalendarUI.Avalonia     # Avalonia
   dotnet add package CalendarUI.WinForms     # WinForms
   dotnet add package CalendarUI.Wpf          # WPF
   ```

   Without a version, the newest one is taken. A line like this is added to the `.csproj`
   (`Version` is the version that was installed):

   ```xml
   <PackageReference Include="CalendarUI.WinForms" Version="..." />
   ```

2. Build and check that there are no errors.

   ```powershell
   dotnet build
   ```

### With Visual Studio (packages.config projects)

1. In Solution Explorer, right-click the project and open "Manage NuGet Packages".
2. At the top right, select `nuget.org` as "Package source".
3. On the "Browse" tab, search for `CalendarUI` and select `CalendarUI.WinForms` (or `CalendarUI.Wpf`).
4. Choose the newest version under "Version" and press "Install". `CalendarUI.Core` is installed with it.
5. Build and check that there are no errors.

Use the Avalonia package in a `PackageReference` project; the steps are in [Quick start: Avalonia](avalonia.md).

## Upgrading to a new version

1. Update the package in your project.
   - **dotnet CLI**: run `dotnet add package CalendarUI.WinForms` (with the name of your UI package) again.
     The reference changes to the newest version.
   - **Visual Studio**: in "Manage NuGet Packages", open the "Updates" tab, select the `CalendarUI` package and
     press "Update".
2. Build and check that there are no errors.

`CalendarUI.Core` must have the same version as the UI package. If your project references it directly, update it too.

What changed between the versions is listed in the [changelog](../more/changelog.md).

::: info Versions before 1.4.1
The first version on nuget.org is 1.4.1. The versions 1.1.0, 1.2.0 and 1.4.0 are only on
[GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases), as `.nupkg` files. If you used
them from a folder on your PC, you can now remove that package source and update from nuget.org.
:::

## Building the packages from source

To use something that is not released yet, build the packages from the repository and install them from a folder. You
need the .NET 10 SDK and the .NET Framework 4.8 development tools (the ".NET desktop development" workload of Visual
Studio).

1. Get the repository.

   ```powershell
   git clone https://github.com/TomoyukiNakama/calendar-ui-dotnet4.git
   cd calendar-ui-dotnet4
   ```

2. In `Directory.Build.props`, change `<Version>` to a number that is not on nuget.org, such as `1.5.0-local`.
   With a number that exists there, NuGet could take the published package instead of yours.
3. Build, test and create the packages.

   ```powershell
   ./build.ps1 -Configuration Release -Pack
   ```

4. The `artifacts` folder now contains the `.nupkg` files of the four packages. Copy them into a folder of your own,
   here `C:\packages\CalendarUI`, and register it as a package source. This is stored in the user settings of the PC,
   so you do it once.

   ```powershell
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   ```

5. In your project, add the package with the version you chose.

   ```powershell
   dotnet add package CalendarUI.WinForms --version 1.5.0-local
   ```

When you build again, use a new version number. With the **same number**, NuGet keeps using the copy it stored on the
PC; see [Troubleshooting](../more/troubleshooting.md).

## When it does not work

For "package not found" (NU1101), NU1202 and similar errors, see [Troubleshooting](../more/troubleshooting.md).

## Next

Follow the quick start for your UI:

- [Quick start: Avalonia](avalonia.md)
- [Quick start: WinForms](winforms.md)
- [Quick start: WPF](wpf.md)
