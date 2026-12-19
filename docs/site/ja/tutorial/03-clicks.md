# 3. クリックに反応する

このステップから、アプリが利用者の操作に応えるようになります。イベントをクリックするとその詳細を表示し、空いている場所を
クリックするとそこに新しいイベントを作ります。

[2. ビューとツールバー](02-views.md) の最後のコードから始めます。

## 通知

カレンダーは、利用者が何をしたかを、`EventClick` のような .NET のイベントで知らせます。「イベント」という言葉はカレンダーの
予定を指すのに使っているので、このドキュメントでは .NET のイベントを**通知**と呼びます。受け取り方は普通の .NET のイベントと
同じで、`+=` で登録します。このステップで使う通知は、3 つの UI で同じ名前です。

## クリックしたイベントを表示する

コンストラクターの最後で、`EventClick` に登録します。

```csharp
calendar.EventClick += Calendar_EventClick;
```

次に、クラスにメソッドを 2 つ足します。`ShowStatus` は、ウィンドウのタイトル バーに文字を出すだけのメソッドです。
チュートリアルにはこれで十分です。実際のアプリでは、ステータス バーやダイアログを使うことになるでしょう。

::: code-group

```csharp [Avalonia]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Title = text;   // ウィンドウのタイトル バー
}
```

```csharp [WinForms]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Text = text;   // ウィンドウのタイトル バー
}
```

```csharp [WPF]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Title = text;   // ウィンドウのタイトル バー
}
```

:::

アプリを実行して、「設計レビュー」をクリックしてください。タイトル バーに、タイトルと開始・終了の日時が出ます。

`e.Event` は、クリックされたイベントです。型は `CalendarEvent` で、渡した `EventInput` をカレンダーが整えたものです。

| | `EventInput`（渡すもの） | `CalendarEvent`（受け取るもの） |
|---|---|---|
| `Id` | 文字列か数値。省略もできる | 必ず文字列。数値は文字列になっている（`1` は `"1"`） |
| `Start`、`End` | `DateTime?` | `DateTime`。`End` は、省略していても必ず入っている |
| `AllDay` | `bool?` | `bool` |
| 書き換え | どのプロパティも設定できる | 読むだけ。変更はカレンダーを通して行う |

終日イベントの `End` は、最後の日の翌日の 0:00 です。「出張」をクリックして確かめてください。

`e.View` は表示中のビューです。`e.View.Type` がビュー名、`e.View.Title` がツールバーのタイトルの文字です。

## クリックした日時にイベントを作る

空いている場所をクリックすると、`DateClick` が通知されます。`EventClick` の行の下で登録します。

```csharp
calendar.DateClick += Calendar_DateClick;
```

メソッドを足します。

```csharp
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = e.Date,
        End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // 1 日、または 1 時間
        AllDay = e.AllDay,
    });
}
```

アプリを実行します。週のビューで空いている場所をクリックすると、そこに 1 時間のイベントができます。月のビューに切り替えて
日をクリックすると、終日イベントができます。

- **`e.Date`** は、クリックした日時です。時間グリッドでは、クリックした枠の開始時刻です（`SlotDuration` を変えなければ、
  枠は 30 分です）。日のマスや終日の段では、その日の 0:00 です。
- **`e.AllDay`** で、この 2 つを見分けます。日のマスや終日の段なら `true`、時間の枠なら `false` です。
- **`calendar.AddEvent`** は、カレンダーにイベントを 1 件追加し、追加したイベントを `CalendarEvent` で返します。
  3 つの UI にあり、ほかに `UpdateEvent`、`RemoveEventById`、`GetEventById`、`GetEvents` があります
  （[メソッド](../reference/methods.md)）。
- **`Id` には新しい GUID を使っています。** イベントごとに別の `Id` になります。

リストのビューには、クリックできる日付がありません。`DateClick` は通知されません。

::: warning 追加したイベントは、カレンダーの中にしかありません
`AddEvent` が変えるのは、カレンダーが表示している内容です。ステップ 1 で渡した配列は変わらず、どこにも保存されません。
今はこれでかまいません。カレンダーを自分のデータにつなぐ方法は、[ステップ 5](05-data.md) で扱います。
:::

## 試してみよう

- クリックで、表示する代わりにイベントを削除します。`Calendar_EventClick` を次のように変えて試し、元に戻してください。

  ```csharp
  private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
  {
      calendar.RemoveEventById(e.Event.Id);
      ShowStatus("削除しました: " + e.Event.Title);
  }
  ```

- 状態の表示にビューを出します。`Calendar_EventClick` の文字列に `" (" + e.View.Type + ")"` を足してください。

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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // 1 日、または 1 時間
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Title = text;   // ウィンドウのタイトル バー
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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // 1 日、または 1 時間
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Text = text;   // ウィンドウのタイトル バー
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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // 1 日、または 1 時間
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Title = text;   // ウィンドウのタイトル バー
    }
}
```

:::

## 学んだこと

- カレンダーは、利用者の操作を通知で知らせます。`EventClick` はクリックされたイベントを、`DateClick` はクリックされた日時と、
  それが 1 日単位かどうかを伝えます。
- 渡すのは `EventInput`、受け取るのは `CalendarEvent` です。同じイベントですが、`Id` は文字列になり、`End` は必ず入っています。
- `AddEvent` と `RemoveEventById` が変えるのは、カレンダーの中のイベントです。渡した一覧は変わりません。

通知の一覧は [通知](../reference/notifications.md) にあります。クリックのほかの例: [クリック](../examples/click-events.md)。

次へ: [4. ドラッグ・リサイズ・選択](04-editing.md)
