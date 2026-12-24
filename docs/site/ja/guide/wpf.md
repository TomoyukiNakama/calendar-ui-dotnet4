# クイック スタート: WPF

空のフォルダーから始めて、.NET Framework 4.8 の WPF アプリを作ります。ウィンドウに月ビューのカレンダーを出し、
イベントを 3 件表示して、イベントのクリックに反応するところまで進めます。WPF 版のパッケージ（`CalendarUI.Wpf`）は
v1.2 からあります。.NET 10 のアプリ（v1.5 から）も同じ手順で作れます。違うところは「.NET 10」の注記に書いてあります。

ここでは、隠れた部分がないように、すべてのファイルを手で書きます。Visual Studio のテンプレートを使いたい場合は、
このページの終わり近くの「Visual Studio のテンプレートから始める」を見てください。

![このクイック スタートで表示されるカレンダー（月ビューと 3 つのイベント）](/images/ja/quick-start.png)

## 始める前に

- Windows と、.NET SDK および .NET Framework 4.8 の開発環境。Visual Studio 2022 の「.NET デスクトップ開発」ワークロードを
  入れると両方そろいます。
- .NET 10 のアプリにする場合（v1.5 から）は、.NET Framework 4.8 の開発環境の代わりに .NET 10 SDK。
- インターネット接続。パッケージを nuget.org から取得します。詳しくは [インストール](installation.md) にあります。

## 1. プロジェクトを作る

1. 空のフォルダー `CalendarSample` を作ります。
2. その中に `CalendarSample.csproj` を次の内容で作ります。

   ```xml
   <!-- CalendarSample.csproj -->
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net48</TargetFramework>
       <UseWPF>true</UseWPF>
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
   </Project>
   ```

::: tip .NET 10
.NET 10 のアプリにするときは、対象のフレームワークを `net10.0-windows` にします。このページのほかの手順は同じです。

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
</Project>
```
:::

## 2. パッケージを追加する

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.Wpf
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.Wpf" Version="..." />` の行が追加されます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

WPF のアプリに共通の 2 つのファイルを作ります。カレンダーに関係するものはありません。

1. `App.xaml` を作ります。

   ```xml
   <!-- App.xaml -->
   <Application x:Class="CalendarSample.App"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                StartupUri="MainWindow.xaml" />
   ```

2. `App.xaml.cs` を作ります。

   ```csharp
   // App.xaml.cs
   using System.Windows;

   namespace CalendarSample
   {
       public partial class App : Application
       {
       }
   }
   ```

WPF 版のコントロールのスタイルはライブラリの中にあり、自動で読み込まれます。Avalonia 版と違い、`App.xaml` で
読み込むものはありません。

## 4. ウィンドウにカレンダーを置く

1. `MainWindow.xaml` を作ります。ウィンドウの中身は、`calendar` という名前のカレンダー 1 つだけです。

   ```xml
   <!-- MainWindow.xaml -->
   <Window x:Class="CalendarSample.MainWindow"
           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:cal="urn:calendarui-wpf"
           Title="CalendarSample" Width="1000" Height="700">
     <cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                        HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
   </Window>
   ```

2. `MainWindow.xaml.cs` を作ります。

   ```csharp
   // MainWindow.xaml.cs
   using System;
   using System.Windows;
   using CalendarUI;

   namespace CalendarSample
   {
       public partial class MainWindow : Window
       {
           public MainWindow()
           {
               InitializeComponent();

               calendar.Events = CreateEvents();

               calendar.EventClick += (sender, e) =>
               {
                   Title = $"クリック: {e.Event.Title}（{e.Event.Start:yyyy/MM/dd HH:mm} 開始）";
               };
           }

           private static EventInput[] CreateEvents()
           {
               DateTime today = DateTime.Today;
               return new[]
               {
                   new EventInput
                   {
                       Id = "1", Title = "会議",
                       Start = today.AddHours(10), End = today.AddHours(11),
                   },
                   new EventInput
                   {
                       Id = "2", Title = "昼食会",
                       Start = today.AddDays(1).AddHours(12), End = today.AddDays(1).AddHours(13),
                       Color = "#E17055",
                   },
                   new EventInput
                   {
                       Id = "3", Title = "出張",
                       Start = today.AddDays(2), End = today.AddDays(4), AllDay = true,
                   },
               };
           }
       }
   }
   ```

これでファイルは 5 つです: `CalendarSample.csproj`、`App.xaml`、`App.xaml.cs`、`MainWindow.xaml`、`MainWindow.xaml.cs`。

## 5. 実行する

1. `CalendarSample` フォルダーで次のコマンドを実行します。

   ```powershell
   dotnet run
   ```

