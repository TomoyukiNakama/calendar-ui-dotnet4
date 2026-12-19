# 4. ドラッグ・リサイズ・選択

このステップでは、利用者がマウスで予定表を編集できるようにします。イベントをドラッグして別の時刻へ移す、長さを変える、
範囲を選択してその長さのイベントを作る、の 3 つです。変更を断る方法も学びます。

[3. クリックに反応する](03-clicks.md) の最後のコードから始めます。

## 編集できるようにする

マウスでの操作は、2 つのオプションで有効にします。通知を登録している行の上に足してください。

```csharp
calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択
```

アプリを実行して、週のビューで次のことを試してください。

- 「設計レビュー」を、別の日や別の時刻へドラッグします。ドラッグ中は、元の位置のイベントが薄くなり、移動先にプレビューが
  表示されます。
- イベントの下の端にポインターを合わせ、カーソルが変わったらドラッグします。イベントが長く、または短くなります。
- 空いている場所をドラッグします。その範囲に色が付きます。
- どの操作も、途中で Esc を押すと取り消されます。

時刻は、枠 1 つ分（30 分）の刻みで動きます。月のビューでは 1 日単位で動き、時刻のあるイベントは時刻を保ちます。
終日の段と時刻の部分との間では、ドラッグできません。

## 何が変わったかを知り、取り消す

利用者がイベントを離した時点で、カレンダーはすでにそのイベントを変更しています。そのあとで `EventDrop` が通知されます。
リサイズのあとは `EventResize` です。どちらも同じ内容を伝えるので、1 つのメソッドで受け取れます。
コンストラクターの最後で登録します。

```csharp
calendar.EventDrop += Calendar_EventChanged;      // イベントを移動したあと
calendar.EventResize += Calendar_EventChanged;    // イベントをリサイズしたあと
```

メソッドを足します。

```csharp
private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // イベントを元の位置に戻す
        ShowStatus("過去へは移動できません。");
        return;
    }
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

アプリを実行します。イベントを動かすと、タイトル バーに新しい日時が出ます。次に、イベントを昨日へドラッグしてください。
イベントは元の位置に戻り、タイトル バーに理由が出ます。

- **`e.Event`** は変更後のイベント、**`e.OldEvent`** は変更前のイベントです。
- **`e.Revert()`** は変更を取り消します。アプリがその変更を受け入れられないときに呼びます。決まりに反している、
  確認に利用者が「いいえ」と答えた、保存に失敗した、といった場合です。ダイアログを閉じたあとなど、あとから呼んでもかまいません。

変更を確定する前に利用者に確認する例は、[確認して取り消す](../examples/confirm-and-revert.md) にあります。
ドラッグの**途中**で位置を断り、プレビューがそこへ進まないようにするには、制約を使います
（[ドラッグの制約](../examples/drag-constraints.md)）。

## 選択した範囲にイベントを作る

利用者が範囲選択を終えると、カレンダーは選択された範囲を通知します。この通知だけは、UI によって名前が違います。
Avalonia と WPF では `Select`、WinForms では `DatesSelected` です（WinForms のコントロールには `Select` という名前の
メソッドが元からあるためです）。

::: code-group

```csharp [Avalonia]
calendar.Select += Calendar_Select;
```

```csharp [WinForms]
calendar.DatesSelected += Calendar_DatesSelected;
```

```csharp [WPF]
calendar.Select += Calendar_Select;
```

:::

ステップ 3 のクリックと範囲選択は、長さが違うだけで同じことをします。そこで、どちらも同じメソッドを呼ぶようにします。
`Calendar_DateClick` を、次の 3 つのメソッドに置き換えてください。

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

:::

アプリを実行します。空いている場所を 10:00 から 12:00 までドラッグすると、2 時間のイベントができます。月のビューで
3 日分をドラッグすると、3 日間の終日イベントができます。クリックだけなら、これまでどおり 1 時間のイベントができます。
動かさずにクリックした場合は、範囲選択ではなく `DateClick` になるためです。

- **`e.Start` と `e.End`** が選択された範囲です。`e.End` は `EventInput.End` と同じく「含まない」終わりなので、
  そのまま渡せます。
- **`e.AllDay`** は、日を単位として選択したときに `true` です。
- **`calendar.Engine.Unselect()`** は、選択範囲の色を消します。呼ばないと、利用者がほかの場所をクリックするまで
  色が付いたままになります。

リストのビューでは、範囲選択はできません。

## 試してみよう

- 1 件だけ動かせないようにします。`EventInput` の `Editable` は、そのイベントについてオプションより優先されます。
  朝会に `Editable = false` を足してください。

  ```csharp
  new EventInput
  {
      Id = "1", Title = "朝会", Editable = false,   // このイベントは移動もリサイズもできない
      Start = today.AddHours(9), End = today.AddHours(9.5),
  },
  ```

- オプションをあと 2 つ試します。`SnapDuration` はコントロールのプロパティにないので、`calendar.Engine` から設定します。

  ```csharp
  calendar.EventResizableFromStart = true;   // 始まりの側からもリサイズできるようにする

  // 15 分刻みで移動・リサイズする
  calendar.Engine.SetOption(CalendarOptionKeys.SnapDuration, CalendarDuration.FromTimeSpan(TimeSpan.FromMinutes(15)));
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

        calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
        calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.Select += Calendar_Select;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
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

        calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
        calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.DatesSelected += Calendar_DatesSelected;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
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

        calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
        calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.Select += Calendar_Select;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "新しい予定",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void ShowStatus(string text)
    {
        Title = text;   // ウィンドウのタイトル バー
    }
}
```

:::

## 学んだこと

- `Editable` でドラッグとリサイズ、`Selectable` で範囲選択ができるようになります。
- `EventDrop` と `EventResize` は、カレンダーがイベントを変更したあとに通知されます。`e.Event` が新しい状態、
  `e.OldEvent` が前の状態で、`e.Revert()` で変更を取り消せます。
- 範囲選択は、`Select`（Avalonia・WPF）/ `DatesSelected`（WinForms）で通知されます。`End` は含まない終わりです。
- 動かさずにクリックした場合は、クリックのままです。

このステップのオプションは、すべて [操作](../options/interaction.md) にあります。ほかの例:
[ドラッグとリサイズ](../examples/drag-and-resize.md)、[選択して予定を作る](../examples/select-to-create.md)。

次へ: [5. データと同期する](05-data.md)
