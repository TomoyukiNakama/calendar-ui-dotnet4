# 7. リソース

チームの予定表では、「だれが、いつ埋まっているか」が分からなければなりません。このステップでは、予定に担当者を持たせ、
メンバーを並べて見せるビューを 2 つ足します。メンバーごとに 1 列のビューと、メンバーごとに 1 行のタイムラインです。
予定を別の列へドラッグすると、担当者が変わります。

このステップの機能は、すべて v1.4 から使えます。

[6. 必要な分だけ読み込む](06-loading.md) の最後のコードから始めます。

## リソースとは

**リソース**は、イベントが属するものです。人、会議室、設備、車両などです。カレンダーにどんなリソースがあるかを伝え、
イベントには、属するリソースを `Id` で書きます。リソースのビューは、イベントをリソースごとに分けて表示します。
ほかのビューは、これまでどおりに使えます。

## 予定に担当者を持たせる

`Schedule.cs` の `Appointment` に、プロパティを 1 つ足します。

```csharp
public class Appointment
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }       // カレンダーと同じく、この日時は含まない
    public bool AllDay { get; set; }
    public string Location { get; set; }
    public string PersonId { get; set; }    // だれの予定か
}
```

`Add` は、担当者を引数でもう 1 つ受け取ります。

```csharp
public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location, string personId)
{
    var appointment = new Appointment
    {
        Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay,
        Location = location, PersonId = personId,
    };
    appointments.Add(appointment);
    return appointment;
}
```

`ToEventInput` は、担当者を `ResourceIds` として渡します。`Color` の行は消してください。これからは、色は担当者で決まります。

```csharp
public static EventInput ToEventInput(Appointment appointment)
{
    return new EventInput
    {
        Id = appointment.Id,
        Title = appointment.Subject,
        Start = appointment.Start,
        End = appointment.End,
        AllDay = appointment.AllDay,
        ResourceIds = new object[] { appointment.PersonId },   // リソースの Id
        ExtendedProps = new Dictionary<string, object> { ["location"] = appointment.Location },
    };
}
```

- **`ResourceIds` は一覧です。** イベントは複数のリソースに属することができ、その場合はそれぞれの列に表示されます。
  ここでは、どの予定も担当者は 1 人です。
- **`ResourceIds` のないイベントは、リソースのビューには表示されません。** 月のビューなど、リソースのないビューには
  表示されます。

ウィンドウでは、サンプルの予定に担当者を付けます。コンストラクターの先頭は次のようになります。

```csharp
DateTime today = DateTime.Today;
schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
for (int week = -8; week <= 8; week++)
{
    DateTime day = today.AddDays(7 * week);
    schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
}
```

## チームのメンバーをカレンダーに伝える

リソースは `ResourceInput` で表し、`CalendarResources` に渡します。このプロパティは、3 つの UI で同じ名前です
（Avalonia と WPF のコントロールには、`Resources` という名前のメンバーが元からあるためです）。サンプル データの下に
足してください。

```csharp
// チームのメンバー。自分の色を持たないイベントは、担当者の色になる
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
    new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
};
```

- **`Id`** は、イベントが `ResourceIds` に書く値です。イベントの `Id` と同じく、文字列でも数値でもよく、文字列として
  扱われます。
- **`Title`** は、列や行の見出しです。
- **`EventBackgroundColor`** は、このリソースのイベントのうち、自分の色を持たないものの背景色です。文字色は
  `EventTextColor` です。

一覧は、ここでのように配列でも、`ObservableCollection<ResourceInput>` でもかまいません。アプリの実行中にメンバーが
増減するなら、後者を使います。`Children` で入れ子にすることもできます（[入れ子のリソース](../examples/nested-resources.md)）。

## リソースのビューを足す

ツールバーにビューを 2 つ足します。`resourceTimeGridDay` は、メンバーごとに 1 列の 1 日、`resourceTimelineWeek` は、
メンバーごとに 1 行の 1 週間です。`HeaderToolbar` と `View` の行を変えてください。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
    "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

この 2 つのボタンには、文字を付ける必要があります。ビューのボタンの文字は、既定ではビューの期間の名前なので、
「日」「週」になってしまいます。`ButtonText` で、ボタンに名前を付けます。`SetOptions` の中に足してください。

```csharp
// リソースのビューのボタンに付ける名前
o.ButtonText = new Dictionary<string, string>
{
    [BuiltInViews.ResourceTimeGridDay] = "チーム",
    [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
};
```

アプリを実行します。今日が 3 列で表示されます。佐藤、鈴木、田中です。「朝会」と「週次ミーティング」は佐藤の列に青で、
「顧客との電話」は鈴木の列に緑で出ます。

![人ごとに 1 列の表示](/images/ja/tutorial-7.png)

「チーム（タイムライン）」を押します。時間が左から右へ進み、メンバーごとに 1 行、左に名前が並びます。横にスクロールすると、
その週のほかの日が見えます。

「月」を押します。同じイベントが、いつもの月のビューに、担当者の色のまま表示されます。

時間グリッドのオプションは、リソースのビューにも効きます。`SlotMinTime` と `SlotMaxTime` を設定してあるので、
列には 7:00 から 20:00 までが表示されます。

## 担当者を決めて予定を作る

