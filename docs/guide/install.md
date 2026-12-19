# インストール

CalendarUI のパッケージを入手して、自分のプロジェクトに追加するまでの手順です。
パッケージは **GitHub の Releases だけ**で配布しています。nuget.org には公開していないので、ダウンロードしたファイルを置いたフォルダーを
パッケージ ソースとして登録して使います。

最短の流れは次の 3 つです。

1. [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) から `.nupkg` をダウンロードして 1 つのフォルダーに置く
2. そのフォルダーをパッケージ ソースとして登録する
3. プロジェクトにパッケージを追加する

## 必要なパッケージ

| 使う UI | 追加するパッケージ | 一緒に必要なもの |
|---|---|---|
| Avalonia | `CalendarUI.Avalonia` | `CalendarUI.Core`、Avalonia 11.3.x |
| WinForms | `CalendarUI.WinForms` | `CalendarUI.Core` |
| WPF | `CalendarUI.Wpf`（v1.2 から） | `CalendarUI.Core` |

- どの UI のパッケージも `CalendarUI.Core` に依存しています。プロジェクトに追加するのは UI のパッケージだけでよく、
  `CalendarUI.Core` は自動で一緒に入ります。ただし **`CalendarUI.Core` の `.nupkg` も同じフォルダーに置いておく**必要があります。
- 対象は .NET Framework 4.8 のプロジェクトです。
- Avalonia 版は Avalonia **11.3.x** で使います。Avalonia 12 以降は .NET Framework に対応していないため、
  `CalendarUI.Avalonia` は Avalonia の依存範囲を 12 未満にしています。Avalonia 本体は nuget.org から入ります。
- WinForms 版と WPF 版には、ほかに必要なパッケージはありません。

## 1. パッケージをダウンロードする

1. [Releases のページ](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) を開きます。
2. いちばん新しいリリース（「Latest」の印が付いています）の「Assets」を開きます。
3. 使う UI のパッケージと `CalendarUI.Core` の `.nupkg` をダウンロードします。
   WinForms なら `CalendarUI.WinForms.<バージョン>.nupkg` と `CalendarUI.Core.<バージョン>.nupkg` の 2 つです。
   2 つは同じバージョンにしてください。
4. ダウンロードしたファイルを 1 つのフォルダーに置きます。このページでは `C:\packages\CalendarUI` とします。

### .snupkg とは

Assets には `.snupkg` というファイルもあります。これはデバッグ用のシンボル（PDB）を入れたパッケージです。
なくてもライブラリは動くので、ダウンロードしなくてかまいません。

### 新しい機能と版

