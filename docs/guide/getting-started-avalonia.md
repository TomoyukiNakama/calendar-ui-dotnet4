# はじめかた（Avalonia）

空の .NET Framework 4.8 プロジェクトから始めて、Avalonia のウィンドウに月表示のカレンダーを出し、イベントを 3 件表示して、
クリックしたイベントの名前を画面に出すところまでを作ります。

## 必要なもの

- Windows と、.NET SDK および .NET Framework 4.8 の開発環境（Visual Studio 2022 の「.NET デスクトップ開発」を入れると両方そろいます）
- `CalendarUI.Avalonia` と `CalendarUI.Core` の `.nupkg` を置いたフォルダーと、そのフォルダーのパッケージ ソース登録
  （[インストール](install.md) の手順 1 と、手順 2 のソース登録まで）

Avalonia は **11.3.x** を使います。Avalonia 12 以降は .NET Framework に対応していません。

## 1. プロジェクトを作る

1. 空のフォルダー `CalendarSample` を作ります。
2. その中に `CalendarSample.csproj` を次の内容で作ります。

   ```xml
   <!-- CalendarSample.csproj -->
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net48</TargetFramework>
       <LangVersion>latest</LangVersion>
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="Avalonia" Version="11.3.23" />
       <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
       <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
     </ItemGroup>
   </Project>
   ```

   Avalonia の 3 つのパッケージは同じバージョンにそろえます（11.3.23 以降の 11.3.x）。

## 2. パッケージを入れる

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.Avalonia
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.Avalonia" Version="..." />` の行が増えます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

Avalonia のアプリに共通の 3 つのファイルを作ります。カレンダーに関係するのは `App.axaml` の `StyleInclude` の行だけです。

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

1. `MainWindow.axaml` を作ります。

   ```xml
   <!-- MainWindow.axaml -->
   <Window xmlns="https://github.com/avaloniaui"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
           x:Class="CalendarSample.MainWindow"
           Title="CalendarSample" Width="1000" Height="700">
     <DockPanel Margin="16">
       <TextBlock x:Name="StatusText" DockPanel.Dock="Bottom" Margin="0,12,0,0"
                  Text="イベントをクリックしてください" />
       <cal:EventCalendar x:Name="Calendar" View="dayGridMonth"
                          HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
     </DockPanel>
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

               Calendar.Events = CreateEvents();

               Calendar.EventClick += (sender, e) =>
               {
                   StatusText.Text = $"クリック: {e.Event.Title}（{e.Event.Start:yyyy/MM/dd HH:mm} 開始）";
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

これでファイルは 6 つです（`CalendarSample.csproj`、`Program.cs`、`App.axaml`、`App.axaml.cs`、`MainWindow.axaml`、`MainWindow.axaml.cs`）。

## 5. 実行して確かめる

1. `CalendarSample` フォルダーで次のコマンドを実行します。

   ```powershell
   dotnet run
   ```

2. ウィンドウが開き、次のように表示されます。
   - 上にツールバー。左に前へ・次へのボタンと「今日」ボタン、中央に表示中の年月、右に「月」「週」「日」のボタン
     （Windows の地域の形式が日本語以外のときは「Today」「Month」「Week」「Day」）
   - その下に今月のカレンダー。今日のマスに「会議」、翌日に「昼食会」（オレンジ色）、2 日後から 2 日間にわたる「出張」
   - いちばん下に「イベントをクリックしてください」
3. 「会議」をクリックします。いちばん下の文字が「クリック: 会議（… 10:00 開始）」に変わります。
4. 「週」ボタンを押します。時間の目盛りが付いた週表示に変わり、「会議」が 10:00〜11:00 の位置に出ます。
   「出張」は上の終日の段に出ます。
5. 前へ・次へのボタンで表示する期間が動き、「今日」ボタンで今日を含む期間に戻ります。

## コードの説明

### カレンダーを置く

```xml
<cal:EventCalendar x:Name="Calendar" View="dayGridMonth"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
```

- `xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"` を付けた上で `cal:EventCalendar` と書きます。
- `View` は最初に表示するビューです。`dayGridMonth` は月表示で、指定しないときの既定値でもあります。

### ツールバー

`HeaderToolbar` は「左 | 中央 | 右」の形で、置くものの名前を書きます。

- `title` は表示中の期間、`prev` / `next` / `today` は移動のボタン、ビュー名（`dayGridMonth` など）はそのビューへ切り替えるボタンです。
- 空白で区切ると離れて並び、コンマで区切るとつながった 1 組のボタンになります。
- 指定しないときは、左に `title`、右に `today prev,next` です。

コードで設定するときは `Calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");` と書きます。

### イベント

`Events` に `EventInput` の並びを渡します。

- `Start` と `End` は `DateTime` です。**壁時計時刻**（画面に出したいそのままの日時）として扱い、タイムゾーンの変換はしません。
- `AllDay = true` で終日のイベントになります。終日のイベントの `End` は、その日を含みません
  （上の「出張」は 2 日後と 3 日後の 2 日間）。
- `Color` はそのイベントの色です。指定しないイベントは既定の色になります。
- `Id` は、あとでイベントを探したり更新したりするときに使います。

配列の代わりに `ObservableCollection<EventInput>` を渡すと、追加や削除がそのまま表示に反映されます。

### クリックを受け取る

`EventClick` はイベントがクリックされたときの通知です。`e.Event` にクリックされたイベント（`Title`、`Start`、`End`、`Id` など）が入っています。
日付のマスや時間帯のクリックは `DateClick` で受け取れます。

## 次に読むページ

- [イベント](events.md) — 追加・更新・削除、`ObservableCollection`、あとから読み込む方法
- [ビュー](views.md) — 使えるビューとツールバー、日付の移動
- [オプション](options.md) — 設定のしかたと一覧
- [操作](interaction.md) — ドラッグでの移動、長さの変更、範囲選択
- [見た目](appearance.md) — テーマ、色、書式、言語
- [デザイナー](designer.md) — XAML の属性とプレビューア
- [UI ごとの違い](ui-differences.md) — WinForms 版・WPF 版と名前が違うところ
- [困ったときは](troubleshooting.md) — カレンダーが表示されない、など
