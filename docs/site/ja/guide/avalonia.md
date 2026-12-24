# クイック スタート: Avalonia

空のフォルダーから始めて、.NET Framework 4.8 の Avalonia アプリを作ります。ウィンドウに月ビューのカレンダーを出し、
イベントを 3 件表示して、イベントのクリックに反応するところまで進めます。.NET 10 のアプリ（v1.5 から）も同じ手順で作れます。
違うところは「.NET 10」の注記に書いてあります。

![このクイック スタートで表示されるカレンダー（月ビューと 3 つのイベント）](/images/ja/quick-start.png)

## 始める前に

- Windows と、.NET SDK および .NET Framework 4.8 の開発環境。Visual Studio 2022 の「.NET デスクトップ開発」ワークロードを
  入れると両方そろいます。
- .NET 10 のアプリにする場合（v1.5 から）は、.NET Framework 4.8 の開発環境の代わりに .NET 10 SDK。
- インターネット接続。パッケージを nuget.org から取得します。詳しくは [インストール](installation.md) にあります。

Avalonia は、.NET Framework でも .NET 10 でも **11.3.x** を使います。Avalonia 12 以降は .NET Framework に対応しておらず、
.NET 10 でも CalendarUI はまだ対応していません。

## 1. プロジェクトを作る

1. 空のフォルダー `CalendarSample` を作ります。
2. その中に `CalendarSample.csproj` を次の内容で作ります。

   ```xml
   <!-- CalendarSample.csproj -->
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net48</TargetFramework>
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="Avalonia" Version="11.3.23" />
       <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
       <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
     </ItemGroup>
   </Project>
   ```

   Avalonia の 3 つのパッケージは同じバージョンにそろえます（11.3.23 か、それより新しい 11.3.x）。

::: tip .NET 10
.NET 10 のアプリにするときは、対象のフレームワークを `net10.0` にします。.NET 10 でも Avalonia は 11.3.x を使います。
このページのほかの手順は同じです。

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Avalonia" Version="11.3.23" />
    <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
  </ItemGroup>
</Project>
```
:::

## 2. パッケージを追加する

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.Avalonia
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.Avalonia" Version="..." />` の行が追加されます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

Avalonia のアプリに共通の 3 つのファイルを作ります。カレンダーに関係するのは、`App.axaml` の `StyleInclude` の行だけです。

1. `Program.cs` を作ります。

   ```csharp
   // Program.cs
   using System;
   using Avalonia;

   namespace CalendarSample
   {
       internal static class Program
       {
           [STAThread]
           public static void Main(string[] args)
           {
               BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
           }

           public static AppBuilder BuildAvaloniaApp()
           {
               return AppBuilder.Configure<App>()
                   .UsePlatformDetect()
                   .LogToTrace();
           }
       }
   }
   ```

2. `App.axaml` を作ります。

   ```xml
   <!-- App.axaml -->
   <Application xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                x:Class="CalendarSample.App"
                RequestedThemeVariant="Light">
     <Application.Styles>
       <FluentTheme />
       <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
     </Application.Styles>
   </Application>
   ```

   **`StyleInclude` の行は必須です。** これがカレンダーの見た目（テンプレート）を読み込みます。
   忘れると、エラーは出ないのにカレンダーが何も表示されません。

3. `App.axaml.cs` を作ります。

   ```csharp
   // App.axaml.cs
   using Avalonia;
   using Avalonia.Controls.ApplicationLifetimes;
   using Avalonia.Markup.Xaml;

   namespace CalendarSample
   {
       public partial class App : Application
       {
           public override void Initialize()
           {
               AvaloniaXamlLoader.Load(this);
           }

           public override void OnFrameworkInitializationCompleted()
           {
               if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
               {
                   desktop.MainWindow = new MainWindow();
               }
               base.OnFrameworkInitializationCompleted();
           }
       }
   }
   ```

## 4. ウィンドウにカレンダーを置く

1. `MainWindow.axaml` を作ります。ウィンドウの中身は、`calendar` という名前のカレンダー 1 つだけです。

   ```xml
   <!-- MainWindow.axaml -->
   <Window xmlns="https://github.com/avaloniaui"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
           x:Class="CalendarSample.MainWindow"
           Title="CalendarSample" Width="1000" Height="700">
     <cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                        HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
   </Window>
   ```

2. `MainWindow.axaml.cs` を作ります。

   ```csharp
   // MainWindow.axaml.cs
   using System;
   using Avalonia.Controls;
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

これでファイルは 6 つです: `CalendarSample.csproj`、`Program.cs`、`App.axaml`、`App.axaml.cs`、`MainWindow.axaml`、
`MainWindow.axaml.cs`。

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

ウィンドウに何も表示されないときは、[困ったときは](../more/troubleshooting.md) を見てください。

## コードの説明

### コントロール

```xml
<cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
```

- `xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"` を付けると、コントロールを
  `cal:EventCalendar` と書けます。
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

## ここまでの状態

プロジェクトには、`calendar` という名前のカレンダー コントロールを 1 つ置いたウィンドウがあり、コードはウィンドウの
コンストラクターの `InitializeComponent()` の後ろに書いてあります。チュートリアルは、ちょうどこの状態から始まります。

## 次へ: チュートリアル

[チュートリアル](../tutorial/index.md) に進んでください。このプロジェクトに、ビュー、編集、自分のデータ、リソース、テーマを
1 回に 1 つずつ足していきます。

ほかに読むページ:

- [オプション](../options/index.md) — すべての設定と、その設定のしかた
- [デザイナー](../more/designer.md) — XAML の属性とプレビューア
- [困ったときは](../more/troubleshooting.md) — カレンダーが表示されないとき、など
