# インストール

何もない状態から、CalendarUI を参照するプロジェクトができるまでの手順です。

パッケージは [nuget.org](https://www.nuget.org/packages?q=CalendarUI) にあります。ほかの NuGet パッケージと同じように、
使う UI のパッケージをプロジェクトに追加します。

```powershell
dotnet add package CalendarUI.WinForms     # または CalendarUI.Avalonia、CalendarUI.Wpf
```

## 必要なパッケージ

| 使う UI | 追加するパッケージ | 一緒に入るもの |
|---|---|---|
| Avalonia | [`CalendarUI.Avalonia`](https://www.nuget.org/packages/CalendarUI.Avalonia) | `CalendarUI.Core`、Avalonia 11.3.x |
| WinForms | [`CalendarUI.WinForms`](https://www.nuget.org/packages/CalendarUI.WinForms) | `CalendarUI.Core` |
| WPF | [`CalendarUI.Wpf`](https://www.nuget.org/packages/CalendarUI.Wpf) | `CalendarUI.Core` |

- どの UI のパッケージも `CalendarUI.Core` に依存しています。追加するのは UI のパッケージだけでよく、
  `CalendarUI.Core` は自動で一緒に入ります。
- プロジェクトの対象は .NET Framework 4.8 です。
- Avalonia 版は Avalonia **11.3.x** で使います。Avalonia 12 以降は .NET Framework に対応していないため、
  `CalendarUI.Avalonia` は Avalonia の依存範囲を 12 未満にしています。
- WinForms 版と WPF 版には、ほかに必要なパッケージはありません。

## パッケージを追加する

プロジェクトの種類によって手順が違います。

- プロジェクト ファイルが `<Project Sdk="Microsoft.NET.Sdk">` で始まり、パッケージを `PackageReference` で書いている:
  dotnet CLI を使います。
- Visual Studio の「(.NET Framework)」と付いたテンプレートで作った、`packages.config` を使うプロジェクト:
  Visual Studio を使います。

### dotnet CLI を使う（PackageReference のプロジェクト）

1. プロジェクト（`.csproj`）のあるフォルダーで、使う UI のパッケージを追加します。次のどれか 1 行を実行します。

   ```powershell
   dotnet add package CalendarUI.Avalonia     # Avalonia
   dotnet add package CalendarUI.WinForms     # WinForms
   dotnet add package CalendarUI.Wpf          # WPF
   ```

   バージョンを指定しなければ、いちばん新しい版が入ります。`.csproj` には次のような行が追加されます
   （`Version` は入った版の番号）。

   ```xml
   <PackageReference Include="CalendarUI.WinForms" Version="..." />
   ```

2. ビルドして、エラーが出ないことを確かめます。

   ```powershell
   dotnet build
   ```

### Visual Studio を使う（packages.config のプロジェクト）

1. ソリューション エクスプローラーでプロジェクトを右クリックし、「NuGet パッケージの管理」を開きます。
2. 右上の「パッケージ ソース」で `nuget.org` を選びます。
3. 「参照」タブで `CalendarUI` を検索し、`CalendarUI.WinForms`（または `CalendarUI.Wpf`）を選びます。
4. 「バージョン」でいちばん新しい版を選び、「インストール」を押します。`CalendarUI.Core` も一緒に入ります。
5. ビルドして、エラーが出ないことを確かめます。

Avalonia 版は `PackageReference` のプロジェクトで使ってください。手順は [クイック スタート: Avalonia](avalonia.md) にあります。

## 新しい版に上げる

1. プロジェクトのパッケージを更新します。
   - **dotnet CLI**: もう一度 `dotnet add package CalendarUI.WinForms`（使っている UI のパッケージ名）を実行します。
     参照がいちばん新しい版に変わります。
   - **Visual Studio**: 「NuGet パッケージの管理」の「更新プログラム」タブを開き、`CalendarUI` のパッケージを選んで
     「更新」を押します。
2. ビルドして、エラーが出ないことを確かめます。

`CalendarUI.Core` は、UI のパッケージと同じ版にそろえます。プロジェクトから直接参照しているときは、一緒に更新してください。

版ごとの変更点は [変更履歴](../more/changelog.md) にあります。

::: info 1.4.1 より前の版
nuget.org にある最初の版は 1.4.1 です。1.1.0、1.2.0、1.4.0 は
[GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) に `.nupkg` ファイルとしてだけあります。
PC のフォルダーに置いて使っていた場合は、そのパッケージ ソースの登録を外し、nuget.org から更新できます。
:::

## ソースからパッケージを作る

まだリリースされていないものを使いたいときは、リポジトリからパッケージを作り、フォルダーからインストールします。
.NET SDK と .NET Framework 4.8 の開発環境（Visual Studio の「.NET デスクトップ開発」ワークロード）が必要です。

1. リポジトリを取得します。

   ```powershell
   git clone https://github.com/TomoyukiNakama/calendar-ui-dotnet4.git
   cd calendar-ui-dotnet4
   ```

2. `Directory.Build.props` の `<Version>` を、`1.4.2-local` のような nuget.org にない番号に変えます。
   nuget.org にある番号のままだと、作ったものではなく公開されているパッケージが使われることがあります。
3. ビルドとテストを行い、パッケージを作ります。

   ```powershell
   ./build.ps1 -Configuration Release -Pack
   ```

4. `artifacts` フォルダーに、4 つのパッケージの `.nupkg` ができます。自分のフォルダー（ここでは `C:\packages\CalendarUI`）に
   コピーし、パッケージ ソースとして登録します。PC のユーザー設定に保存されるので、登録は 1 回だけです。

   ```powershell
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   ```

5. プロジェクトに、決めた番号を指定してパッケージを追加します。

   ```powershell
   dotnet add package CalendarUI.WinForms --version 1.4.2-local
   ```

作り直すときは、番号も新しくします。**同じ番号**のままだと、NuGet が PC に保存している古いコピーが使われ続けます。
[困ったときは](../more/troubleshooting.md) を見てください。

## うまくいかないとき

「パッケージが見つからない」（NU1101）、NU1202 などのエラーは [困ったときは](../more/troubleshooting.md) を見てください。

## 次に読むページ

使う UI のクイック スタートに進みます。

- [クイック スタート: Avalonia](avalonia.md)
- [クイック スタート: WinForms](winforms.md)
- [クイック スタート: WPF](wpf.md)
