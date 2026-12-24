# クイック スタート: WinForms

空のフォルダーから始めて、.NET Framework 4.8 の Windows フォーム アプリを作ります。フォームに月ビューのカレンダーを出し、
イベントを 3 件表示して、イベントのクリックに反応するところまで進めます。.NET 10 のアプリ（v1.5 から）も同じ手順で作れます。
違うところは「.NET 10」の注記に書いてあります。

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
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <Reference Include="System.Drawing" />
       <Reference Include="System.Windows.Forms" />
     </ItemGroup>
   </Project>
   ```

::: tip .NET 10
.NET 10 のアプリにするときは、プロジェクト ファイルを次のように書きます。2 つの `Reference` の行の代わりに `UseWindowsForms` を
書きます。このページのほかの手順は同じです。

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
</Project>
```
:::

## 2. パッケージを追加する

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.WinForms
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.WinForms" Version="..." />` の行が追加されます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

`Program.cs` を作ります。Windows フォーム アプリに共通の内容で、カレンダーに関係するものはありません。

```csharp
// Program.cs
using System;
using System.Windows.Forms;

namespace CalendarSample
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
```

WinForms 版のコントロールには、スタイルの読み込みのような準備は要りません。

## 4. フォームにカレンダーを置く

`MainForm.cs` を作ります。フォームの中身は、`calendar` という名前のフィールドに入れたカレンダー 1 つだけです。
Windows フォーム デザイナーが書くのと同じように `InitializeComponent()` でコントロールを作り、自分のコードは
コンストラクターの続きに書きます。

```csharp
// MainForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using CalendarUI;
using CalendarUI.WinForms;

namespace CalendarSample
{
    public class MainForm : Form
    {
        private EventCalendarControl calendar;

        public MainForm()
        {
            InitializeComponent();

            calendar.CalendarEvents = CreateEvents();

            calendar.EventClick += (sender, e) =>
            {
                Text = $"クリック: {e.Event.Title}（{e.Event.Start:yyyy/MM/dd HH:mm} 開始）";
            };
        }

        // コントロールを作ります。Visual Studio のプロジェクトでは、デザイナーがこのメソッドを書きます。
        private void InitializeComponent()
        {
            calendar = new EventCalendarControl();
            calendar.Dock = DockStyle.Fill;
            calendar.View = "dayGridMonth";
            calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");

            Text = "CalendarSample";
            ClientSize = new Size(1000, 700);
            Controls.Add(calendar);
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

これでファイルは 3 つです: `CalendarSample.csproj`、`Program.cs`、`MainForm.cs`。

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

::: info .NET 10: 既定のフォント
.NET 10 のアプリでは、フォームの既定のフォントは Segoe UI 9pt です。日本語の PC の .NET Framework のアプリでは、以前からの
既定のフォント（MS UI Gothic）になります。カレンダーは文字をコントロールの `Font` で描くので、同じコードでも 2 つの
フレームワークで少し見た目が違います。同じ見た目にしたいときは、フォームの `Font` かコントロールの `Font` を設定します
（例: フォームのコンストラクターで `Font = new Font("Segoe UI", 9f);`）。
:::

このとおりにならないときは、[困ったときは](../more/troubleshooting.md) を見てください。

## コードの説明

### コントロール

```csharp
calendar = new EventCalendarControl();
calendar.Dock = DockStyle.Fill;
calendar.View = "dayGridMonth";
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

- コントロールは、名前空間 `CalendarUI.WinForms` の `EventCalendarControl` です。ツールバーもこのコントロールが自分で描きます。
- `View` は最初に表示するビューです。`dayGridMonth` は月ビューで、指定しないときの既定値でもあります。
- `HeaderToolbar` には、左・中央・右に置くものを書きます。`title` は表示中の期間、`prev` / `next` / `today` は移動のボタン、
  ビュー名はそのビューへ切り替えるボタンです。空白で区切ったものは離れて並び、コンマで区切ったものはつながった 1 組の
  ボタンになります。

### イベント

`CalendarEvents` に `EventInput` の並びを渡します。`EventInput` や `HeaderToolbar` のように UI に関係しない型は、
名前空間 `CalendarUI` にあります。

::: info WinForms では名前が違います
Avalonia 版と WPF 版のコントロールでは、このプロパティの名前は `Events` です。WinForms の `Control` には、別の用途の
`Events` というメンバーがすでにあるため、ここでは `CalendarEvents` になっています。名前が違う少数のものは
[UI による違い](../more/ui-differences.md) にまとめてあります。
:::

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

1. Visual Studio で「新しいプロジェクトの作成」を選び、名前に「(.NET Framework)」と付いた Windows フォームのテンプレートを
   選びます。フレームワークは「.NET Framework 4.8」にします。
2. [インストール](installation.md) の Visual Studio の手順で `CalendarUI.WinForms` を入れます。
3. `Form1.cs` をコードで開きます。`using CalendarUI;` と `using CalendarUI.WinForms;` を足し、フィールドを足して、
   コンストラクターの `InitializeComponent()` の後ろでコントロールを作ります。

   ```csharp
   private EventCalendarControl calendar;

   public Form1()
   {
       InitializeComponent();

       calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
       calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
       Controls.Add(calendar);
   }
   ```

4. その下に、上の手順 4 の `MainForm` のコンストラクターの残り（`calendar.CalendarEvents = ...` から後ろ）を写し、
   `CreateEvents` メソッドも `Form1` に写します。
5. 「デバッグ」→「デバッグの開始」で実行します。

::: tip .NET 10
手順 1 で、「(.NET Framework)」の付かない「Windows フォーム アプリ」のテンプレートを選び、フレームワークは .NET 10 にします。
コマンド ラインでは、`dotnet new winforms -f net10.0` で同じプロジェクトができ、`dotnet add package CalendarUI.WinForms`
でパッケージを追加できます。ほかの手順は同じです。`Program.cs` はテンプレートが作ったままにします（.NET にだけあり
.NET Framework にはない `ApplicationConfiguration.Initialize()` を呼んでいます）。
:::

コードで作る代わりに、ツールボックスからフォームに置いて、名前を `calendar` にすることもできます
（[デザイナー](../more/designer.md)）。その場合も、イベント（`CalendarEvents`）はコードで設定します。

## ここまでの状態

プロジェクトには、`calendar` という名前のカレンダー コントロールを 1 つ置いたフォームがあり、コードはフォームの
コンストラクターの `InitializeComponent()` の後ろに書いてあります。チュートリアルは、ちょうどこの状態から始まります。

## 次へ: チュートリアル

[チュートリアル](../tutorial/index.md) に進んでください。このプロジェクトに、ビュー、編集、自分のデータ、リソース、テーマを
1 回に 1 つずつ足していきます。

ほかに読むページ:

- [オプション](../options/index.md) — すべての設定と、その設定のしかた
- [デザイナー](../more/designer.md) — ツールボックス、プロパティ ウィンドウ、スマート タグ
- [困ったときは](../more/troubleshooting.md) — ツールボックスにコントロールが出ないとき、など
