# インストール

何もない状態から、CalendarUI を参照するプロジェクトができるまでの手順です。

パッケージは **GitHub の Releases だけ**で配布しています。nuget.org にはないので、ファイルをダウンロードしてフォルダーに置き、
そのフォルダーをパッケージ ソースとして NuGet に登録します。手順は次の 3 つです。

1. [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) から `.nupkg` をダウンロードして 1 つのフォルダーに置く。
2. そのフォルダーをパッケージ ソースとして登録する。
3. プロジェクトにパッケージを追加する。

## 必要なパッケージ

| 使う UI | 追加するパッケージ | 一緒に必要なもの |
|---|---|---|
| Avalonia | `CalendarUI.Avalonia` | `CalendarUI.Core`、Avalonia 11.3.x |
| WinForms | `CalendarUI.WinForms` | `CalendarUI.Core` |
| WPF | `CalendarUI.Wpf`（v1.2 から） | `CalendarUI.Core` |

- どの UI のパッケージも `CalendarUI.Core` に依存しています。プロジェクトに追加するのは UI のパッケージだけでよく、
  `CalendarUI.Core` は自動で一緒に入ります。ただし **`CalendarUI.Core` の `.nupkg` も同じフォルダーに置いておく**必要があります。
- プロジェクトの対象は .NET Framework 4.8 です。
- Avalonia 版は Avalonia **11.3.x** で使います。Avalonia 12 以降は .NET Framework に対応していないため、
  `CalendarUI.Avalonia` は Avalonia の依存範囲を 12 未満にしています。Avalonia 本体は nuget.org から入ります。
- WinForms 版と WPF 版には、ほかに必要なパッケージはありません。

## 1. パッケージをダウンロードする

1. [Releases のページ](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) を開きます。
2. いちばん新しいリリース（「Latest」の印が付いています）の「Assets」を開きます。このページを書いた時点では v1.4.0 です。
3. 使う UI のパッケージと `CalendarUI.Core` をダウンロードします。WinForms なら
   `CalendarUI.WinForms.<バージョン>.nupkg` と `CalendarUI.Core.<バージョン>.nupkg` の 2 つです。2 つは同じバージョンにします。
4. ファイルを 1 つのフォルダーに置きます。このページでは `C:\packages\CalendarUI` とします。

Assets には `.snupkg` というファイルもあります。これはデバッグ用のシンボル（PDB）を入れたものです。なくてもライブラリは
動くので、ダウンロードしなくてかまいません。

::: info バージョン
これまでのリリースは v1.1.0、v1.2.0、v1.4.0 です。v1.3 だけのリリースはなく、このドキュメントで「v1.3 から」と書いてある機能は
1.4.0 のパッケージに入っています。最新のリリースより新しいと書いてある機能は、このページの最後にある方法でソースから
パッケージを作ると使えます。
:::

## 2. フォルダーを登録して、パッケージを追加する

プロジェクトの種類によって手順が違います。

- プロジェクト ファイルが `<Project Sdk="Microsoft.NET.Sdk">` で始まり、パッケージを `PackageReference` で書いている:
  dotnet CLI を使います。
- Visual Studio の「(.NET Framework)」と付いたテンプレートで作った、`packages.config` を使うプロジェクト:
  Visual Studio を使います。

どちらの場合も、設定をリポジトリに入れてチームで共有することができます。下の「リポジトリに nuget.config を置く」を見てください。

### dotnet CLI を使う（PackageReference のプロジェクト）

1. フォルダーをパッケージ ソースとして登録します。PC のユーザー設定に保存されるので、行うのは 1 回だけです。

   ```powershell
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   ```

2. 登録できたことを確かめます。一覧に `CalendarUI` があれば成功です。

   ```powershell
   dotnet nuget list source
   ```

