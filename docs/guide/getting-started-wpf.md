# はじめかた（WPF）

空の .NET Framework 4.8 プロジェクトから始めて、WPF のウィンドウに月表示のカレンダーを出し、イベントを 3 件表示して、
クリックしたイベントの名前を画面に出すところまでを作ります。WPF 版のパッケージ（`CalendarUI.Wpf`）は v1.2 からあります。

ここではファイルをすべて手で書きます。Visual Studio のテンプレートを使う場合は、
最後の [Visual Studio のテンプレートから始める場合](#visual-studio-のテンプレートから始める場合) を見てください。

## 必要なもの

- Windows と、.NET SDK および .NET Framework 4.8 の開発環境（Visual Studio 2022 の「.NET デスクトップ開発」を入れると両方そろいます）
- `CalendarUI.Wpf` と `CalendarUI.Core` の `.nupkg` を置いたフォルダーと、そのフォルダーのパッケージ ソース登録
  （[インストール](install.md) の手順 1 と、手順 2 のソース登録まで）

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

## 2. パッケージを入れる

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.Wpf
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.Wpf" Version="..." />` の行が増えます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

WPF のアプリに共通の 2 つのファイルを作ります。カレンダーに関係する設定はありません。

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

WPF 版のスタイルはライブラリの中に入っています。Avalonia 版と違い、`App.xaml` でスタイルを読み込む必要はありません。

## 4. ウィンドウにカレンダーを置く

1. `MainWindow.xaml` を作ります。

   ```xml
   <!-- MainWindow.xaml -->
   <Window x:Class="CalendarSample.MainWindow"
           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:cal="urn:calendarui-wpf"
           Title="CalendarSample" Width="1000" Height="700">
     <DockPanel Margin="16">
       <TextBlock x:Name="StatusText" DockPanel.Dock="Bottom" Margin="0,12,0,0"
                  Text="イベントをクリックしてください" />
       <cal:EventCalendar x:Name="Calendar" View="dayGridMonth"
                          HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
     </DockPanel>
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

これでファイルは 5 つです（`CalendarSample.csproj`、`App.xaml`、`App.xaml.cs`、`MainWindow.xaml`、`MainWindow.xaml.cs`）。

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

- `xmlns:cal="urn:calendarui-wpf"` を付けた上で `cal:EventCalendar` と書きます。
  `xmlns:cal="clr-namespace:CalendarUI.Wpf;assembly=CalendarUI.Wpf"` と書いても同じです。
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
`Events="{Binding Events}"` のようにバインドすることもできます。

### クリックを受け取る

`EventClick` はイベントがクリックされたときの通知です。`e.Event` にクリックされたイベント（`Title`、`Start`、`End`、`Id` など）が入っています。
日付のマスや時間帯のクリックは `DateClick` で受け取れます。

## Visual Studio のテンプレートから始める場合

1. Visual Studio で「新しいプロジェクトの作成」を開き、名前に「(.NET Framework)」と付いた WPF アプリのテンプレートを選びます。
2. 「フレームワーク」で「.NET Framework 4.8」を選んでプロジェクトを作ります。
3. [インストール](install.md) の Visual Studio の手順で `CalendarUI.Wpf` を入れます。
4. `MainWindow.xaml` の `<Window>` に `xmlns:cal="urn:calendarui-wpf"` を足し、中身（`<Grid>` … `</Grid>`）を上の `<DockPanel>` … `</DockPanel>` に
   置き換えます。`x:Class` はテンプレートが作ったままにします。
5. `MainWindow.xaml.cs` のコンストラクターの `InitializeComponent();` の後ろに、上のコードの続きを書きます。
   `CreateEvents` メソッドと `using CalendarUI;` も写します。
6. 「デバッグ」→「デバッグの開始」で実行します。

XAML デザイナーとプロパティ ウィンドウでの設定は [デザイナー](designer.md) を見てください。

## 次に読むページ

- [イベント](events.md) — 追加・更新・削除、`ObservableCollection`、あとから読み込む方法
- [ビュー](views.md) — 使えるビューとツールバー、日付の移動
- [オプション](options.md) — 設定のしかたと一覧
- [操作](interaction.md) — ドラッグでの移動、長さの変更、範囲選択
- [見た目](appearance.md) — テーマ、色、書式、言語
- [デザイナー](designer.md) — XAML デザイナー、プロパティ ウィンドウ、右クリック メニュー
- [UI ごとの違い](ui-differences.md) — Avalonia 版・WinForms 版と名前が違うところ
- [困ったときは](troubleshooting.md) — イベントが表示されない、など
