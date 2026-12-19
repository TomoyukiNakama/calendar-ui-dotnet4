# 5. データと同期する

ここまでのイベントは、カレンダーの中にしかありませんでした。実際のアプリには、自分のデータがあります。データベースの行や、
自分のクラスのオブジェクトです。このステップでは、カレンダーの後ろに `Appointment` クラスを置き、両者の内容が食い違わない
ようにします。見た目は変わりませんが、実際のアプリと同じ作りになります。

[4. ドラッグ・リサイズ・選択](04-editing.md) の最後のコードから始めます。

## 何が問題か

カレンダーは、イベントの写しを自分で持っています。写しは渡された一覧から作られ、それ以降は次の 3 つが成り立ちます。

1. **`AddEvent`・`UpdateEvent`・`RemoveEventById` が変えるのは写しです。** 渡した一覧は変わりません。
2. **ドラッグとリサイズが変えるのも写しです。** 渡した一覧も、その中の `EventInput` も変わりません。
3. **一覧を代入し直すと、カレンダーは一覧から写しを作り直します。** 写しにだけ加えた変更は、すべて消えます。
   追加したイベントはなくなり、ドラッグしたイベントは元の位置に戻ります。

ステップ 4 のアプリで確かめられます。コードが `Events` / `CalendarEvents` に新しい一覧を代入した瞬間に、利用者が作った
イベントも、動かした結果も、すべて失われます。

そこで、どちらか一方をデータの持ち主に決め、すべての変更が持ち主に届くようにします。安全な形は 2 つあります。

| 形 | しくみ | 向いている場面 |
|---|---|---|
| **自分の一覧が持ち主** | `ObservableCollection<EventInput>` を渡し、変更は**すべて**そのコレクションに対して行います。利用者がマウスで加えた変更は、コレクションに書き戻します | 最初に全部読み込んで、メモリに持っておくデータ。このステップ |
| **自分のデータ ストアが持ち主で、カレンダーが問い合わせる** | カレンダーが、表示する期間のイベントをストアから読み込みます。変更はストアに保存します | データベースや Web サービス。[ステップ 6](06-loading.md) |

うまくいかないのは、混ぜて使うことです。コレクションを渡して**おきながら** `AddEvent` を呼ぶ、といった使い方です。

## 自分のクラス

プロジェクトに新しいファイル `Schedule.cs` を足します。データのクラスと、データとカレンダーのイベントをまとめて管理する
クラスを入れます。UI に関係しないので、Avalonia・WinForms・WPF で同じです。

```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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

// 自分のデータと、それをカレンダーに表示するためのイベントです。
public class Schedule
{
    private readonly List<Appointment> appointments = new List<Appointment>();
    private int nextId = 1;

    // カレンダーに表示するもの。Events[i] は常に appointments[i] から作る
    public ObservableCollection<EventInput> Events { get; } = new ObservableCollection<EventInput>();

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay, Location = location,
        };
        appointments.Add(appointment);
        Events.Add(ToEventInput(appointment));
        return appointment;
    }

    // カレンダーのイベントの Id から、元のデータを探す
    public Appointment Find(string eventId)
    {
        int id = int.Parse(eventId, CultureInfo.InvariantCulture);
        return appointments.Find(a => a.Id == id);
    }

    // ドラッグやリサイズのあと: 新しい日時を書き戻す
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
        Refresh(appointment);
    }

    public void Rename(Appointment appointment, string subject)
    {
        appointment.Subject = subject;
        Refresh(appointment);
    }

    public void Remove(Appointment appointment)
    {
        int index = appointments.IndexOf(appointment);
        appointments.RemoveAt(index);
        Events.RemoveAt(index);
    }

    // 変わったデータの EventInput を、新しいものに置き換える
    private void Refresh(Appointment appointment)
    {
        Events[appointments.IndexOf(appointment)] = ToEventInput(appointment);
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

下から順に読んでください。

- **`ToEventInput` は、予定をイベントに変えるただ 1 つの場所です。** カレンダーに何を表示するかは、ここで決まります。
  件名がタイトルになり、終日の予定は緑になります。
- **`Id` が両者を結び付けます。** イベントは予定の `Id` を受け継ぎます。カレンダーがイベントについて何かを通知してきたら、
  `Find` が `CalendarEvent.Id`（必ず文字列）から予定を探します。
- **`ExtendedProps` は、アプリ独自のデータを運びます。** カレンダーは中身を見ません。`CalendarEvent` にコピーされるので、
  通知の中で読めます。ここでは場所を入れています。
- **`Events` は `ObservableCollection<EventInput>` です。** カレンダーは、このコレクションの変化を追いかけます。
  要素を追加・削除・置き換えすると、表示が変わります。
- **どのメソッドも、予定とコレクションを一緒に変えます。** `Add` は両方に追加し、`Remove` は両方から削除します。
  `Rename` と `Reschedule` は、予定を変えたあとで、その `EventInput` を新しいものに**置き換えます**。

::: warning 書き換えではなく、置き換える
カレンダーは、コレクションの要素が置き換えられたことには気付きます。`EventInput` のプロパティが書き換えられたことには
気付きません。`Events[0].Title = "..."` と書いても、画面は変わりません。`Refresh` のように、必ず新しい `EventInput` を
コレクションに入れてください。
:::

## ウィンドウにつなぐ

ウィンドウは、カレンダーを直接操作する代わりに、`Schedule` を使うようにします。まず、クラスにフィールドを足します。

```csharp
private readonly Schedule schedule = new Schedule();
```

コンストラクターでは、イベントの配列を予定に置き換え、カレンダーにコレクションを渡します。

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
calendar.Events = schedule.Events;
```

