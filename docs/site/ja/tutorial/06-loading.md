# 6. 必要な分だけ読み込む

ステップ 5 では、アプリが持っている予定をすべてカレンダーに渡していました。データが多いときや、データベースにあるときは、
この方法は使えません。1 週間を表示するために 10 年分の予定を読み込むわけにはいかないからです。このステップでは、
カレンダーが表示する期間の予定を問い合わせ、利用者が別の期間へ移るとまた問い合わせるようにします。

[5. データと同期する](05-data.md) の最後のコードから始めます。

## イベントソース

**イベントソース**は、期間を受け取って、その期間のイベントを返す関数です。カレンダーは、最初に表示されたときと、
まだ読み込んでいない期間が必要になったときに、これを呼びます。

これで、データの持ち主が変わります。ステップ 5 の 2 つ目の形です。

- 持ち主は自分のデータ ストアです。カレンダーは、ストアが返したものを表示します。
- 利用者による変更（ドラッグ、リサイズ、作成）は、通知の中で**ストアに保存します**。
- 読み込み直すと、カレンダーのイベントは、ストアが返したものに入れ替わります。保存していない変更は、そのときに失われます。

::: warning イベントソースがあると、イベントの一覧は使われません
イベントソースを 1 つでも設定すると、カレンダーは `Events` / `CalendarEvents` を無視します。どちらか一方を使ってください。
:::

## Schedule が問い合わせに答えるようにする

`Schedule.cs` を変えます。コレクション `Events` をなくし、それを保つためだけにあった `Refresh`・`Rename`・`Remove` も
なくします。新しく、期間内の予定を返すメソッドを足します。

```csharp
public async Task<IEnumerable<EventInput>> LoadAsync(DateTime start, DateTime end, CancellationToken cancellationToken)
{
    await Task.Delay(500, cancellationToken);   // データベースの読み込みに時間がかかるふりをする

    var result = new List<EventInput>();
    foreach (Appointment appointment in appointments)
    {
        if (appointment.Start < end && appointment.End > start)
        {
            result.Add(ToEventInput(appointment));
        }
    }
    return result;
}
```

- **`start` は含み、`end` は含みません。** カレンダーのほかの場所と同じです。期間に少しでも重なる予定は、その期間の予定です。
- **メソッドは非同期です。** 実際の実装では、ここでデータベースへの問い合わせを `await` します。読み込みの様子が見えるように、
  `Task.Delay` で代用しています。
- **`CancellationToken` は、** 答えが届く前に利用者が別の期間へ移るとキャンセルされます。カレンダーは、遅れて届いた答えを
  捨てます。

`Add` と `Reschedule` は、コレクションの面倒を見なくてよくなるので短くなります。ファイル全体は、このページの最後にあります。

## カレンダーをイベントソースにつなぐ

イベントソースは、コントロールのプロパティにないオプションです。`calendar.Engine` から設定します。コンストラクターで、
`schedule.Events` を代入している行を消し、次のコードを足してください。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
});
```

`DelegateEventSource` は、関数からイベントソースを作ります。`info.Start` と `info.End` が、カレンダーが必要としている期間です。
表示している範囲のことで、月のビューでは、見えている前後の月の日も含みます。

読み込むものがあるように、数か月分のデータを用意します。3 行の `schedule.Add` の下にループを足して、コンストラクターの
先頭を次のようにしてください。

```csharp
DateTime today = DateTime.Today;
schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
for (int week = -8; week <= 8; week++)
{
    DateTime day = today.AddDays(7 * week);
    schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A");
}
```

## 読み込み中であることを表示する

カレンダーは、読み込みを始めたときと、すべて届いたときに `Loading` を通知します。この通知はコントロールではなく、
`calendar.Engine` にあります。コンストラクターの最後で登録します。

```csharp
calendar.Engine.Loading += Engine_Loading;
```

```csharp
private void Engine_Loading(object sender, LoadingEventArgs e)
{
    ShowStatus(e.IsLoading ? "読み込み中..." : calendar.GetEvents().Count + " 件を読み込みました");
}
```

アプリを実行します。0.5 秒ほどタイトル バーに「読み込み中...」と出て、カレンダーは空です。そのあとイベントが表示され、
タイトル バーに読み込んだ件数が出ます。「›」を押すと、次の週が読み込まれます。

![予定を読み込んだあとの週ビュー](/images/ja/tutorial-6.png)

関数が例外を投げると、カレンダーは `Engine.EventSourceFailed` を通知します。たとえば次のように表示できます。

```csharp
calendar.Engine.EventSourceFailed += (sender, e) => ShowStatus("読み込みに失敗しました: " + e.Exception.Message);
```

## 利用者が作ったものを保存する

`Calendar_EventChanged` は、すでに `schedule.Reschedule` を呼んでいます。`Reschedule` は、新しい日時を保存するだけになりました。
作成には、もう 1 行必要です。ストアは予定を保存しますが、カレンダーは、まだ読み込んでいない期間へ利用者が移るまで、
ストアに問い合わせません。そこで、新しい予定をカレンダーにも直接渡します。

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
}
```

