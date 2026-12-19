# はじめかた（WinForms）

空の .NET Framework 4.8 プロジェクトから始めて、フォームに月表示のカレンダーを出し、イベントを 3 件表示して、
クリックしたイベントの名前を画面に出すところまでを作ります。

ここではファイルをすべて手で書きます。Visual Studio のテンプレートとデザイナーを使う場合は、
最後の [Visual Studio のテンプレートから始める場合](#visual-studio-のテンプレートから始める場合) を見てください。

## 必要なもの

- Windows と、.NET SDK および .NET Framework 4.8 の開発環境（Visual Studio 2022 の「.NET デスクトップ開発」を入れると両方そろいます）
- `CalendarUI.WinForms` と `CalendarUI.Core` の `.nupkg` を置いたフォルダーと、そのフォルダーのパッケージ ソース登録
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
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <Reference Include="System.Drawing" />
       <Reference Include="System.Windows.Forms" />
     </ItemGroup>
   </Project>
   ```

## 2. パッケージを入れる

1. `CalendarSample` フォルダーでコマンド プロンプトか PowerShell を開きます。
2. 次のコマンドを実行します。

   ```powershell
   dotnet add package CalendarUI.WinForms
   ```

   `CalendarSample.csproj` に `<PackageReference Include="CalendarUI.WinForms" Version="..." />` の行が増えます。
   `CalendarUI.Core` は自動で一緒に入ります。

## 3. アプリの起動部分を書く

`Program.cs` を作ります。WinForms のアプリに共通の内容で、カレンダーに関係する設定はありません。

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

WinForms 版はスタイルの読み込みなどの準備が要りません。

## 4. フォームにカレンダーを置く

`MainForm.cs` を作ります。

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
        private readonly EventCalendarControl calendar;
        private readonly Label statusLabel;

        public MainForm()
        {
            Text = "CalendarSample";
            ClientSize = new Size(1000, 700);
            Padding = new Padding(16);
            BackColor = Color.White;

            calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
            calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");

            statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.BottomLeft,
                Text = "イベントをクリックしてください",
            };

            Controls.Add(calendar);
            Controls.Add(statusLabel);

            calendar.CalendarEvents = CreateEvents();

            calendar.EventClick += (sender, e) =>
            {
                statusLabel.Text = $"クリック: {e.Event.Title}（{e.Event.Start:yyyy/MM/dd HH:mm} 開始）";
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

これでファイルは 3 つです（`CalendarSample.csproj`、`Program.cs`、`MainForm.cs`）。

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

```csharp
calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
```

- コントロールの名前は `EventCalendarControl`（名前空間 `CalendarUI.WinForms`）です。ツールバーもこのコントロールの中に描かれます。
- `View` は最初に表示するビューです。`dayGridMonth` は月表示で、指定しないときの既定値でもあります。
- `EventInput` や `HeaderToolbar` など、UI に関係しない型は名前空間 `CalendarUI` にあります。

### ツールバー

`HeaderToolbar` には、左・中央・右に置くものの名前を書きます。

- `title` は表示中の期間、`prev` / `next` / `today` は移動のボタン、ビュー名（`dayGridMonth` など）はそのビューへ切り替えるボタンです。
- 空白で区切ると離れて並び、コンマで区切るとつながった 1 組のボタンになります。
- 指定しないときは、左に `title`、右に `today prev,next` です。

デザイナーのプロパティ グリッドでは、同じ内容を `prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay` のように
「左 | 中央 | 右」の 1 つの文字列で書けます。

### イベント

`CalendarEvents` に `EventInput` の並びを渡します。

> Avalonia 版と WPF 版ではこのプロパティの名前は `Events` です。WinForms では `Events` という名前を `Control` がすでに
> 別の用途で使っているため、`CalendarEvents` になっています。

- `Start` と `End` は `DateTime` です。**壁時計時刻**（画面に出したいそのままの日時）として扱い、タイムゾーンの変換はしません。
- `AllDay = true` で終日のイベントになります。終日のイベントの `End` は、その日を含みません
  （上の「出張」は 2 日後と 3 日後の 2 日間）。
- `Color` はそのイベントの色です。指定しないイベントは既定の色になります。
- `Id` は、あとでイベントを探したり更新したりするときに使います。

配列の代わりに `ObservableCollection<EventInput>` を渡すと、追加や削除がそのまま表示に反映されます。

### クリックを受け取る

`EventClick` はイベントがクリックされたときの通知です。`e.Event` にクリックされたイベント（`Title`、`Start`、`End`、`Id` など）が入っています。
日付のマスや時間帯のクリックは `DateClick` で受け取れます。

## Visual Studio のテンプレートから始める場合

1. Visual Studio で「新しいプロジェクトの作成」を開き、名前に「(.NET Framework)」と付いた Windows フォームのテンプレートを選びます。
2. 「フレームワーク」で「.NET Framework 4.8」を選んでプロジェクトを作ります。
3. [インストール](install.md) の Visual Studio の手順で `CalendarUI.WinForms` を入れます。
4. `Form1.cs` をコードで開き、上の `MainForm` のコンストラクターの中身を、`Form1` のコンストラクターの `InitializeComponent();` の
   後ろに書きます。フィールド 2 つ（`calendar`、`statusLabel`）、`CreateEvents` メソッド、`using CalendarUI;` と
   `using CalendarUI.WinForms;` も `Form1` に写します。
5. 「デバッグ」→「デバッグの開始」で実行します。

コードで置く代わりに、ツールボックスからフォームに置いてプロパティ グリッドで設定することもできます（[デザイナー](designer.md)）。
その場合も、イベント（`CalendarEvents`）はコードで設定します。

## 次に読むページ

- [イベント](events.md) — 追加・更新・削除、`ObservableCollection`、あとから読み込む方法
- [ビュー](views.md) — 使えるビューとツールバー、日付の移動
- [オプション](options.md) — 設定のしかたと一覧
- [操作](interaction.md) — ドラッグでの移動、長さの変更、範囲選択
- [見た目](appearance.md) — テーマ、色、書式、言語
- [デザイナー](designer.md) — ツールボックス、プロパティ グリッド、スマートタグ
- [UI ごとの違い](ui-differences.md) — Avalonia 版・WPF 版と名前が違うところ
- [困ったときは](troubleshooting.md) — コントロールがツールボックスに出ない、など