3. プロジェクト（`.csproj`）のあるフォルダーで、使う UI のパッケージを追加します。次のどれか 1 行を実行します。

   ```powershell
   dotnet add package CalendarUI.Avalonia     # Avalonia
   dotnet add package CalendarUI.WinForms     # WinForms
   dotnet add package CalendarUI.Wpf          # WPF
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

### Visual Studio を使う（packages.config のプロジェクト）

1. Visual Studio のメニューで「ツール」→「オプション」を開きます。
2. 「NuGet パッケージ マネージャー」→「パッケージ ソース」を選びます。
3. 右上の「+」ボタンを押し、「名前」に `CalendarUI`、「ソース」に `C:\packages\CalendarUI` を入れて「更新」を押し、
   「OK」で閉じます。
4. ソリューション エクスプローラーでプロジェクトを右クリックし、「NuGet パッケージの管理」を開きます。
5. 右上の「パッケージ ソース」で `CalendarUI` を選びます。
6. 「参照」タブで `CalendarUI.WinForms`（または `CalendarUI.Wpf`）を選びます。
7. 「バージョン」でいちばん新しい版を選び、「インストール」を押します。`CalendarUI.Core` も一緒に入ります。
8. ビルドして、エラーが出ないことを確かめます。

Avalonia 版は `PackageReference` のプロジェクトで使ってください。手順は [クイック スタート: Avalonia](avalonia.md) にあります。

### リポジトリに nuget.config を置く

PC ごとに登録する代わりに、ソリューション（`.sln`）の隣に `nuget.config` を置く方法です。リポジトリを取得した人すべてに
同じパッケージ ソースが効きます。`.nupkg` もリポジトリに入れます。

1. ソリューションのフォルダーに `local-packages` フォルダーを作り、ダウンロードした `.nupkg` を入れます。

   ```text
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

3. パッケージを追加します。上の dotnet CLI の手順 3、または Visual Studio の手順 4 から 8 です。

この書き方は、すでにあるパッケージ ソース（nuget.org など）に `CalendarUI` を足すだけなので、ほかのパッケージは
これまでどおり見つかります。

::: warning
フォルダーの名前を `packages` にしないでください。`packages.config` のプロジェクトでは、ソリューションの `packages` フォルダーが
パッケージの展開先として使われます。
:::

## 新しい版に上げる

1. [Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) から新しい版の `.nupkg` をダウンロードし、
   同じフォルダーに置きます。UI のパッケージと `CalendarUI.Core` の両方を、同じ版にします。古い版のファイルは残っていてかまいません。
2. プロジェクトのパッケージを更新します。
   - **dotnet CLI**: もう一度 `dotnet add package CalendarUI.WinForms`（使っている UI のパッケージ名）を実行します。
     参照がいちばん新しい版に変わります。
   - **Visual Studio**: 「NuGet パッケージの管理」の「更新プログラム」タブを開き、パッケージ ソースに `CalendarUI` を選び、
     `CalendarUI` のパッケージを選んで「更新」を押します。
3. ビルドして、エラーが出ないことを確かめます。

版ごとの変更点は [変更履歴](../more/changelog.md) にあります。

## ソースからパッケージを作る

まだリリースされていないものを使いたいときは、リポジトリからパッケージを作ります。.NET SDK と .NET Framework 4.8 の開発環境
（Visual Studio の「.NET デスクトップ開発」ワークロード）が必要です。

1. リポジトリを取得します。

   ```powershell
   git clone https://github.com/TomoyukiNakama/calendar-ui-dotnet4.git
   cd calendar-ui-dotnet4
   ```

2. ビルドとテストを行い、パッケージを作ります。

   ```powershell
   ./build.ps1 -Configuration Release -Pack
   ```

3. `artifacts` フォルダーに、4 つのパッケージの `.nupkg` と `.snupkg` ができます。
   `.nupkg` をパッケージ ソースのフォルダー（`C:\packages\CalendarUI`）にコピーします。
4. 「新しい版に上げる」の手順 2 から続けます。

**同じバージョン番号**のパッケージを作り直して入れ替えたときは、NuGet が PC に保存している古いコピーが使われ続けます。
`%USERPROFILE%\.nuget\packages` の中の `calendarui.core`、`calendarui.winforms` などのフォルダーを削除してから、
もう一度ビルドしてください。

## うまくいかないとき

「パッケージが見つからない」（NU1101）、NU1202 などのエラーは [困ったときは](../more/troubleshooting.md) を見てください。

## 次に読むページ

使う UI のクイック スタートに進みます。

- [クイック スタート: Avalonia](avalonia.md)
- [クイック スタート: WinForms](winforms.md)
- [クイック スタート: WPF](wpf.md)
