# 操作（クリック・ドラッグ・リサイズ・選択）

カレンダーの上でのマウス操作を、アプリで受け取る方法を説明します。日付やイベントのクリック、イベントのドラッグ移動と
リサイズ（長さの変更）、日や時間帯の範囲選択ができます。操作の結果は通知（.NET のイベント）で届き、移動やリサイズは
`Revert()` で取り消せます。

日時はすべて壁時計時刻（`DateTime`、`Kind=Unspecified`）で、タイムゾーンの変換はしません。

## 最小の例

クリックは何も設定しなくても通知されます。ドラッグとリサイズは `Editable`、範囲選択は `Selectable` を `true` にすると使えます。

**Avalonia・WPF**

```csharp
calendar.Editable = true;      // ドラッグで移動・リサイズ
calendar.Selectable = true;    // ドラッグで範囲選択

calendar.DateClick += (sender, e) => Console.WriteLine("日付: " + e.Date);
calendar.EventClick += (sender, e) => Console.WriteLine("イベント: " + e.Event.Title);
calendar.EventDrop += (sender, e) => Console.WriteLine($"移動: {e.Event.Title} → {e.Event.Start}");
calendar.EventResize += (sender, e) => Console.WriteLine($"長さ変更: {e.Event.Title} → {e.Event.End}");
calendar.Select += (sender, e) => Console.WriteLine($"選択: {e.Start} ～ {e.End}");
```

**WinForms**

```csharp
calendar.Editable = true;      // ドラッグで移動・リサイズ
calendar.Selectable = true;    // ドラッグで範囲選択

calendar.DateClick += (sender, e) => Console.WriteLine("日付: " + e.Date);
calendar.EventClick += (sender, e) => Console.WriteLine("イベント: " + e.Event.Title);
calendar.EventDrop += (sender, e) => Console.WriteLine($"移動: {e.Event.Title} → {e.Event.Start}");
calendar.EventResize += (sender, e) => Console.WriteLine($"長さ変更: {e.Event.Title} → {e.Event.End}");
calendar.DatesSelected += (sender, e) => Console.WriteLine($"選択: {e.Start} ～ {e.End}");   // WinForms では DatesSelected
```

