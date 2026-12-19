# メソッド

コードからカレンダーを動かすときに呼ぶメソッドの一覧です。日付の移動、イベントの変更、オプションの設定、選択の解除、
リソースの開閉と、ツールバーや描画のための補助的なメソッドがあります。

## メソッドがある場所

呼び出す相手は 2 つあります。

- **コントロール** — Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl` です。
  よく使うメソッド（移動とイベント）を持っています。
- **`calendar.Engine`** — `CalendarEngine`（名前空間 `CalendarUI`）です。3 つの UI で同じ型で、コントロールにない
  メソッド（オプション、選択、リソース、読み込み直し）も含めて、すべてのメソッドを持っています。

両方にあるメソッドは同じ動きをします（コントロールは呼び出しを `Engine` へそのまま渡します）。以下の例では、
`calendar` がコントロール、`engine` が `calendar.Engine` です。

日時は壁時計時刻（`DateTime`、`Kind=Unspecified`）で、タイムゾーンの変換はしません。`Kind=Utc` の `DateTime` だけは、
ローカル時刻に変換されます。

## メソッドの一覧

「○」はそのオブジェクトにあるもの、「—」はないものです。

| メソッド | 内容 | Avalonia | WinForms | WPF | `Engine` |
|---|---|---|---|---|---|
| [`Next`](#next) | 次の期間へ移動する | ○ | ○ | ○ | ○ |
| [`Prev`](#prev) | 前の期間へ移動する | ○ | ○ | ○ | ○ |
| [`GotoDate`](#gotodate) | 指定した日を含む期間へ移動する | ○ | ○ | ○ | ○ |
| [`GotoToday`](#gototoday) | 今日へ移動する | ○ | ○ | ○ | ○ |
| [`View`](#view)（プロパティ） | ビューを切り替える | ○ | ○ | ○ | オプション `View` |
| [`AddEvent`](#addevent) | イベントを 1 件追加する | ○ | ○ | ○ | ○ |
| [`UpdateEvent`](#updateevent) | 同じ id のイベントを置き換える | ○ | ○ | ○ | ○ |
| [`RemoveEventById`](#removeeventbyid) | イベントを削除する | ○ | ○ | ○ | ○ |
| [`GetEvents`](#getevents) | カレンダーが持っている全イベント | ○ | ○ | ○ | ○ |
| [`GetEventById`](#geteventbyid) | id でイベントを 1 件取り出す | ○ | ○ | ○ | ○ |
| [`RefetchEventsAsync`](#refetcheventsasync) | イベントソースから読み込み直す | — | — | — | ○ |
| [`SetOption`](#setoption) | オプションを 1 つ設定する | — | — | — | ○ |
| [`SetOptions`](#setoptions) | オプションをまとめて設定する | — | — | — | ○ |
| [`GetOption`](#getoption) | 今のビューでのオプションの値を読む | — | — | — | ○ |
| [`ResetOption`](#resetoption) | オプションを既定値に戻す | — | — | — | ○ |
| [`Batch`](#batch) | いくつもの変更を 1 回の更新で行う | — | — | — | ○ |
| [`Unselect`](#unselect) | 選択を解除する | — | — | — | ○ |
| [`GetResourceById`](#getresourcebyid) | id でリソースを 1 つ取り出す（v1.4 から） | — | — | — | ○ |
| [`SetResourceExpanded`](#setresourceexpanded) | リソースを開く・閉じる（v1.4 から） | — | — | — | ○ |
| [`IsResourceExpanded`](#isresourceexpanded) | リソースが開いているか（v1.4 から） | — | — | — | ○ |
| [`OpenPopup`](#openpopup) | その日の「+N more」のポップアップを開く | ○ | ○ | ○ | — |
| [`ClosePopup`](#closepopup) | 「+N more」のポップアップを閉じる | ○ | ○ | ○ | — |
| [`ClickToolbarItem`](#clicktoolbaritem) | ツールバーのボタンを名前で押す | — | ○ | ○ | — |
| [`Redraw`](#redraw) | ビューを描き直す | — | —（`Invalidate`） | ○ | — |
| [`PerformCalendarLayout`](#performcalendarlayout) | 配置をすぐに計算する | — | ○ | — | — |
| [`ToolbarItemAt`](#toolbaritemat) | その位置にあるツールバーの項目 | — | ○ | — | — |

`Engine` のそのほかのメンバー（読み取り専用の状態と補助のメソッド）は、[ページの最後](#engine) にまとめています。

## Next

```csharp
public void Next()
```

1 つ先へ進みます。進む長さはオプション `DateIncrement` です。設定していなければ、ビューの期間（`dayGridMonth` なら 1 か月、
`timeGridWeek` なら 1 週間）だけ進みます。`HiddenDays` で隠している曜日は飛ばします。

ある場所: 3 つのコントロールと `Engine`。

```csharp
calendar.Next();
```

コードから呼んだ `Next` と `Prev` は、`ValidRange` では制限されません。範囲の端で押せなくなるのはツールバーのボタンだけです。
制限したいときは、呼ぶ側で日付を確かめてください。

## Prev

```csharp
public void Prev()
```

1 つ前へ戻ります。戻る長さは [`Next`](#next) と同じ決まりです。

ある場所: 3 つのコントロールと `Engine`。

```csharp
calendar.Prev();
```

## GotoDate

```csharp
public void GotoDate(DateTime? date = null)
```

`date` を含む期間（月のビューならその月、週のビューならその週）を表示します。時刻は無視されます。`null` を渡すか
引数を省くと、今日へ移動します。このメソッドはオプション `Date` を設定します。

ある場所: 3 つのコントロールと `Engine`。

```csharp
calendar.GotoDate(new DateTime(2027, 4, 1));

