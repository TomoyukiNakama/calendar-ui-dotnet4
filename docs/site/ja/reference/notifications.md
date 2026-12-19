# 通知

カレンダーは、起きたことを .NET のイベントでアプリに知らせます。日付がクリックされた、イベントがドロップされた、
範囲が選択された、表示する日付が変わった、などです。このドキュメントでは「イベント」をカレンダー上の予定の意味で使うので、
こうした .NET のイベントのことは **通知** と呼びます。

受け取り方は、普通の .NET のイベントと同じです。

```csharp
calendar.EventClick += (sender, e) => Debug.WriteLine(e.Event.Title);
```

## 通知がある場所

- **コントロール**（Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl`）には、よく使う 8 つの
  通知があります。
- **`calendar.Engine`**（`CalendarEngine`。3 つの UI で同じ）には、その 8 つのうち 7 つと、それ以外の通知があります。
  コントロールの通知は `Engine` の通知をそのまま伝えているので、どちらで受け取っても同じです。

名前が違うものが 1 つあります。範囲選択が確定したときの通知は、Avalonia と WPF では `Select`、WinForms では
`DatesSelected` です（WinForms のコントロールには `Select()` メソッドが元からあるためです）。`Engine` では、どの UI でも
`Select` です。

Avalonia と WPF の通知も、ルーティング イベントではなく普通の .NET のイベントです。引数の日時はすべて壁時計時刻
（`DateTime`、`Kind=Unspecified`）で、終わりの日時は常に「その日時を含まない」終わりです。

## 通知の一覧

「JavaScript」は、このライブラリが手本にした JavaScript のライブラリ EventCalendar で、対応するコールバックの名前です。

| 通知 | いつ | Avalonia | WinForms | WPF | `Engine` | 引数 | JavaScript |
|---|---|---|---|---|---|---|---|
| [`DatesSet`](#datesset) | 表示している範囲が変わった | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSetEventArgs` | `datesSet` |
| [`DateClick`](#dateclick) | 日や時刻がクリックされた | `DateClick` | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` | `dateClick` |
| [`EventClick`](#eventclick) | イベントがクリックされた | `EventClick` | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` | `eventClick` |
| [`EventDrop`](#eventdrop) | イベントがドラッグで移動された | `EventDrop` | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` | `eventDrop` |
| [`EventResize`](#eventresize) | イベントの長さが変えられた | `EventResize` | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` | `eventResize` |
| [`Select`](#select) | 範囲が選択された | `Select` | `DatesSelected` | `Select` | `Select` | `SelectEventArgs` | `select` |
| [`ResourceExpandChanged`](#resourceexpandchanged) | リソースが開閉された（v1.4 から） | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandEventArgs` | `resourceExpand` |
| [`CustomDrawEvent`](#customdrawevent) | イベントが描かれる直前 | `CustomDrawEvent` | `CustomDrawEvent` | `CustomDrawEvent` | — | UI ごとの `EventDrawingEventArgs` | — |
| [`EventDragStart`](#eventdragstart) | ドラッグが始まった | — | — | — | `EventDragStart` | `CalendarEventEventArgs` | `eventDragStart` |
| [`EventDragStop`](#eventdragstop) | ドラッグが終わった・取り消された | — | — | — | `EventDragStop` | `CalendarEventEventArgs` | `eventDragStop` |
| [`EventResizeStart`](#eventresizestart) | リサイズが始まった | — | — | — | `EventResizeStart` | `CalendarEventEventArgs` | `eventResizeStart` |
| [`EventResizeStop`](#eventresizestop) | リサイズが終わった・取り消された | — | — | — | `EventResizeStop` | `CalendarEventEventArgs` | `eventResizeStop` |
| [`EventPointerEnter`](#eventpointerenter) | ポインターがイベントに乗った | — | — | — | `EventPointerEnter` | `CalendarEventEventArgs` | `eventMouseEnter` |
| [`EventPointerLeave`](#eventpointerleave) | ポインターがイベントから離れた | — | — | — | `EventPointerLeave` | `CalendarEventEventArgs` | `eventMouseLeave` |
| [`Unselected`](#unselected) | 選択が解除された | — | — | — | `Unselected` | `EventArgs` | `unselect` |
| [`Loading`](#loading) | イベントソースの読み込みが始まった・終わった | — | — | — | `Loading` | `LoadingEventArgs` | `loading` |
| [`EventSourceFailed`](#eventsourcefailed) | イベントソースが例外を投げた | — | — | — | `EventSourceFailed` | `EventSourceFailedEventArgs` | — |
| [`StateChanged`](#statechanged) | カレンダーの表示内容が何か変わった | — | — | — | `StateChanged` | `EventArgs` | — |

引数の型は、`EventDrawingEventArgs` を除いて名前空間 `CalendarUI` にあり、3 つの UI で共通です。

## DatesSet

画面に表示している日付の範囲が変わったときに通知されます。`Next`、`Prev`、`GotoDate`、ツールバーのボタン、
別の日付を表示するビューへの切り替えの後です。範囲が同じなら通知されません（同じ週の中で `timeGridWeek` から
`listWeek` に切り替えても、通知されません）。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `datesSet`。

| `DatesSetEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Start` | `DateTime` | 表示している最初の日 |
| `End` | `DateTime` | 表示している最後の日の翌日（この日時は含みません） |
| `StartStr` / `EndStr` | `string` | `Start` / `End` を `2026-11-29T00:00:00` の形にした文字列 |
| `View` | `CalendarView` | 変わった後のビュー。[ビュー](view-object.md) |

```csharp
calendar.DatesSet += (sender, e) =>
{
    // e.Start 以上、e.End 未満の日が表示されている
    Debug.WriteLine(e.View.Type + ": " + e.Start + " - " + e.End + " / " + e.View.Title);
};
```

月のビューでは、`Start` と `End` は、一緒に表示されている前後の月の日を含みます（2026 年 12 月を日曜始まりで表示すると、
11 月 29 日と 1 月 3 日）。その月だけの範囲は `e.View.CurrentStart` と `e.View.CurrentEnd` です。

最初の `DatesSet` は、コントロールが画面に現れたときに通知されます。ハンドラーはそれより前（ウィンドウやフォームの
コンストラクターなど）で登録してください。

| UI | 最初の `DatesSet` |
|---|---|
| Avalonia | コントロールが画面のツリーに加わったとき |
| WinForms | コントロールのハンドルが作られたとき |
| WPF | コントロールが読み込まれたとき（`Loaded`） |

## DateClick

空いている場所（日のマス、終日の段、時間枠、タイムラインの中）がクリックされたときに通知されます。何も設定しなくても
通知されます。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `dateClick`。

| `DateClickEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Date` | `DateTime` | クリックした日の 0 時。時間枠では、クリックした時刻を `SnapDuration` の刻みに切り下げた時刻 |
| `DateStr` | `string` | `Date` を `yyyy-MM-ddTHH:mm:ss` の形にした文字列 |
| `AllDay` | `bool` | 日がクリックされたなら `true`（日のマス、終日の段、1 日 1 列のタイムライン）、時刻なら `false` |
| `View` | `CalendarView` | 今のビュー |
| `Resource` | `CalendarResource` | リソースのビューでは、クリックした列・行のリソース（v1.4 から）。ほかは `null` |

```csharp
calendar.DateClick += (sender, e) =>
{
    Debug.WriteLine(e.DateStr + " allDay=" + e.AllDay + " view=" + e.View.Type);
};
```

- `Selectable` が有効でも、動かさずにクリックすれば `DateClick` です。`SelectMinDistance` 以上動かすと範囲選択になります。
- `ValidRange` の外の日をクリックしても、通知されません。
- リストのビューには、日付のクリックはありません。

## EventClick

イベントがクリックされたときに通知されます。ドラッグできるイベントでも、`EventDragMinDistance` より小さい動きで離せば
クリックになります。リストのビューの行と、「+N more」のポップアップの中のイベントもクリックできます。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `eventClick`。

| `CalendarEventEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Event` | `CalendarEvent` | クリックされたイベント。[イベント](event-object.md) |
| `View` | `CalendarView` | 今のビュー |

```csharp
calendar.EventClick += (sender, e) =>
{
    Debug.WriteLine(e.Event.Id + ": " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
};
```

## EventDrop

利用者がイベントを別の日・時刻・リソースへドラッグして離した後に通知されます（オプション `Editable`）。ハンドラーが
呼ばれた時点で、カレンダーの中のイベントはすでに新しい日時になっています。カレンダーに渡した一覧は変わらないので、
変更の保存はここで行います。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `eventDrop`。

| `EventChangeEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Event` | `CalendarEvent` | 変更後のイベント |
| `OldEvent` | `CalendarEvent` | 変更前のイベント |
| `Delta` | `CalendarDuration` | 移動した量。`EventResize` では 0 |
| `StartDelta` | `CalendarDuration` | 始まりの側からのリサイズで、始まりが動いた量。それ以外は 0 |
| `EndDelta` | `CalendarDuration` | 終わりの側からのリサイズで、終わりが動いた量。それ以外は 0 |
| `OldResource` / `NewResource` | `CalendarResource` | 別のリソースへ移したときの、移動元 / 移動先のリソース（v1.4 から）。それ以外は両方 `null` |
| `View` | `CalendarView` | 今のビュー |
| `Revert()` | メソッド | 変更を取り消し、イベントを元の日時（とリソース）に戻す |

動いた量は `Seconds` に入っています（1 日後へ移すと `Seconds == 86400` で、`Days` は 0 のままです）。前へ動かしたときは
負の値です。[時間の長さ](duration-object.md) を見てください。

```csharp
calendar.EventDrop += (sender, e) =>
{
    TimeSpan movedBy = TimeSpan.FromSeconds(e.Delta.Seconds);
    Debug.WriteLine(e.Event.Title + ": " + e.OldEvent.Start + " -> " + e.Event.Start + " (" + movedBy + ")");
    if (e.NewResource != null)
    {
        Debug.WriteLine("  " + e.OldResource.Title + " -> " + e.NewResource.Title);
    }
};
```

- `Revert()` は、後から（たとえば確認のダイアログを閉じた後に）呼んでもかまいません。
- ドラッグして元と同じ位置に離したときも通知されます。動いたかどうかは `e.Delta.IsZero`（と `e.NewResource`）で分かります。
- Esc で取り消したとき、制約で断られた位置で離したときは、通知されません。

確認してから取り消す例の全体は [確認して取り消す](../examples/confirm-and-revert.md) にあります。

## EventResize

利用者がイベントの端をドラッグして長さを変えた後に通知されます（オプション `Editable`）。引数は
[`EventDrop`](#eventdrop) と同じ `EventChangeEventArgs` です。終わりが動いた量は `EndDelta`、始まりが動いた量
（`EventResizableFromStart` のとき）は `StartDelta` に入り、`Delta` は 0 です。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `eventResize`。

```csharp
calendar.EventResize += (sender, e) =>
{
    TimeSpan endBy = TimeSpan.FromSeconds(e.EndDelta.Seconds);
    Debug.WriteLine(e.Event.Title + ": 終わり " + e.Event.End + "（" + endBy.TotalMinutes + " 分）");
};
```

## Select

利用者が空いている場所をドラッグして、日や時間帯の選択を終えたときに通知されます（オプション `Selectable`）。
コントロールの通知の名前が、UI によって違います。

::: code-group

```csharp [Avalonia]
calendar.Selectable = true;
calendar.Select += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

```csharp [WinForms]
calendar.Selectable = true;
calendar.DatesSelected += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

```csharp [WPF]
calendar.Selectable = true;
calendar.Select += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

:::

ある場所: 3 つのコントロール（Avalonia と WPF は `Select`、WinForms は `DatesSelected`）と `Engine`（どの UI でも
`Select`）。JavaScript: `select`。

| `SelectEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Start` | `DateTime` | 選択の始まり |
| `End` | `DateTime` | 選択の終わり（この日時は含みません）。日の選択なら、最後の日の翌日の 0 時 |
| `StartStr` / `EndStr` | `string` | `Start` / `End` を `yyyy-MM-ddTHH:mm:ss` の形にした文字列 |
| `AllDay` | `bool` | 日を選択したなら `true`、時間帯を選択したなら `false` |
| `View` | `CalendarView` | 今のビュー |
| `Resource` | `CalendarResource` | リソースのビューでは、選択したリソース（v1.4 から）。ほかは `null` |

選択した範囲は、解除されるまで色が付いたまま残ります。選択した範囲にイベントを作って選択を解除する処理は、
`Engine` で受け取れば、どの UI でも同じコードで書けます。

```csharp
CalendarEngine engine = calendar.Engine;
engine.Select += (sender, e) =>
{
    engine.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    engine.Unselect();
};
```

## ResourceExpandChanged

リソース タイムラインで、子を持つリソースが開閉されたときに通知されます。行のボタンで開閉したときも、
`Engine.SetResourceExpanded` で状態が変わったときも通知されます。v1.4 から使えます。

ある場所: 3 つのコントロールと `Engine`。JavaScript: `resourceExpand`。

| `ResourceExpandEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Resource` | `CalendarResource` | 開閉されたリソース。[リソース](resource-object.md) |
| `Expanded` | `bool` | 子が表示されるようになったなら `true` |
| `View` | `CalendarView` | 今のビュー |

```csharp
calendar.ResourceExpandChanged += (sender, e) =>
    Debug.WriteLine(e.Resource.Title + ": " + (e.Expanded ? "開いた" : "閉じた"));
```

## CustomDrawEvent

イベントが描かれる直前に通知されます。`e.Bounds` の中に自分で描いて、`e.Handled = true` にします。`Handled` を
`true` にしなかったイベントは、いつもどおりに描かれます。日のマス、時間グリッド、「+N more」のポップアップ、
タイムラインのイベントの部分ごとに通知されます。リストのビューの行と背景イベントは対象外です。

ある場所: 3 つのコントロール。`Engine` にはありません。JavaScript に対応するものはありません。

引数の型の名前は 3 つの UI で同じ `EventDrawingEventArgs` ですが、UI ごとの別の型で、描画に使う型もそれぞれの UI のものです。

| メンバー | Avalonia | WinForms | WPF | 内容 |
|---|---|---|---|---|
| 描画先 | `Context`（`DrawingContext`） | `Graphics`（`System.Drawing.Graphics`） | `Context`（`DrawingContext`） | ここに描きます |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` | イベントの領域 |
| `Event` | `CalendarEvent` | `CalendarEvent` | `CalendarEvent` | 描くイベント |
| `Title` | `string` | `string` | `string` | タイトル（オプション `EventContent` があればその文字列） |
| `TimeText` | `string` | `string` | `string` | 書式にかけた時刻。終日のイベントと、`EventContent` が文字列を返したときは空 |
| `Background` / `Foreground` | `IBrush` | `Color` | `Brush` | 既定の描画が使う色 |
| `IsTimed` | `bool` | `bool` | `bool` | 時間グリッドの時間枠に置かれる縦長の箱なら `true`、横長の帯なら `false` |
| `Handled` | `bool` | `bool` | `bool` | `true` にすると既定の描画をしません |

::: code-group

```csharp [Avalonia]
// using System.Globalization; using Avalonia; using Avalonia.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Context.FillRectangle(Brushes.Gold, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, FontStyle.Normal, FontWeight.Normal, FontStretch.Normal),
        calendar.FontSize * 0.85, Brushes.Black);
    using (e.Context.PushClip(e.Bounds))
    {
        e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    }
    e.Handled = true;
};
```

```csharp [WinForms]
// using System.Drawing; using System.Windows.Forms;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);
    TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black,
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    e.Handled = true;
};
```

```csharp [WPF]
// using System; using System.Globalization; using System.Windows; using System.Windows.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Context.DrawRectangle(Brushes.Gold, null, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, calendar.FontStyle, calendar.FontWeight, calendar.FontStretch),
        calendar.FontSize * 0.85, Brushes.Black, VisualTreeHelper.GetDpi(calendar).PixelsPerDip)
    {
        MaxTextWidth = Math.Max(1, e.Bounds.Width - 8),
        MaxLineCount = 1,
        Trimming = TextTrimming.CharacterEllipsis,
    };
    e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    e.Handled = true;
};
```

:::

ハンドラーは描画のたびに呼ばれるので、中で重い処理をしないでください。カスタム描画の詳しい説明は
[テーマと見た目](../more/theming.md) と [イベントの表示を変える](../examples/custom-event-content.md) にあります。

## EventDragStart

イベントのドラッグが実際に始まったとき、つまりボタンを押したままポインターを `EventDragMinDistance` 以上動かしたときに
通知されます。`e.Event` はドラッグされているイベントです。

ある場所: `Engine` だけ。JavaScript: `eventDragStart`。引数: `CalendarEventEventArgs`（`Event`、`View`）。

```csharp
calendar.Engine.EventDragStart += (sender, e) => Debug.WriteLine("ドラッグ開始: " + e.Event.Title);
```

ドラッグの通知は、`EventDragStart`、`EventDragStop`、（イベントが変わる）、`EventDrop` の順に届きます。

## EventDragStop

ドラッグが終わったときに通知されます。利用者がイベントを離したとき、Esc を押したとき、ドラッグが断られたときです。
イベントが変わる前、`EventDrop` より前に届くので、`e.Event` はまだ元の日時です。取り消されたドラッグでは、これが最後の
通知です。

ある場所: `Engine` だけ。JavaScript: `eventDragStop`。引数: `CalendarEventEventArgs`。

```csharp
calendar.Engine.EventDragStop += (sender, e) => Debug.WriteLine("ドラッグ終了: " + e.Event.Title);
```

## EventResizeStart

イベントのリサイズが始まったとき（ポインターを `EventDragMinDistance` 以上動かしたとき）に通知されます。

ある場所: `Engine` だけ。JavaScript: `eventResizeStart`。引数: `CalendarEventEventArgs`。

```csharp
calendar.Engine.EventResizeStart += (sender, e) => Debug.WriteLine("リサイズ開始: " + e.Event.Title);
```

## EventResizeStop

リサイズが終わったとき、または取り消されたときに通知されます。イベントが変わる前、`EventResize` より前に届くので、
`e.Event` はまだ元の日時です。

ある場所: `Engine` だけ。JavaScript: `eventResizeStop`。引数: `CalendarEventEventArgs`。

```csharp
calendar.Engine.EventResizeStop += (sender, e) => Debug.WriteLine("リサイズ終了: " + e.Event.Title);
```

## EventPointerEnter

ポインターがイベントの上に乗ったときに通知されます。ステータス バーに詳細を出す、といった用途に使えます。

ある場所: `Engine` だけ。JavaScript: `eventMouseEnter`。引数: `CalendarEventEventArgs`。

```csharp
calendar.Engine.EventPointerEnter += (sender, e) => Debug.WriteLine("乗った: " + e.Event.Title);
```

## EventPointerLeave

ポインターがイベントから離れたときに通知されます。あるイベントから別のイベントへ直接移ったときは、前のイベントの
`EventPointerLeave`、次のイベントの `EventPointerEnter` の順に届きます。

ある場所: `Engine` だけ。JavaScript: `eventMouseLeave`。引数: `CalendarEventEventArgs`。

```csharp
calendar.Engine.EventPointerLeave += (sender, e) => Debug.WriteLine("離れた: " + e.Event.Title);
```

## Unselected

選択が解除されたときに通知されます。

- `UnselectAuto` が `true`（既定）で、カレンダーの中の別の場所がクリックされたとき
- 新しいドラッグ・リサイズ・範囲選択が始まったとき
- `Engine.Unselect()` を呼んだとき

ある場所: `Engine` だけ。JavaScript: `unselect`。引数: `EventArgs`（データなし）。

```csharp
calendar.Engine.Unselected += (sender, e) => Debug.WriteLine("選択が解除された");
```

## Loading

イベントソース（オプション `EventSources`）からの読み込みが始まったときに `IsLoading == true` で、実行中の読み込みが
すべて終わったときに `IsLoading == false` で通知されます。今の状態は `Engine.IsLoading` で読めます。

ある場所: `Engine` だけ。JavaScript: `loading`。

| `LoadingEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `IsLoading` | `bool` | 読み込みが始まったなら `true`、すべて終わったなら `false` |

```csharp
calendar.Engine.Loading += (sender, e) => Debug.WriteLine(e.IsLoading ? "読み込み中..." : "完了");
```

## EventSourceFailed

イベントソースが読み込みの途中で例外を投げたときに通知されます。ほかのイベントソースのイベントは表示されます。

ある場所: `Engine` だけ。JavaScript に対応するものはありません。

| `EventSourceFailedEventArgs` のメンバー | 型 | 内容 |
|---|---|---|
| `Source` | `IEventSource` | 失敗したイベントソース |
| `Exception` | `Exception` | 投げられた例外 |

```csharp
calendar.Engine.EventSourceFailed += (sender, e) => Debug.WriteLine("読み込みに失敗: " + e.Exception.Message);
```

## StateChanged

カレンダーが表示する内容の何かが変わった後に通知されます（オプション、日付、イベント、選択、進行中のドラッグなど）。
コントロールは、この通知で描き直します。データを持たず、頻繁に通知されるので、アプリで必要になることはほとんどありません。
上の個別の通知を使ってください。

ある場所: `Engine` だけ。JavaScript に対応するものはありません。引数: `EventArgs`。

## オプションになっているコールバック

ここにありそうで、ないものがあります。次のものは通知ではなく、関数を受け取るオプションです。`Engine.SetOptions` で
設定します。説明は [オプション](../options/index.md) にあります。

| オプション | 呼ばれるとき |
|---|---|
| `DragConstraint` / `ResizeConstraint` / `SelectConstraint` | ドラッグの途中で、その位置を許可するかどうかを尋ねるとき |
| `NoEventsClick` | リストのビューの「予定はありません」の文字がクリックされたとき |
| `EventFilter`、`EventOrder` | どのイベントをどの順で表示するかを決めるとき |
| `EventContent`、`MoreLinkContent`、`WeekNumberContent`、`ResourceLabelContent` | 表示する文字を作るとき |

## 関連ページ

- [メソッド](methods.md)
- [イベント](event-object.md)、[リソース](resource-object.md)、[ビュー](view-object.md)、[時間の長さ](duration-object.md)
- [チュートリアル: クリックに反応する](../tutorial/03-clicks.md) と [ドラッグ・リサイズ・選択](../tutorial/04-editing.md)
- [UI による違い](../more/ui-differences.md)