`calendar` は、Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl` です。
範囲選択の通知だけ名前が違い、Avalonia と WPF は `Select`、WinForms は `DatesSelected` です
（WinForms のコントロールには、フォーカスを移す `Select()` メソッドが元からあるためです）。

Avalonia と WPF では、XAML の属性でも設定できます。

```xml
<cal:EventCalendar x:Name="Calendar" Editable="True" Selectable="True" />
```

## 設定と通知の一覧

### 設定（オプション）

「コントロール」に ○ があるものは、コントロールのプロパティとして設定できます（3 つの UI で同じ名前）。
ないものは `calendar.Engine.SetOptions(o => ...)` で設定します。既定値と型は [オプション](options.md) の一覧にあります。

| オプション | コントロール | 内容 |
|---|---|---|
| `Editable` | ○ | イベントをドラッグで移動・リサイズできるようにする |
| `EventStartEditable` | | 移動だけを許可・禁止する（未設定なら `Editable` に従う） |
| `EventDurationEditable` | | リサイズだけを許可・禁止する（未設定なら `Editable` に従う） |
| `EventResizableFromStart` | ○ | 始まりの側からもリサイズできるようにする |
| `Selectable` | ○ | 日や時間帯をドラッグで範囲選択できるようにする |
| `UnselectAuto` | ○ | カレンダーのほかの場所をクリックしたら選択を解除する |
| `SelectBackgroundColor` | ○ | 選択範囲の色（[見た目のカスタマイズ](appearance.md)） |
| `SnapDuration` | | 時間枠で、移動・リサイズ・選択が動く刻み |
| `EventDragMinDistance` | | ドラッグやリサイズが始まるまでに動かす距離 |
| `SelectMinDistance` | | 範囲選択が始まるまでに動かす距離 |
| `DragScroll` | ○ | ドラッグ中、端に近づくと自動でスクロールする |
| `DragConstraint` / `ResizeConstraint` / `SelectConstraint` | | 移動・リサイズ・選択を位置によって断る関数 |
| `Pointer` | ○ | 時間枠の上で、ポインターの位置の時刻を示す枠を表示する |

### 通知

| 通知 | Avalonia | WinForms | WPF | 引数 | いつ |
|---|---|---|---|---|---|
| 日付のクリック | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` | 日のマスや時間枠をクリックしたとき |
| イベントのクリック | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` | イベントをクリックしたとき |
| 移動の確定 | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` | ドラッグしたイベントを離して、日時が変わったあと |
| リサイズの確定 | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` | リサイズを終えて、長さが変わったあと |
| 範囲選択の確定 | `Select` | `DatesSelected` | `Select` | `SelectEventArgs` | 範囲選択を終えたとき |

次の通知はコントロールにはなく、どの UI でも `calendar.Engine` から受け取ります。

| 通知（`Engine`） | 引数 | いつ |
|---|---|---|
| `EventDragStart` / `EventDragStop` | `CalendarEventEventArgs` | ドラッグが始まったとき / 終わったとき（取り消しも含む） |
| `EventResizeStart` / `EventResizeStop` | `CalendarEventEventArgs` | リサイズが始まったとき / 終わったとき（取り消しも含む） |
| `EventPointerEnter` / `EventPointerLeave` | `CalendarEventEventArgs` | ポインターがイベントの上に乗ったとき / 離れたとき |
| `Unselected` | `EventArgs` | 選択が解除されたとき |

```csharp
var engine = calendar.Engine;
engine.EventDragStart += (sender, e) => Console.WriteLine("ドラッグ開始: " + e.Event.Title);
engine.EventDragStop += (sender, e) => Console.WriteLine("ドラッグ終了: " + e.Event.Title);
engine.EventResizeStart += (sender, e) => Console.WriteLine("リサイズ開始: " + e.Event.Title);
engine.EventResizeStop += (sender, e) => Console.WriteLine("リサイズ終了: " + e.Event.Title);
engine.EventPointerEnter += (sender, e) => Console.WriteLine("ポインターが乗った: " + e.Event.Title);
engine.EventPointerLeave += (sender, e) => Console.WriteLine("ポインターが離れた: " + e.Event.Title);
engine.Unselected += (sender, e) => Console.WriteLine("選択が解除された");
```

`Engine` には `DateClick`・`EventClick`・`EventDrop`・`EventResize`・`Select` もあります。コントロールの通知はこれらをそのまま
伝えているので、どちらで受け取っても同じです（`Engine` 側の範囲選択の通知は、WinForms でも `Select` という名前です）。

## クリック

### 日付のクリック（DateClick）

日のマス、終日の段、時間枠の空いている場所をクリックすると `DateClick` が通知されます。

```csharp
calendar.DateClick += (sender, e) =>
{
    // e.Date: クリックした日（0:00）、時間枠ならその枠の開始時刻
    // e.AllDay: 日のマス・終日の段なら true、時間枠なら false
    // e.Resource: リソースのビューでは、その列・行のリソース（ほかは null）
    Console.WriteLine($"{e.DateStr} allDay={e.AllDay} view={e.View.Type}");
};
```

| プロパティ | 型 | 内容 |
|---|---|---|
| `Date` | `DateTime` | クリックした日の 0:00。時間枠では、クリックした位置を `SnapDuration` の刻みに合わせた時刻 |
| `DateStr` | `string` | `Date` を `yyyy-MM-ddTHH:mm:ss` の形にした文字列 |
| `AllDay` | `bool` | 日を単位とする場所（日のマス、終日の段、1 日 1 列のタイムライン）なら `true` |
| `View` | `CalendarView` | 表示中のビュー（`Type` がビュー名、`Title` がタイトル） |
| `Resource` | `CalendarResource` | リソースのビューでクリックした列・行のリソース（v1.4 から）。ほかのビューでは `null` |

- `Selectable` が `true` のときも、動かさずにクリックすれば `DateClick` になります（`SelectMinDistance` 以上動かすと範囲選択）。
- `ValidRange` で表示できる範囲を絞っているとき、範囲の外の日をクリックしても通知されません。
- リスト表示（`listWeek` など）には日付のクリックはありません。

### イベントのクリック（EventClick）

イベントをクリックすると `EventClick` が通知されます。引数の `Event` がクリックされたイベント（`CalendarEvent`）、
`View` が表示中のビューです。

```csharp
calendar.EventClick += (sender, e) =>
{
    Console.WriteLine($"{e.Event.Id}: {e.Event.Title} {e.Event.Start} - {e.Event.End}");
};
```

- ドラッグできるイベントでも、`EventDragMinDistance` より小さい動きで離せばクリックになります。
- リスト表示の行と、「+N more」（ほか N 件）のポップアップの中のイベントもクリックできます（ドラッグはできません）。
- 自分で付けたデータは `e.Event.ExtendedProps` から取り出せます（[イベント（予定）](events.md)）。

### ポインターが乗った・離れた

ポインターがイベントの上に乗ると `Engine.EventPointerEnter`、離れると `Engine.EventPointerLeave` が通知されます。
ステータス バーに詳細を出す、といった用途に使えます。別のイベントへ直接移ったときは、前のイベントの
`EventPointerLeave`、次のイベントの `EventPointerEnter` の順に届きます。

## ドラッグで移動する

`Editable` を `true` にすると、イベントをドラッグして別の日・別の時刻へ移せます。

- 時間枠（`timeGridWeek` など）では、時刻が `SnapDuration` の刻みで動きます。別の日の列へも移せます。
- 日のマス（`dayGridMonth` など）と終日の段では、日単位で動きます。時刻のあるイベントは時刻を保ったまま日だけが変わります。
- タイムライン（v1.4 から）では横方向に動きます。
- リソースのビュー（v1.4 から）では、別のリソースの列・行へも移せます（[リソース](resources.md)）。
- 終日の段と時間枠の間は移せません（終日のイベントを時刻のあるイベントに変えることはできません）。
- リスト表示と「+N more」のポップアップの中ではドラッグできません。背景イベント（`Display = EventDisplay.Background`）も動かせません。

ドラッグ中は、元の位置のイベントが薄くなり、移動先にプレビューが表示されます。離すとイベントの日時が変わり、
`EventDrop` が通知されます。

通知の順序は次のとおりです。

1. `EventDragMinDistance` 以上動かすと `Engine.EventDragStart`
2. 離すと `Engine.EventDragStop`（引数の `Event` は変更前のイベント）
3. イベントが新しい日時に変わる
4. `EventDrop`

Esc で取り消したとき、制約で断られた位置で離したときは、2 までで終わり、イベントは変わりません。

### 移動だけ・リサイズだけを許可する

`EventStartEditable` は移動、`EventDurationEditable` はリサイズの可否を、`Editable` とは別に決めます。
どちらもコントロールのプロパティにはないので、`Engine` から設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Editable = true;
    o.EventDurationEditable = false;   // 移動はできるが、リサイズはできない
});
```