DateTime current = calendar.Engine.Date;   // 今カレンダーが基準にしている日付（0 時）
```

## GotoToday

```csharp
public void GotoToday()
```

今日を含む期間を表示します。引数なしの `GotoDate()` と同じです。

ある場所: 3 つのコントロールと `Engine`。

```csharp
calendar.GotoToday();
```

## View

ビューを切り替えるメソッドはありません。コントロールの `View` プロパティにビュー名を設定します。組み込みのビューの名前は
`BuiltInViews` の定数になっています。一覧は [ビュー](view-object.md) にあります。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // "timeGridWeek" と書いても同じ
```

`Engine` では、ビューはオプション `View` です。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ListWeek);
```

知らない名前を設定すると `InvalidOperationException` になります。ビューを切り替えても、基準の日付は変わりません。

## AddEvent

```csharp
public CalendarEvent AddEvent(EventInput input)
```

イベントを 1 件追加し、追加したイベントを `CalendarEvent`（カレンダーが持っている形のイベント）で返します。
`input.Start` がないときは、追加せずに `null` を返します。

ある場所: 3 つのコントロールと `Engine`。

```csharp
CalendarEvent added = calendar.AddEvent(new EventInput
{
    Id = "42", Title = "面談",
    Start = new DateTime(2026, 12, 11, 15, 0, 0), End = new DateTime(2026, 12, 11, 16, 0, 0),
});
```

`AddEvent`・`UpdateEvent`・`RemoveEventById` は、カレンダーの中のイベントを変えます。`Events`（Avalonia・WPF）/
`CalendarEvents`（WinForms）に渡した一覧は変えません。新しい一覧を代入したとき、または渡した `ObservableCollection` が
変わったとき、カレンダーはその一覧から全イベントを作り直すので、これらのメソッドで加えた変更は消えます。
自分の一覧とメソッドの、どちらか一方に決めて使ってください。`EventInput` と `CalendarEvent` のプロパティは
[イベント](event-object.md) にあります。

## UpdateEvent

```csharp
public CalendarEvent UpdateEvent(EventInput input)