リソースのビューでは、クリックや範囲選択は、どれか 1 つのリソースの列・行の中で起こります。`DateClick` と範囲選択の通知は、
それを `e.Resource` で伝えます。ほかのビューでは、`e.Resource` は `null` です。予定を作る 3 つのメソッドを置き換えてください。

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // リソースのないビューでは person は null。最初のメンバーにする
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // リソースのないビューでは person は null。最初のメンバーにする
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // リソースのないビューでは person は null。最初のメンバーにする
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
}
```

:::

アプリを実行して、田中の列の空いている場所をドラッグしてください。新しい予定は田中のものになり、オレンジ色で表示されます。
範囲選択は、始めたリソースの中だけで広がります。

## メンバーの間でドラッグする

`Editable` はすでに `true` なので、予定を別の列・行へドラッグできます。カレンダーは、イベントの `ResourceIds` の中の
元のリソースを、新しいリソースに入れ替えます。自分のデータも合わせなければなりません。`Schedule.cs` の `Reschedule` で、
担当者も保存するようにします。

```csharp
public void Reschedule(CalendarEvent changed)
{
    Appointment appointment = Find(changed.Id);
    appointment.Start = changed.Start;
    appointment.End = changed.End;
    if (changed.ResourceIds.Count > 0)
    {
        appointment.PersonId = changed.ResourceIds[0];
    }
}
```

リソースが変わったことは、`EventDrop` で分かります。別のリソースへ移したときは `e.OldResource` と `e.NewResource` が入り、
時刻だけを変えたときは両方とも `null` です。これを状態の表示に使います。

```csharp
private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // イベントを元に戻す（日時も担当者も）
        ShowStatus("過去へは移動できません。");
        return;
    }
    schedule.Reschedule(e.Event);   // 新しい日時と担当者を保存する
    if (e.NewResource != null)
    {
        ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
    }
    else
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }
}
```

アプリを実行します。「顧客との電話」を鈴木から田中へドラッグすると、色が変わり、タイトル バーに
「顧客との電話: 鈴木 -> 田中」と出ます。「再読み込み」を押しても、田中のままです。変更が保存されているからです。

`e.Revert()` は、日時とリソースの両方を元に戻します。ドラッグの途中で特定のリソースへ移せないようにするには、
制約を使います（[リソース間のドラッグ](../examples/drag-between-resources.md)）。

## 試してみよう

- リソースのビューのオプションを 2 つ試します。

  ```csharp
  calendar.SlotWidth = 48;                     // タイムラインの枠を広くする（既定は 32）
  calendar.FilterResourcesWithEvents = true;   // 表示中の期間にイベントのないメンバーを隠す
  ```

- 1 週間を、メンバーと日ごとの列で表示します。ツールバーに `resourceTimeGridWeek` を足し、`ButtonText` にその文字を
  足してください。`calendar.DatesAboveResources = true;` にすると、日付が上、メンバーがその下になります。
- 「週次ミーティング」の担当者を 2 人にします。`ToEventInput` の `ResourceIds` には、複数の `Id` を入れられます。
  予定は両方の列に表示されます。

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
    public string PersonId { get; set; }    // だれの予定か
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

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location, string personId)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay,
            Location = location, PersonId = personId,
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

    // ドラッグやリサイズのあと: 新しい日時と担当者を保存する
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
        if (changed.ResourceIds.Count > 0)
        {
            appointment.PersonId = changed.ResourceIds[0];
        }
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
            ResourceIds = new object[] { appointment.PersonId },   // リソースの Id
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
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
        schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
        }

        // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
        };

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
            // リソースのビューのボタンに付ける名前
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "チーム",
                [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // リソースのないビューでは person は null。最初のメンバーにする
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元に戻す（日時も担当者も）
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時と担当者を保存する
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
        schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
        }

        // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
        };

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
            // リソースのビューのボタンに付ける名前
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "チーム",
                [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // リソースのないビューでは person は null。最初のメンバーにする
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元に戻す（日時も担当者も）
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時と担当者を保存する
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
        schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
        }

        // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
        };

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
            // リソースのビューのボタンに付ける名前
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "チーム",
                [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // リソースのないビューでは person は null。最初のメンバーにする
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("新しい予定", start, end, allDay, "", personId);   // 保存して
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // 表示する
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元に戻す（日時も担当者も）
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時と担当者を保存する
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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

- リソースは `ResourceInput` で表し、`CalendarResources` に渡します。イベントは `ResourceIds` でリソースを指します。
- `resourceTimeGrid...` のビューはリソースごとに 1 列、`resourceTimeline...` のビューはリソースごとに 1 行です。
- リソースは、自分のイベントに色を付けられます。
- クリックや範囲選択の `e.Resource` は、その列・行のリソースです。リソースのないビューでは `null` です。
- 別のリソースへドラッグすると `ResourceIds` が変わります。`EventDrop` は `OldResource` と `NewResource` を伝えます。

リファレンス: [リソース（オプション）](../options/resources.md)、[リソース（オブジェクト）](../reference/resource-object.md)。
ほかの例: [リソースの列](../examples/resource-columns.md)、[リソース タイムライン](../examples/resource-timeline.md)。

次へ: [8. テーマと言語](08-appearance.md)