### イベントごとに可否を変える

`EventInput` の `Editable`・`StartEditable`・`DurationEditable` で、イベントごとに決められます。

```csharp
calendar.Engine.SetOptions(o => o.Editable = true);

// このイベントだけ、移動もリサイズもさせない
calendar.AddEvent(new EventInput
{
    Id = "fixed", Title = "定例会議", Editable = false,
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
});

// このイベントは移動できるが、長さは変えられない
calendar.AddEvent(new EventInput
{
    Id = "lunch", Title = "昼休み", DurationEditable = false,
    Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
});
```

移動できるかどうかは、次の順に見て、最初に値が設定されているもので決まります（リサイズは `Start` を `Duration` に読み替えます）。

1. イベントの `StartEditable`
2. オプション `EventStartEditable`
3. イベントの `Editable`
4. オプション `Editable`

オプション `EventStartEditable` を設定すると、イベントの `Editable` より優先されることに注意してください。
イベントごとに変えたいときは、オプションは `Editable` だけを使うか、イベントの `StartEditable` / `DurationEditable` で指定します。

## リサイズ（長さを変える）

`Editable` が `true` のとき、イベントの終わりの端をドラッグすると長さを変えられます。

| 場所 | つまむ端 |
|---|---|
| 時間枠 | 下端（`EventResizableFromStart` が `true` なら上端も） |
| 日のマス、終日の段、タイムライン | 右端（`EventResizableFromStart` が `true` なら左端も） |