2. ウィンドウが開き、次のように表示されます。
   - 上にツールバー。左に前へ・次へのボタンと「今日」ボタン、中央に表示中の年月、右に「月」「週」「日」のボタン
     （Windows の地域の形式が日本語以外のときは英語で「Today」「Month」「Week」「Day」）。
   - その下に今月のカレンダー。今日のセルに「会議」、翌日に「昼食会」（オレンジ色）、その後の 2 日間にわたる「出張」。
3. 「会議」をクリックします。ウィンドウのタイトルが「クリック: 会議（… 10:00 開始）」に変わります。
4. 「週」ボタンを押します。時刻の軸が付いた週の表示に変わり、「会議」は 10:00～11:00 の位置に、「出張」は上の終日の段に出ます。
5. 前へ・次へのボタンで表示する期間が動き、「今日」ボタンで今日を含む期間に戻ります。

このとおりにならないときは、[困ったときは](../more/troubleshooting.md) を見てください。

## コードの説明

### コントロール

```xml
<cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
```

- `xmlns:cal="urn:calendarui-wpf"` を付けると、コントロールを `cal:EventCalendar` と書けます。
  `xmlns:cal="clr-namespace:CalendarUI.Wpf;assembly=CalendarUI.Wpf"` と書いても同じです。
- `View` は最初に表示するビューです。`dayGridMonth` は月ビューで、指定しないときの既定値でもあります。
- `HeaderToolbar` は「左 | 中央 | 右」の形で書きます。`title` は表示中の期間、`prev` / `next` / `today` は移動のボタン、
  ビュー名はそのビューへ切り替えるボタンです。空白で区切ったものは離れて並び、コンマで区切ったものはつながった 1 組の
  ボタンになります。

### イベント

`Events` に `EventInput` の並びを渡します。`EventInput` のように UI に関係しない型は、名前空間 `CalendarUI` にあります。

- `Start` と `End` は `DateTime` です。**壁時計時刻**として扱い、入っている日時がそのまま表示されます。タイムゾーンの変換はしません。
- `AllDay = true` で終日のイベントになります。終日のイベントの `End` は、その日を含みません。「出張」は今日から 2 日後と
  3 日後の 2 日間で、4 日後は含みません。
- `Color` はそのイベントの色です。指定しないイベントは既定の色になります。
- `Id` は、あとでイベントを探したり変更したりするときに使います。

### クリック

`EventClick` は、利用者がイベントをクリックしたときに発生します。`e.Event` がクリックされたイベントです
（`Title`、`Start`、`End`、`Id` など）。このドキュメントでは、コントロールの .NET のイベントを「通知」と呼びます。
「イベント」という言葉を、いつもカレンダーに表示する予定の意味で使うためです。

## Visual Studio のテンプレートから始める

1. Visual Studio で「新しいプロジェクトの作成」を選び、名前に「(.NET Framework)」と付いた WPF アプリのテンプレートを
   選びます。フレームワークは「.NET Framework 4.8」にします。
2. [インストール](installation.md) の Visual Studio の手順で `CalendarUI.Wpf` を入れます。
3. `MainWindow.xaml` の `<Window>` に `xmlns:cal="urn:calendarui-wpf"` を足し、中身（`<Grid>` … `</Grid>`）を、上の手順 4 の
   `<cal:EventCalendar ... />` の要素に置き換えます。`x:Class` はテンプレートが作ったままにします。
4. `MainWindow.xaml.cs` に `using CalendarUI;` を足し、`InitializeComponent();` の後ろに上の手順 4 のコンストラクターの残りを写し、
   `CreateEvents` メソッドも写します。
5. 「デバッグ」→「デバッグの開始」で実行します。

::: tip .NET 10
手順 1 で、「(.NET Framework)」の付かない「WPF アプリケーション」のテンプレートを選び、フレームワークは .NET 10 にします。
コマンド ラインでは、`dotnet new wpf -f net10.0` で同じプロジェクトができ、`dotnet add package CalendarUI.Wpf` で
パッケージを追加できます。ほかの手順は同じです。
:::

## ここまでの状態

プロジェクトには、`calendar` という名前のカレンダー コントロールを 1 つ置いたウィンドウがあり、コードはウィンドウの
コンストラクターの `InitializeComponent()` の後ろに書いてあります。チュートリアルは、ちょうどこの状態から始まります。

## 次へ: チュートリアル

[チュートリアル](../tutorial/index.md) に進んでください。このプロジェクトに、ビュー、編集、自分のデータ、リソース、テーマを
1 回に 1 つずつ足していきます。

ほかに読むページ:

- [オプション](../options/index.md) — すべての設定と、その設定のしかた
- [デザイナー](../more/designer.md) — XAML デザイナー、プロパティ ウィンドウ、右クリック メニュー
- [困ったときは](../more/troubleshooting.md) — イベントが表示されないとき、など