// Engine だけ
public CalendarEvent UpdateEvent(CalendarEvent @event)
```

同じ `Id` のイベントを、渡した内容で置き換え、置き換えた後のイベントを返します。`input.Id` がないとき、その id の
イベントがないとき、`input.Start` がないときは `null` を返します。

差分の更新ではなく、まるごとの置き換えです。`EventInput` に書かなかったプロパティは、省略したときの値に戻ります。
一部だけ変えたいときは、今のイベントを `ToInput()` で `EventInput` に戻し、書き換えてから渡します。

ある場所: 3 つのコントロールと `Engine`。`CalendarEvent` を受け取るほうは `Engine` だけにあります。

```csharp
CalendarEvent current = calendar.GetEventById("42");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "面談（延長）";
    input.End = current.End.AddMinutes(30);
    calendar.UpdateEvent(input);
}
```

## RemoveEventById

```csharp
public void RemoveEventById(string id)
```

その id のイベントを削除します。なければ何もしません。id は文字列です。`Id = 42` で作ったイベントの id は `"42"` です。

ある場所: 3 つのコントロールと `Engine`。

```csharp
calendar.RemoveEventById("42");
```

## GetEvents

```csharp
public IReadOnlyList<CalendarEvent> GetEvents()
```

カレンダーが持っている全イベントの一覧（コピー）を、追加または読み込みの順で返します。`EventFilter` による絞り込みの前の
一覧で、表示中の期間にも限られません。

ある場所: 3 つのコントロールと `Engine`。

```csharp
foreach (CalendarEvent ev in calendar.GetEvents())
{
    Debug.WriteLine(ev.Id + ": " + ev.Title + " " + ev.Start + " - " + ev.End);
}
```

## GetEventById

```csharp
public CalendarEvent GetEventById(string id)
```

その id のイベントを返します。なければ `null` です。

ある場所: 3 つのコントロールと `Engine`。

```csharp
CalendarEvent ev = calendar.GetEventById("42");
```

## RefetchEventsAsync

```csharp
public Task RefetchEventsAsync()
```

表示中の範囲のイベントを、イベントソース（オプション `EventSources`）からもう一度読み込みます。その範囲をすでに
読み込んでいても読み込みます。返されるタスクは、すべてのイベントソースが答えたときに完了します。イベントソースがなければ
何もしません。

ある場所: `Engine` だけ。

```csharp
await calendar.Engine.RefetchEventsAsync();
```

読み込んだイベントは、カレンダーが持っているイベントと入れ替わります。`AddEvent` で加えた変更や、保存していない
ドラッグの結果は残りません。必要な分だけ読み込む方法は [チュートリアルのステップ 6](../tutorial/06-loading.md) にあります。

## SetOption

```csharp
public void SetOption<T>(CalendarOption<T> option, T value)
```

オプションを 1 つ設定します。`option` は `CalendarOptionKeys` のフィールドです。値の型が合わないとコンパイル エラーに
なります。表示はすぐに更新されます。

ある場所: `Engine` だけ。コントロールのプロパティにもなっているオプション（`Editable`、`SlotDuration` など）は、
プロパティでも設定できます。

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

- `SetOption` は「すべてのビューでこの値を使う」という意味です。そのオプションにビュー別（`Views[名前]`）の値があれば、
  消えます。
- `Date` に `null` を設定すると、今日になります。
- Avalonia と WPF では、`Engine` から設定した値はコントロールのプロパティには反映されません（`View` だけは反映されます）。
  値は [`GetOption`](#getoption) で読んでください。

オプションの一覧は [オプション](../options/index.md) にあります。

## SetOptions

```csharp
public void SetOptions(Action<CalendarOptions> configure)
```

いくつものオプションを設定し、最後に 1 回だけ表示を更新します。関数の引数は `CalendarOptions` で、オプションと同じ名前の
プロパティを持っています。

ある場所: `Engine` だけ。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
    o.DayMaxEvents = true;
});
```

`SetOption` と違い、ここでプロパティに代入しても、ビュー別の値は残ります。`o.Views[名前]` は、そのビューだけの
オプションです。

```csharp
calendar.Engine.SetOptions(o =>
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DayMaxEvents, true));
```

## GetOption

```csharp
public T GetOption<T>(CalendarOption<T> option)
```

今のビューで実際に使われている値を返します。ビュー別の値、全体の値、ビューの既定値、オプションの既定値の順に探した
結果です。

ある場所: `Engine` だけ。

```csharp
CalendarDuration slot = calendar.Engine.GetOption(CalendarOptionKeys.SlotDuration);
bool editable = calendar.Engine.GetOption(CalendarOptionKeys.Editable);
```

`Engine.Options` のプロパティ（`engine.Options.SlotDuration` など）を読むと、全体の値（設定していなければオプションの
既定値）だけが返ります。表示に使われている値を知りたいときは `GetOption` を使ってください。

## ResetOption

```csharp
public void ResetOption(CalendarOption option)
```

オプションを、すべてのビューで既定値に戻します。`Date` を戻すと今日になります。

ある場所: `Engine` だけ。

```csharp
calendar.Engine.ResetOption(CalendarOptionKeys.SlotDuration);
```

## Batch

```csharp
public void Batch(Action action)
```