- 端にポインターを合わせると、カーソルが上下または左右の矢印に変わります。
- 時間枠では `SnapDuration` の刻み、日のマスと終日の段では日単位で変わります。
- 時間枠では 1 刻み、日のマスでは 1 日より短くはできません。
- 確定すると `EventResize` が通知されます。途中の通知は `Engine.EventResizeStart` / `Engine.EventResizeStop` です
  （順序は移動のときと同じです）。

```csharp
calendar.EventResizableFromStart = true;   // 始まりの側からも変えられるようにする
```

## 範囲選択

`Selectable` を `true` にすると、空いている場所をドラッグして日や時間帯を選択できます。離すと `Select`
（WinForms は `DatesSelected`）が通知されます。新しい予定を作る画面を開く、といった用途に使います。

| プロパティ（`SelectEventArgs`） | 型 | 内容 |
|---|---|---|
| `Start` | `DateTime` | 選択の始まり |
| `End` | `DateTime` | 選択の終わり。**この時刻は含みません**（日の選択なら、最後の日の翌日の 0:00） |
| `StartStr` / `EndStr` | `string` | `yyyy-MM-ddTHH:mm:ss` の形の文字列 |
| `AllDay` | `bool` | 日を選択したなら `true`、時間帯を選択したなら `false` |
| `View` | `CalendarView` | 表示中のビュー |
| `Resource` | `CalendarResource` | リソースのビューで、選択したリソース（v1.4 から）。ほかのビューでは `null` |

- 日のマスと終日の段では日単位、時間枠では `SnapDuration` の刻みで選択されます。
- 始めた位置より前へドラッグしても選択できます（`Start` が早いほうになります）。
- リスト表示では選択できません。
- リソースのビューでは、選択は始めたリソースの中だけで広がります。
- 選択範囲は、確定したあとも色が付いたまま残ります。

### 選択した範囲に予定を作る

