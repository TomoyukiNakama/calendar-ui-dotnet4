# 2. ビューとツールバー

「ビュー」は、イベントの見せ方です。月の表、時刻の軸が付いた週、リストなどがあります。このステップでは、週のビューに
切り替え、利用者がツールバーのボタンでビューを切り替えられるようにし、いくつかのオプションで週のビューを調整します。

[1. イベントを表示する](01-events.md) の最後のコードから始めます。

## ビューを切り替える

ステップ 1 の `View` の行を、次のように変えます。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // "timeGridWeek" と書いても同じ
```

アプリを実行します。今日を含む週が、1 日 1 列で表示されます。時刻は上から下へ進みます。「朝会」は 9:00 の位置に、
30 分の高さで出ます。「出張」は、時刻の上にある終日の段に出ます。

組み込みのビューは次のとおりです。

| ビュー | 表示 |
|---|---|
| `dayGridMonth`、`dayGridWeek`、`dayGridDay` | 日のマスの中にイベントが積まれます。`dayGridMonth` が既定のビューです |
| `timeGridWeek`、`timeGridDay` | 1 日 1 列で、時刻の軸が付きます。上に終日イベントの段があります |
| `listDay`、`listWeek`、`listMonth`、`listYear` | 期間内のイベントを、日ごとの見出しの下にリストで並べます |
| `timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` | 時間が左から右へ進みます（v1.4 から） |
| `resourceTimeGridDay`、`resourceTimeGridWeek` | リソースごとに列を分けた時間グリッド（v1.4 から）。[7. リソース](07-resources.md) で使います |
| `resourceTimelineDay`、`resourceTimelineWeek`、`resourceTimelineMonth`、`resourceTimelineYear` | リソースごとに行を分けたタイムライン（v1.4 から） |

名前は大文字と小文字を区別します。知らない名前を設定すると `InvalidOperationException` になります。ビューごとの例は、
[週ビュー](../examples/week-view.md) や [リスト ビュー](../examples/list-view.md) などのページにあります。

## 利用者が切り替えられるようにする: ツールバー

カレンダーの上にある帯がツールバーです。ここまでは、左にタイトル、右に「今日」「‹」「›」のボタンが出ていました
（Windows の地域の形式が日本語以外のときは、文言は「Today」などの英語になります。以下も同じです）。
ツールバーに何を置くかは `HeaderToolbar` で決めます。`View` の行の上に、次の行を足してください。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

3 つの文字列は、ツールバーの左・中央・右です。それぞれに、置くものの名前を並べます。

| 名前 | 内容 |
|---|---|
| `title` | 表示している期間（「2026年12月」など）。ボタンではなく文字です |
| `prev`、`next` | 前の期間・次の期間へ移るボタン |
| `today` | 今日へ戻るボタン。今日が表示されている間は押せません |
| ビュー名（`timeGridWeek` など） | そのビューに切り替えるボタン。表示中のビューのボタンは、押された状態で表示されます |

**コンマ**で区切った名前は、つながった 1 組のボタンになります。**空白**で区切った名前は、離れて並びます。
`"prev,next today"` は、2 つのボタンの組と、離れた「今日」ボタンです。

アプリを実行して、「月」「週」「日」を押してください。ビューを切り替えても、日付はそのままです。週のビューから
切り替えると、その週を含む月が表示されます。

ビューのボタンの文字は、そのビューが表示する期間の名前です（「月」「週」「日」）。
そのため、`timeGridWeek` と `listWeek` のように同じ期間のビューを並べると、どちらも「週」になります。
文字の変え方は [ステップ 8](08-appearance.md) で扱います。

## コードから移動する

ボタンが呼んでいるメソッドは、自分でも呼べます。自分で用意したボタンやメニューから使うときなどです。3 つの UI で同じです。

```csharp
calendar.Next();                                  // 次の期間へ（週のビューなら翌週）
calendar.Prev();                                  // 前の期間へ
calendar.GotoToday();                             // 今日へ戻る
calendar.GotoDate(new DateTime(2027, 4, 1));      // この日を含む期間へ
```

このアプリでは使いません。移動はツールバーに任せます。

## 週のビューを調整する

ビューの見た目や動きは、オプションで変えます。よく使うオプションは、コントロールのプロパティになっています。
`GotoDate` の行の下に、次の行を足してください。

```csharp
calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
calendar.NowIndicator = true;                     // 現在時刻の線
```

![ツールバーのある週ビュー](/images/ja/tutorial-2.png)

- **`FirstDay`** は、週の最初の曜日です（既定は日曜）。月のビューの列の並びも変わります。
- **`SlotMinTime` と `SlotMaxTime`** は、時間グリッドに表示する時間帯です（既定は 0:00 から 24:00）。0:00 からの長さを
  `TimeSpan` で指定します。
- **`NowIndicator`** は、今日の列の現在時刻の位置に線を引きます。

すべてのオプションがコントロールのプロパティになっているわけではありません。プロパティにないものは、`calendar.Engine`
から設定します。`Engine` は 3 つの UI で同じ型です。

```csharp
// 土曜と日曜を表示しない
calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

[オプションの設定方法](../options/index.md) 以下のページに、2 つの設定方法と、全オプションの型・既定値があります。
`HiddenDays` の行は、アプリには足さないでください。このチュートリアルでは土日も表示します。

## 試してみよう

- ツールバーにリストのビューを足します。右の部分を `"dayGridMonth,timeGridWeek,timeGridDay listWeek"` に変えてください。
  4 つ目のボタンが出ますが、文字は 2 つ目と同じ「週」です。確かめたら元に戻してください。
- `calendar.HeaderToolbar = HeaderToolbar.None;` で、ツールバーを消します。
- オプションをあと 2 つ試します。

  ```csharp
  calendar.SlotDuration = TimeSpan.FromMinutes(15);   // 1 行を 30 分ではなく 15 分にする
  calendar.WeekNumbers = true;                        // 月のビューに週番号を表示
  ```

## ここまでのコード全体

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
        calendar.NowIndicator = true;                     // 現在時刻の線
    }
}
```

```csharp [WinForms]
using System;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.CalendarEvents = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
        calendar.NowIndicator = true;                     // 現在時刻の線
    }
}
```

```csharp [WPF]
using System;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
        calendar.NowIndicator = true;                     // 現在時刻の線
    }
}
```

:::

## 学んだこと

- `View` でビューを切り替えます。名前は `BuiltInViews` にあります。
- `HeaderToolbar` は左・中央・右に分かれていて、`title`、`prev`、`next`、`today`、ビュー名を置きます。
  コンマはボタンをつなげ、空白は離します。
- `Next()`、`Prev()`、`GotoToday()`、`GotoDate()` で、コードから移動します。
- よく使うオプションはコントロールのプロパティです。どのオプションも `calendar.Engine` から設定できます。

次へ: [3. クリックに反応する](03-clicks.md)