このガイドで「v1.3 から」「v1.4 から」と書いてある機能は、その版以降のパッケージで使えます。
Releases にその版がまだ出ていない場合は、[ソースからパッケージを作る](#ソースからパッケージを作る) とその機能を使えます。

## 2. フォルダーをパッケージ ソースに登録して、パッケージを追加する

プロジェクトの形式で手順が違います。

- プロジェクト ファイルが `<Project Sdk="Microsoft.NET.Sdk">` で始まる（パッケージを `PackageReference` で書く）→ [dotnet CLI](#dotnet-clipackagereference-のプロジェクト)
- Visual Studio の「(.NET Framework)」と付いたテンプレートで作った、`packages.config` を使うプロジェクト → [Visual Studio](#visual-studiopackagesconfig-のプロジェクト)

どちらの場合も、リポジトリに設定を入れてチームで共有したいときは [nuget.config を置く方法](#リポジトリに-nugetconfig-を置く) が使えます。

### dotnet CLI（PackageReference のプロジェクト）

1. フォルダーをパッケージ ソースとして登録します。この PC のユーザー設定に保存されるので、1 回だけ行います。

   ```powershell
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   ```

2. 登録できたことを確かめます。一覧に `CalendarUI` が出れば成功です。

   ```powershell
   dotnet nuget list source
   ```

3. プロジェクト（`.csproj`）のあるフォルダーで、使う UI のパッケージを追加します。

   ```powershell
   dotnet add package CalendarUI.Avalonia     # Avalonia 版
   dotnet add package CalendarUI.WinForms     # WinForms 版
   dotnet add package CalendarUI.Wpf          # WPF 版
   ```

   バージョンを指定しなければ、フォルダーにあるいちばん新しい版が入ります。`.csproj` には次のような行が追加されます
   （`Version` は入った版の番号）。

   ```xml
   <PackageReference Include="CalendarUI.WinForms" Version="..." />
   ```

4. ビルドして、エラーが出ないことを確かめます。

   ```powershell
   dotnet build
   ```

### Visual Studio（packages.config のプロジェクト）

1. Visual Studio のメニューで「ツール」→「オプション」を開きます。
2. 「NuGet パッケージ マネージャー」→「パッケージ ソース」を選びます。
3. 右上の「+」ボタンを押し、「名前」に `CalendarUI`、「ソース」に `C:\packages\CalendarUI` を入れて「更新」を押し、「OK」で閉じます。
4. ソリューション エクスプローラーでプロジェクトを右クリックし、「NuGet パッケージの管理」を開きます。
5. 右上の「パッケージ ソース」で `CalendarUI` を選びます。
6. 「参照」タブで `CalendarUI.WinForms`（または `CalendarUI.Wpf`）を選びます。
7. 「バージョン」でいちばん新しい版を選び、「インストール」を押します。`CalendarUI.Core` も一緒に入ります。
8. ビルドして、エラーが出ないことを確かめます。

Avalonia 版は `PackageReference` のプロジェクトで使ってください（手順は [はじめかた（Avalonia）](getting-started-avalonia.md)）。

### リポジトリに nuget.config を置く

PC ごとに登録する代わりに、ソリューション（`.sln`）と同じフォルダーに `nuget.config` を置くと、そのリポジトリを取得した人すべてに
同じパッケージ ソースが効きます。`.nupkg` もリポジトリに入れておきます。

1. ソリューションのフォルダーに `local-packages` フォルダーを作り、ダウンロードした `.nupkg` を入れます。

   ```
   MyApp.sln
   nuget.config
   local-packages\
     CalendarUI.Core.<バージョン>.nupkg
     CalendarUI.WinForms.<バージョン>.nupkg
   ```

2. `nuget.config` を次の内容で作ります。`value` は `nuget.config` のあるフォルダーからの相対パスです。

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <packageSources>
       <add key="CalendarUI" value="local-packages" />
     </packageSources>
   </configuration>
   ```

3. 上の [dotnet CLI](#dotnet-clipackagereference-のプロジェクト) の手順 3、または [Visual Studio](#visual-studiopackagesconfig-のプロジェクト) の手順 4 以降で
   パッケージを追加します。

この書き方は既存のパッケージ ソース（nuget.org など）に `CalendarUI` を足すだけなので、ほかのパッケージはこれまでどおり取得できます。
フォルダー名を `packages` にするのは避けてください。`packages.config` のプロジェクトでは、ソリューションの `packages` フォルダーが
パッケージの展開先として使われます。

## 新しい版に上げる

1. [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) から新しい版の `.nupkg` をダウンロードし、同じフォルダーに置きます。
   UI のパッケージと `CalendarUI.Core` の両方を同じ版にします。古い版のファイルは残っていてもかまいません。
2. プロジェクトのパッケージを更新します。
   - **dotnet CLI**: もう一度 `dotnet add package CalendarUI.WinForms`（使っている UI のパッケージ名）を実行します。
     いちばん新しい版に書き換わります。
   - **Visual Studio**: 「NuGet パッケージの管理」の「更新」タブで、パッケージ ソースに `CalendarUI` を選び、
     `CalendarUI` のパッケージを選んで「更新」を押します。
3. ビルドして、エラーが出ないことを確かめます。

## ソースからパッケージを作る

リリース前の版を使いたいときは、リポジトリからパッケージを作れます。.NET SDK と .NET Framework 4.8 の開発環境
（Visual Studio の「.NET デスクトップ開発」）が必要です。

1. リポジトリを取得します。

   ```powershell
   git clone https://github.com/TomoyukiNakama/calendar-ui-dotnet4.git
   cd calendar-ui-dotnet4
   ```

2. ビルドとテストを行い、パッケージを作ります。

   ```powershell
   ./build.ps1 -Configuration Release -Pack
   ```

3. `artifacts` フォルダーに 4 つのパッケージの `.nupkg` と `.snupkg` ができます。
   `.nupkg` をパッケージ ソースのフォルダー（`C:\packages\CalendarUI`）にコピーします。
4. [新しい版に上げる](#新しい版に上げる) の手順 2 以降でプロジェクトに入れます。

同じバージョン番号のパッケージを作り直して入れ替えるときは、NuGet が PC に保存している古いコピーが使われ続けます。
`%USERPROFILE%\.nuget\packages` の中の `calendarui.core` などのフォルダーを削除してから、もう一度ビルドしてください。

## うまくいかないとき

「パッケージが見つからない」「NU1202 が出る」などは [困ったときは](troubleshooting.md) を見てください。

## 次に読むページ

- [はじめかた（Avalonia）](getting-started-avalonia.md)
- [はじめかた（WinForms）](getting-started-winforms.md)
- [はじめかた（WPF）](getting-started-wpf.md)
- [ガイドの目次](README.md)