```csharp
var engine = calendar.Engine;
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

コントロールの `Events`（WinForms は `CalendarEvents`）に `ObservableCollection<EventInput>` を渡している場合は、
`AddEvent` ではなくそのコレクションに追加してください（[イベント（予定）](events.md)）。

### 選択を解除する

選択は次のときに解除され、`Engine.Unselected` が通知されます。

- `UnselectAuto` が `true`（既定）で、カレンダーの中の別の場所をクリックしたとき
- 新しいドラッグ・リサイズ・範囲選択を始めたとき
- コードから `Unselect()` を呼んだとき

```csharp
calendar.Engine.Unselect();
```

`Unselect()` はコントロールにはなく、`Engine` のメソッドです。`UnselectAuto` を `false` にすると、クリックでは解除されなくなります。

## スナップと最小距離

```csharp
calendar.Engine.SetOptions(o =>
{
    o.SnapDuration = TimeSpan.FromMinutes(15);   // 15 分刻みで動かす（既定は SlotDuration と同じ）
    o.EventDragMinDistance = 10;                 // 10 動かすまではクリックとして扱う（既定 5）
    o.SelectMinDistance = 10;                    // 範囲選択も同じ（既定 5）
});
```

- `SnapDuration` は、時間枠での移動・リサイズ・選択と、`DateClick` の時刻の刻みです。設定しなければ、スロットの長さ
  （`SlotDuration`、既定 30 分）と同じになります。日のマスでは常に 1 日単位です。
- `EventDragMinDistance` はドラッグとリサイズ、`SelectMinDistance` は範囲選択が始まるまでの距離です。それより小さい動きで
  離すと、クリック（`EventClick` / `DateClick`）になります。単位は Avalonia と WPF では DIP（96 DPI での 1 ピクセル）、
  WinForms ではピクセルです。

## ドラッグ中の自動スクロール（DragScroll）

`DragScroll` が `true`（既定）のとき、ドラッグ・リサイズ・範囲選択の途中でポインターが表示範囲の端に近づくと、
その方向へ自動でスクロールします。端に近いほど速く動きます。タイムラインでは縦横の両方に動きます。
止めたいときは `calendar.DragScroll = false` にします。

## 制約（位置によって断る）

`DragConstraint`・`ResizeConstraint`・`SelectConstraint` は、「その位置を許可するか」を返す関数です。操作の途中で
ポインターが動くたびに呼ばれ、`false` を返した位置にはプレビューが進みません（最後に許可された位置に留まり、
カーソルが禁止のマークになります）。断られた位置で離すと、移動とリサイズは取り消され、選択は破棄されます。

```csharp
calendar.Engine.SetOptions(o =>
{
    // 土曜・日曜には移動させない
    o.DragConstraint = info =>
        info.Event.Start.DayOfWeek != DayOfWeek.Saturday && info.Event.Start.DayOfWeek != DayOfWeek.Sunday;

    // 4 時間より長くさせない
    o.ResizeConstraint = info => info.Event.End - info.Event.Start <= TimeSpan.FromHours(4);

    // 今日より前は選択させない
    o.SelectConstraint = info => info.Start >= DateTime.Today;
});
```

| 関数 | 引数 | 引数の中身 |
|---|---|---|
| `DragConstraint` | `EventChangeEventArgs` | `Event` が移動先の候補、`OldEvent` が元のイベント。リソースのビューでは `Event.ResourceIds` も移動先のもの |
| `ResizeConstraint` | `EventChangeEventArgs` | `Event` が変更後の候補、`OldEvent` が元のイベント |
| `SelectConstraint` | `SelectEventArgs` | `Start`・`End` が選択範囲の候補、`Resource` が選択を始めたリソース |

ほかのイベントと重なる位置へは移動させない例です。

```csharp
var engine = calendar.Engine;
engine.SetOptions(o => o.DragConstraint = info =>
    !engine.GetEvents().Any(other =>
        other.Id != info.Event.Id &&
        other.Start < info.Event.End && other.End > info.Event.Start));