:::

自分のデータと一緒に `AddEvent` を使ってよいのは、この場合だけです。予定を先に保存しているので、次に読み込んだときにも
同じ予定が返ってきます。

予定の変更や削除も、同じ考え方です。ストアに変更を保存してから、`calendar.UpdateEvent` や `calendar.RemoveEventById` を
呼びます。

## 読み込み直す

ほかの利用者が編集した、自分のコードがたくさんの行を変えた、というように、カレンダーの外でデータが変わったかもしれない
ときは、表示中の期間を読み込み直すようカレンダーに頼みます。

```csharp
private async Task ReloadAsync()
{
    await calendar.Engine.RefetchEventsAsync();
}
```

アプリには、そのためのボタンをツールバーに足します。`CustomButtons` で名前を付けてボタンを定義し、その名前を、
組み込みの名前と同じように `HeaderToolbar` に書きます。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.CustomButtons, new Dictionary<string, CustomButton>
{
    ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
});
calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

ウィンドウのファイルには、`Dictionary` のために `using System.Collections.Generic;` が必要です。

下の「ここまでのコード全体」では、イベントソースとボタンを 1 回の `SetOptions` でまとめて設定しています。`SetOptions` は、
複数のオプションを一度に設定します。

## いつ読み込むか: LazyFetching

アプリを実行して、タイトル バーを見ていてください。

1. 週のビューが開きます。その週が読み込まれます。
2. 「月」を押します。月は週より広いので、その月が読み込まれます。
3. もう一度「週」を押します。**何も読み込まれません。** その週は、すでに読み込んだ月の中にあるからです。
4. 「›」を何度か押します。読み込んだ月の外へ出たときにだけ、新しく読み込まれます。

これがオプション `LazyFetching` で、既定は `true` です。カレンダーは、表示する範囲が最後に読み込んだ範囲に収まっていない
ときにだけ読み込みます。`false` にすると、表示する範囲が変わるたびに読み込みます。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.LazyFetching, false);
```

## 何が表示されているかを知る: DatesSet

コントロールは、表示している範囲が変わるたびに `DatesSet` を通知します。イベントソースを使っていてもいなくても同じです。
期間に合わせて変えたいもの、たとえば自分で表示するタイトル、カレンダーの横の集計、小さな月の選択欄などに使います。
コンストラクターの最後で登録し、メソッドを足してください。

```csharp
calendar.DatesSet += Calendar_DatesSet;
```

```csharp
private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
{
    // e.End は含まない。表示している最後の日はその前の日
    ShowStatus("表示中: " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
}
```

これで、読み込まずに移動したときは表示している範囲が、読み込みが終わったときは読み込んだ件数が、タイトル バーに出ます。

- **`e.Start` と `e.End`** が、表示している範囲です。`e.End` は含みません。月のビューでは、見えている前後の月の日も含みます。
  その月だけの範囲は、`e.View.CurrentStart` と `e.View.CurrentEnd` です。
- **範囲が変わらないときは、`DatesSet` は通知されません。** 週のビュー同士を切り替えたときなどです。
- **最初の `DatesSet`** は、コントロールが画面に表示されたときに通知されます。ここでしているように、コンストラクターで
  登録してください。

イベントソースを使っていれば、データを読み込むために `DatesSet` を使う必要はありません。イベントソースが呼ばれます。

## 試してみよう

- `LazyFetching` を `false` にして、上の 4 つの手順をもう一度試します。ビューを変えるたびに読み込まれます。
- ツールバーの「再読み込み」を押します。同じ期間が読み込み直されます。
- 待ち時間を 3 秒にして、「›」を素早く 3 回押します。表示されるのは最後の期間だけです。前の読み込みはキャンセルされています。

## ここまでのコード全体

`Schedule.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CalendarUI;

// 自分のデータの 1 行です。実際のアプリではデータベースから読み込みます。
public class Appointment
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }       // カレンダーと同じく、この日時は含まない
    public bool AllDay { get; set; }
    public string Location { get; set; }
}