渡した処理を実行し、その中でオプションや日付をいくつ変えても、最後に 1 回だけカレンダーを計算し直します。
`DatesSet` も、最後の範囲について 1 回だけ通知されます。[`SetOptions`](#setoptions) は、これにオプションを渡す形にした
ものです。

ある場所: `Engine` だけ。

```csharp
CalendarEngine engine = calendar.Engine;
engine.Batch(() =>
{
    engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridDay);
    engine.GotoDate(new DateTime(2026, 12, 10));
});
```

## Unselect

```csharp
public void Unselect()
```

利用者がドラッグで作った選択（オプション `Selectable`）を解除し、`Unselected` を通知します。何も選択されていなければ
何もしません。

ある場所: `Engine` だけ。

```csharp
calendar.Engine.Unselect();
```

## GetResourceById

```csharp
public CalendarResource GetResourceById(string id)
```

その id のリソースを返します。なければ `null` です。入れ子の子のリソースも見つかります。v1.4 から使えます。

ある場所: `Engine` だけ。`Engine.Resources` は、すべてのリソースを返します（親のすぐ後にその子が並びます）。

```csharp
CalendarResource room = calendar.Engine.GetResourceById("a");
```

## SetResourceExpanded

```csharp
public void SetResourceExpanded(CalendarResource resource, bool expanded)
```

リソース タイムラインで、リソースの子を表示します（`true`）、または隠します（`false`）。その行のボタンを押したのと
同じです。状態が変わると `ResourceExpandChanged` が通知されます。`resource` が `null` のときは
`ArgumentNullException` になります。v1.4 から使えます。

ある場所: `Engine` だけ。

```csharp
CalendarEngine engine = calendar.Engine;
CalendarResource building = engine.GetResourceById("main");
if (building != null)
{
    engine.SetResourceExpanded(building, false);            // 閉じる
    bool expanded = engine.IsResourceExpanded(building);    // false
}
```

カレンダーに新しいリソースの一覧を渡すと、開閉の状態はすべて最初の状態に戻ります。

## IsResourceExpanded

```csharp
public bool IsResourceExpanded(CalendarResource resource)
```

リソース タイムラインで、そのリソースの子が表示されているかどうかを返します。まだ誰も開閉していないときは、リソースの
`Expanded` の値です。それが `null` なら、オプション `ResourcesInitiallyExpanded` の値です。v1.4 から使えます。

ある場所: `Engine` だけ。例は [`SetResourceExpanded`](#setresourceexpanded) にあります。

## OpenPopup

```csharp
public void OpenPopup(DateTime date)
```

その日のイベントをすべて並べたポップアップを開きます。「+N more」のリンクを押したのと同じです（`DayMaxEvents` を
使っている日グリッドのビュー）。その日が表示されていないときは、何も開きません。

ある場所: 3 つのコントロール。コントロールの `PopupDate` プロパティで、ポップアップが開いている日（なければ `null`）が
分かります。

```csharp
calendar.DayMaxEvents = true;

calendar.OpenPopup(new DateTime(2026, 12, 17));
DateTime? open = calendar.PopupDate;
calendar.ClosePopup();
```

## ClosePopup

```csharp
public void ClosePopup()
```

「+N more」のポップアップを閉じます。開いていなければ何もしません。

ある場所: 3 つのコントロール。

## ClickToolbarItem

```csharp
public bool ClickToolbarItem(string name)
```

ツールバーのボタンを押したのと同じことをします。`name` は `HeaderToolbar` に書く名前です（`prev`、`next`、`today`、
ビュー名、自分で追加したボタンの名前）。その名前のボタンがツールバーにないとき、またはボタンが押せない状態のときは
`false` を返します。

ある場所: WinForms と WPF のコントロール。Avalonia のコントロールにはありません。

::: code-group

```csharp [Avalonia]
// ClickToolbarItem はありません。ボタンが呼ぶメソッドを直接呼びます
calendar.Next();
calendar.GotoToday();
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp [WinForms]
bool clicked = calendar.ClickToolbarItem("next");
```

```csharp [WPF]
bool clicked = calendar.ClickToolbarItem("next");
```

:::

## Redraw

```csharp
public void Redraw()
```

ビューを描き直します。`CustomDrawEvent` のハンドラーが使っている自分のデータを変えたときに必要です。イベントや
オプションを変えたときは、カレンダーが自分で描き直します。

ある場所: WPF のコントロール。ほかの 2 つでは、次のようにします。

::: code-group

```csharp [Avalonia]
// 専用のメソッドはありません。描画に使う値をイベント（ExtendedProps）に持たせ、
// イベントを更新すると描き直されます。
CalendarEvent current = calendar.GetEventById("review");
if (current != null)
{
    EventInput input = current.ToInput();
    input.ExtendedProps["important"] = true;
    calendar.UpdateEvent(input);
}
```

```csharp [WinForms]
calendar.Invalidate();   // WinForms のコントロールが元から持っているメソッド
```

```csharp [WPF]
calendar.Redraw();
```

:::

## PerformCalendarLayout

```csharp
public void PerformCalendarLayout()
```

今の大きさに合わせて、ツールバーとビューの配置をその場で計算します。コントロールは描画の前に自分で計算するので、
このメソッドが必要なのは、何かを変えた直後に配置（`DayGridLayout`、`TimeGridLayout`、`ListLayout`、`TimelineLayout`、
`BodyBounds`）を読むときだけです。

ある場所: WinForms のコントロールだけ。

## ToolbarItemAt

```csharp
public ToolbarItem ToolbarItemAt(Point point)
```

コントロールのクライアント座標で、その位置にあるツールバーの項目を返します。なければ `null` です。`ToolbarItem` には
`Name`、`Kind`、`Text`、`ToolTip`、`IsEnabled`、`IsActive` があります。

ある場所: WinForms のコントロールだけ。

## Engine

`Engine` には、上のメソッドのほかにもメンバーがあります。アプリで役に立つものを挙げます。

| メンバー | 型 | 内容 |
|---|---|---|
| `Options` | `CalendarOptions` | 設定されているオプション。コントロールの `calendar.Options` も同じオブジェクトです |
| `Date` | `DateTime` | カレンダーが基準にしている日付（0 時） |
| `View` | `CalendarView` | 今のビュー（名前、タイトル、範囲）。[ビュー](view-object.md) |
| `CurrentRange` / `ActiveRange` | `DateRange` | ビューの期間 / 実際に表示している範囲。`Start` と `End` を持ち、終わりは含みません |
| `ViewDates` | `IReadOnlyList<DateTime>` | 表示している日（隠している曜日を除く） |
| `Today` / `Now` | `DateTime` | 今日の 0 時 / 現在の日時 |
| `Culture` | `CultureInfo` | 文言と書式に使われているカルチャ |
| `FilteredEvents` | `IReadOnlyList<CalendarEvent>` | `EventFilter` を通った後のイベント（表示の順） |
| `Selection` | `CalendarEvent` | 選択されている範囲を表す一時的なイベント（`Start`、`End`、`AllDay`）。なければ `null` |
| `IsLoading` | `bool` | イベントソースから読み込み中かどうか |
| `Resources` | `IReadOnlyList<CalendarResource>` | すべてのリソース（親のすぐ後に子が並びます。v1.4 から） |
| `ViewResources` | `IReadOnlyList<CalendarResource>` | 今のリソースのビューが表示しているリソース（v1.4 から） |
| `Toolbar` | `ToolbarModel` | ツールバーの項目と、その文字・状態 |
| `InvokeToolbarItem(item)` | メソッド | ツールバーの項目の動作を実行する |
| `GetButtonText(name)` | メソッド、`string` | ツールバーのボタンの文字（`ButtonText` とカルチャを反映したもの） |
| `FormatEventTime(event, start, end)` | メソッド、`string` | イベントの時刻を `EventTimeFormat` で書式にかけた文字列 |
| `EventContentText(event, start, end)` | メソッド、`string` | オプション `EventContent` がそのイベントに返す文字列。なければ `null` |
| `FirstResourceOf(event)` | メソッド、`CalendarResource` | イベントが属する最初のリソース。なければ `null`（v1.4 から） |
| `ResourceLabelText(resource, date)` | メソッド、`string` | リソースの見出しの文字（`ResourceLabelContent` を反映したもの。v1.4 から） |
| `Initialize()` | メソッド | 最初の `DatesSet` を通知し、読み込みを始める。コントロールが呼ぶので、自分で呼ぶ必要はありません |

`Engine` には、コントロールが描画やマウス入力の受け渡しに使うメンバー（`Interaction`、`InteractionPreview`、
`GhostEventId`、`PointerEvent`、`InteractionEvents`、`ViewDefinition`）もあります。アプリで使う必要はありません。

## 関連ページ

- [通知](notifications.md): カレンダーから知らされること
- [イベント](event-object.md)、[リソース](resource-object.md)、[ビュー](view-object.md)
- [オプション](../options/index.md)
- [UI による違い](../more/ui-differences.md)