```

（`Any` を使うので、ファイルの先頭に `using System.Linq;` が必要です。）

- 関数はポインターが動くたびに呼ばれます。データベースへの問い合わせのような重い処理は入れないでください。
- 関数の引数の `Revert()` は何もしません。
- 離したあとに確認して取り消したいときは、制約ではなく `EventDrop` / `EventResize` の `Revert()` を使います（次の節）。

## EventDrop / EventResize の引数と Revert()

`EventDrop` と `EventResize` の引数はどちらも `EventChangeEventArgs` です。通知が届いた時点で、カレンダーの中の
イベントはすでに新しい日時に変わっています。

| プロパティ・メソッド | 型 | 内容 |
|---|---|---|
| `Event` | `CalendarEvent` | 変更後のイベント |
| `OldEvent` | `CalendarEvent` | 変更前のイベント |
| `Delta` | `CalendarDuration` | 移動した量（`EventDrop`）。リサイズでは 0 |
| `StartDelta` | `CalendarDuration` | 始まりが動いた量（始まりの側からのリサイズ）。それ以外は 0 |
| `EndDelta` | `CalendarDuration` | 終わりが動いた量（終わりの側からのリサイズ）。それ以外は 0 |
| `OldResource` / `NewResource` | `CalendarResource` | 別のリソースへ移したときの、移動前・移動後のリソース（v1.4 から）。同じリソースの中の移動や、リソースのないビューでは両方 `null` |
| `View` | `CalendarView` | 表示中のビュー |
| `Revert()` | メソッド | 変更を取り消して、イベントを元の日時（とリソース）に戻す |

`Delta`・`StartDelta`・`EndDelta` は、量が秒で `Seconds` に入ります（1 日後へ移すと `Seconds` が 86400 で、`Days` は 0 です）。
前へ動かしたときは負の値です。

```csharp
var engine = calendar.Engine;
engine.EventDrop += (sender, e) =>
{
    var movedBy = TimeSpan.FromSeconds(e.Delta.Seconds);
    Console.WriteLine($"{e.Event.Title}: {e.OldEvent.Start:M/d HH:mm} → {e.Event.Start:M/d HH:mm}（{movedBy.TotalMinutes} 分）");
    if (e.NewResource != null)
    {
        Console.WriteLine($"  {e.OldResource.Title} → {e.NewResource.Title}");
    }
};
engine.EventResize += (sender, e) =>
{
    var startBy = TimeSpan.FromSeconds(e.StartDelta.Seconds);
    var endBy = TimeSpan.FromSeconds(e.EndDelta.Seconds);
    Console.WriteLine($"{e.Event.Title}: 始まり {startBy.TotalMinutes} 分、終わり {endBy.TotalMinutes} 分");
};
```

- `EventDragMinDistance` 以上動かしたあとで元と同じ位置に離した場合も、`EventDrop` は通知されます。動いたかどうかは
  `e.Delta.IsZero`（と `e.NewResource`）で分かります。
- `Revert()` は、通知の処理が終わったあと（たとえば確認のダイアログを閉じたあと）に呼んでもかまいません。

## ドロップを確認して、取り消す

イベントを移動したときに確認のメッセージを出し、「いいえ」なら元に戻す例です。

### Avalonia

Avalonia には標準のメッセージ ボックスがないので、小さなウィンドウを作って尋ねます。`owner` はカレンダーを置いているウィンドウです。

```csharp
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using CalendarUI.Avalonia;

// ...

public static void ConfirmDrop(Window owner, EventCalendar calendar)
{
    calendar.Editable = true;
    calendar.EventDrop += async (sender, e) =>
    {
        var ok = await ConfirmAsync(owner, $"「{e.Event.Title}」を {e.Event.Start:M/d H:mm} に移動しますか?");
        if (!ok) e.Revert();
    };
}