```csharp [WinForms]
DateTime today = DateTime.Today;
schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
calendar.CalendarEvents = schedule.Events;
```

```csharp [WPF]
DateTime today = DateTime.Today;
schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
calendar.Events = schedule.Events;
```

:::

次に、`Calendar_EventClick`、`Calendar_DateClick`、範囲選択のメソッド、`Calendar_EventChanged` を、次のものに置き換えます。
`AddNewEvent` は要らなくなるので、削除してください。

::: code-group

```csharp [Avalonia]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // イベントを元の位置に戻す
        ShowStatus("過去へは移動できません。");
        return;
    }
    schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

```csharp [WinForms]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // イベントを元の位置に戻す
        ShowStatus("過去へは移動できません。");
        return;
    }
    schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

```csharp [WPF]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // 選択範囲の色を消す
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // イベントを元の位置に戻す
        ShowStatus("過去へは移動できません。");
        return;
    }
    schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

:::

アプリを実行します。動きはこれまでと同じですが、目に見えない違いが 2 つあります。利用者が作った予定はすべて自分の一覧に
入り、動かした結果はすべて書き戻されます。

メソッドの変わったところです。

- **作成**は、`calendar.AddEvent` を呼ばなくなりました。`schedule.Add` を呼ぶとコレクションに追加され、カレンダーが
  自分で新しい要素を表示します。
- **クリック**は、場所を `e.Event.ExtendedProps` から読んでいます。予定そのものが必要なら、`schedule.Find(e.Event.Id)` を
  呼びます。
- **移動とリサイズ**は、最後に `schedule.Reschedule(e.Event)` を呼びます。この行は忘れやすく、忘れたときの動きは
  分かりにくいものになります。イベントは利用者が離した位置に留まりますが、それはコレクションがほかの理由で変わるまでです。
  変わった時点で、カレンダーはコレクションから全イベントを作り直し、イベントは元の日時に戻ってしまいます。
- **`e.Revert()` が先です。** 変更を断ったときは、何も書き戻しません。

## コードから変更・削除する

利用者がダイアログで予定を編集した、削除した、というようにアプリが予定を変えるときは、`Schedule` のメソッドを呼びます。
コレクションを渡している間は、カレンダーを直接変えないでください。

比べるために、**カレンダー**を持ち主にして、コレクションを使わない場合の書き方も示します。`UpdateEvent` はイベントを
まるごと置き換えるので、今のイベントを `ToInput()` で取り出し、変えたいところだけ書き換えて渡します。

```csharp
// 追加: カレンダーが作ったイベントが返る
CalendarEvent added = calendar.AddEvent(new EventInput
{
    Id = "42", Title = "面談",
    Start = DateTime.Today.AddHours(15), End = DateTime.Today.AddHours(16),
});

// 更新: 今のイベントを取り出し、変えたいところだけ書き換えて渡す
CalendarEvent current = calendar.GetEventById("42");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "面談（延長）";
    input.End = current.End.AddMinutes(30);
    calendar.UpdateEvent(input);
}

// 削除
calendar.RemoveEventById("42");
```

カレンダーがすべてのデータを持ち、必要なときに `GetEvents()` で取り出す、という小さなツールならこれで十分です。
コレクションと組み合わせないでください。

## 試してみよう

- クリックで削除します。`Calendar_EventClick` を次のように変えて試し、元に戻してください。

  ```csharp
  private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
  {
      Appointment appointment = schedule.Find(e.Event.Id);
      schedule.Remove(appointment);
      ShowStatus("削除しました: " + appointment.Subject);
  }
  ```

- 落とし穴を実際に見てみます。`schedule.Reschedule(e.Event);` の行をコメントにします。「設計レビュー」を別の日へ動かし、
  空いている場所をクリックして予定を作ってください。「設計レビュー」が元の位置に戻ります。確かめたら行を元に戻してください。

## ここまでのコード全体

`Schedule.cs` は、上に載せたものです。ウィンドウは次のとおりです。

::: code-group

```csharp [Avalonia]
using System;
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
        calendar.Events = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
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
    private readonly Schedule schedule = new Schedule();

    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
        calendar.CalendarEvents = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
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
    private readonly Schedule schedule = new Schedule();

    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A");
        schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B");
        schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪");
        calendar.Events = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("新しい予定", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        schedule.Add("新しい予定", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // 選択範囲の色を消す
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // イベントを元の位置に戻す
            ShowStatus("過去へは移動できません。");
            return;
        }
        schedule.Reschedule(e.Event);   // 新しい日時を自分のデータに書き戻す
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

- カレンダーは、渡されたイベントの写しを使います。一覧を代入し直したとき、または `ObservableCollection` が変わったときに、
  写しは作り直されます。
- データの持ち主を 1 つに決めます。`ObservableCollection<EventInput>` を渡すなら、変更はすべてコレクションに対して行い、
  `AddEvent`・`UpdateEvent`・`RemoveEventById` は呼びません。
- コレクションの要素は置き換えます。`EventInput` のプロパティを書き換えても、表示は変わりません。
- `EventDrop` と `EventResize` の結果は、`Id` でオブジェクトを探して、自分のデータに書き戻します。
- `ExtendedProps` で、イベントにアプリ独自のデータを持たせられます。

リファレンス: [イベント（オブジェクト）](../reference/event-object.md)、[イベント（オプション）](../options/events.md)、
[メソッド](../reference/methods.md)。

次へ: [6. 必要な分だけ読み込む](06-loading.md)