// 自分のデータです。カレンダーは、表示する期間の予定をここへ問い合わせます。
public class Schedule
{
    private readonly List<Appointment> appointments = new List<Appointment>();
    private int nextId = 1;

    // start 以上 end 未満の予定を、イベントにして返す
    public async Task<IEnumerable<EventInput>> LoadAsync(DateTime start, DateTime end, CancellationToken cancellationToken)
    {
        await Task.Delay(500, cancellationToken);   // データベースの読み込みに時間がかかるふりをする

        var result = new List<EventInput>();
        foreach (Appointment appointment in appointments)
        {
            if (appointment.Start < end && appointment.End > start)
            {
                result.Add(ToEventInput(appointment));
            }
        }
        return result;
    }

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay, Location = location,
        };
        appointments.Add(appointment);
        return appointment;
    }

    // カレンダーのイベントの Id から、元のデータを探す
    public Appointment Find(string eventId)
    {
        int id = int.Parse(eventId, CultureInfo.InvariantCulture);
        return appointments.Find(a => a.Id == id);
    }

    // ドラッグやリサイズのあと: 新しい日時を保存する
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
    }

    public static EventInput ToEventInput(Appointment appointment)
    {
        return new EventInput
        {
            Id = appointment.Id,
            Title = appointment.Subject,
            Start = appointment.Start,
            End = appointment.End,
            AllDay = appointment.AllDay,
            Color = appointment.AllDay ? "#00B894" : null,   // 終日の予定は緑
            ExtendedProps = new Dictionary<string, object> { ["location"] = appointment.Location },
        };
    }
}
```

ウィンドウ:

::: code-group

```csharp [Avalonia]
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    private readonly Schedule schedule = new Schedule();

    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // 表示中の期間を読み込み直す、ツールバーのボタン
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を保存する
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End は含まない。表示している最後の日はその前の日
        ShowStatus("表示中: " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "読み込み中..." : calendar.GetEvents().Count + " 件を読み込みました");
    }

    private void ShowStatus(string text)
    {
        Title = text;   // ウィンドウのタイトル バー
    }
}
```

```csharp [WinForms]
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    private readonly Schedule schedule = new Schedule();

    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // 表示中の期間を読み込み直す、ツールバーのボタン
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を保存する
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End は含まない。表示している最後の日はその前の日
        ShowStatus("表示中: " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "読み込み中..." : calendar.GetEvents().Count + " 件を読み込みました");
    }

    private void ShowStatus(string text)
    {
        Text = text;   // ウィンドウのタイトル バー
    }
}
```

```csharp [WPF]
using System;
using System.Collections.Generic;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    private readonly Schedule schedule = new Schedule();

    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // 表示中の期間を読み込み直す、ツールバーのボタン
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "");   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を保存する
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End は含まない。表示している最後の日はその前の日
        ShowStatus("表示中: " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "読み込み中..." : calendar.GetEvents().Count + " 件を読み込みました");
    }

    private void ShowStatus(string text)
    {
        Title = text;   // ウィンドウのタイトル バー
    }
}
```

:::

## 学んだこと

- イベントソースは、期間のイベントを返します。カレンダーは、期間が必要になるとこれを呼びます。イベントソースを設定すると、
  `Events` / `CalendarEvents` は無視されます。
- 変更は、通知の中で自分のストアに保存します。新しい予定は、保存してから `AddEvent` で表示します。
- `Engine.Loading` が読み込みの始まりと終わりを知らせ、`Engine.RefetchEventsAsync()` が読み込み直します。
- `LazyFetching` で、すでに読み込んである範囲を読み込み直さずに済みます。
- `DatesSet` で、表示している範囲が分かります。

リファレンス: [イベント（オプション）](../options/events.md)、[通知](../reference/notifications.md)。ほかの例:
[イベントソース](../examples/event-sources.md)、[ツールバーのボタン](../examples/toolbar-buttons.md)。

次へ: [7. リソース](07-resources.md)