private static Task<bool> ConfirmAsync(Window owner, string message)
{
    var dialog = new Window
    {
        Title = "確認",
        SizeToContent = SizeToContent.WidthAndHeight,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        CanResize = false,
    };
    var yes = new Button { Content = "はい", MinWidth = 80 };
    var no = new Button { Content = "いいえ", MinWidth = 80 };
    yes.Click += (s, a) => dialog.Close(true);
    no.Click += (s, a) => dialog.Close(false);

    var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    buttons.Children.Add(yes);
    buttons.Children.Add(no);
    var panel = new StackPanel { Margin = new Thickness(16), Spacing = 12 };
    panel.Children.Add(new TextBlock { Text = message });
    panel.Children.Add(buttons);
    dialog.Content = panel;

    return dialog.ShowDialog<bool>(owner);   // 「×」で閉じたときは false
}
```

### WinForms

```csharp
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    var answer = MessageBox.Show(
        $"「{e.Event.Title}」を {e.Event.Start:M/d H:mm} に移動しますか?",
        "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    if (answer != DialogResult.Yes) e.Revert();
};
```

### WPF

```csharp
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    var answer = MessageBox.Show(
        $"「{e.Event.Title}」を {e.Event.Start:M/d H:mm} に移動しますか?",
        "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
    if (answer != MessageBoxResult.Yes) e.Revert();
};
```

リサイズも同じ書き方で、`EventResize` の中で `e.Revert()` を呼びます。

## 変更を自分のデータに保存する

カレンダーは、渡された `EventInput` を自分用のイベント（`CalendarEvent`）に作り直して持っています。ドラッグやリサイズで
変わるのはカレンダーの中のイベントだけで、**渡した `EventInput` やデータベースは変わりません**。保存は
`EventDrop` と `EventResize` の中で行います。

```csharp
// save は、自分のデータ ストアへ書き込む処理です（例: UPDATE schedules SET start = …, end = … WHERE id = …）
public static void SaveChanges(CalendarEngine engine, Action<CalendarEvent> save)
{
    void SaveOrRevert(EventChangeEventArgs e)
    {
        try
        {
            save(e.Event);      // e.Event.Id / Start / End / ResourceIds を保存する
        }
        catch (Exception)
        {
            e.Revert();         // 保存できなかったので、カレンダーも元に戻す
        }
    }

    engine.EventDrop += (sender, e) => SaveOrRevert(e);
    engine.EventResize += (sender, e) => SaveOrRevert(e);
}
```

呼び出すときは `SaveChanges(calendar.Engine, ev => ...)` のように、コントロールの `Engine` を渡します。

- 保存する値は `e.Event` の `Id`・`Start`・`End`（と、リソースを使っていれば `ResourceIds`）です。`Id` は `EventInput.Id` を
  文字列にしたものです。あとで見分けられるように、`EventInput.Id` には必ず自分のデータのキーを入れておいてください。
- `End` は「その時刻を含まない」終わりです。終日のイベントでは、最後の日の翌日の 0:00 になります。

### ObservableCollection を渡している場合

`Events`（WinForms は `CalendarEvents`）に `ObservableCollection<EventInput>` を渡している場合、コレクションに追加や削除を
すると、カレンダーはその時点のコレクションの内容でイベントを作り直します。コレクションの中の `EventInput` が古いままだと、
ドラッグで動かしたイベントがそのときに元の位置へ戻ってしまいます。動かしたら、対応する `EventInput` も書き換えておきます。

```csharp
// using System.Collections.ObjectModel; using System.Globalization; using System.Linq; が必要です
public static void KeepCollectionInSync(CalendarEngine engine, ObservableCollection<EventInput> events)
{
    void CopyBack(EventChangeEventArgs e)
    {
        var input = events.FirstOrDefault(x => Convert.ToString(x.Id, CultureInfo.InvariantCulture) == e.Event.Id);
        if (input == null) return;
        input.Start = e.Event.Start;
        input.End = e.Event.End;
        input.ResourceIds = e.Event.ResourceIds;
    }

    engine.EventDrop += (sender, e) => CopyBack(e);
    engine.EventResize += (sender, e) => CopyBack(e);
}
```

`EventInput` のプロパティを書き換えるだけでは表示は変わりません（表示はすでにドラッグで変わっています）。

## Esc で取り消す

ドラッグ・リサイズ・範囲選択の途中で Esc キーを押すと、操作を取り消します。イベントは元の位置のままで、
`EventDrop` / `EventResize` / `Select` は通知されません（`Engine.EventDragStop` / `EventResizeStop` は通知されます）。
ほかのウィンドウに切り替わるなどしてマウスの捕捉が外れたときも、同じように取り消されます。

## ポインターの位置を示す（Pointer）

`Pointer` を `true` にすると、時間枠の上でポインターの位置の時刻（`SnapDuration` の刻み）に、薄い枠が表示されます。
クリックするとどの時刻になるかが分かります。

```csharp
calendar.Pointer = true;
```

## 関連ページ

- [イベント（予定）](events.md): `EventInput` と `CalendarEvent`、追加・更新・削除
- [オプション](options.md): 設定方法と、全オプションの型・既定値
- [リソース](resources.md): リソースの間のドラッグ、`OldResource` / `NewResource`
- [見た目のカスタマイズ](appearance.md): 選択範囲の色、イベントの色
- [UI による違い](ui-differences.md): `Select` と `DatesSelected` など、UI で名前が違うもの
