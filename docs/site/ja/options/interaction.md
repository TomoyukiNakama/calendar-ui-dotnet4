# 操作

マウスでのドラッグ、リサイズ、範囲選択を有効にし、その動きを調整するオプションです。時間の刻み、ドラッグが始まるまでの距離、自動スクロール、位置を断る関数を設定します。

クリックにはオプションは要りません。操作の結果はすべて、通知（コントロールの .NET のイベント。`EventClick`、`EventDrop`、`EventResize`、`Select`（WinForms は `DatesSelected`）など）で届きます。通知は [通知](../reference/notifications.md) で説明しています。チュートリアルの [ドラッグ・リサイズ・選択](../tutorial/04-editing.md) では、これらのオプションを 1 つずつ使っていきます。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`Editable`](#editable) | `false` | イベントをドラッグ・リサイズできる |
| [`EventStartEditable`](#eventstarteditable) | `null`（`Editable` に従う） | イベントをドラッグで動かせる |
| [`EventDurationEditable`](#eventdurationeditable) | `null`（`Editable` に従う） | イベントをリサイズできる |
| [`EventResizableFromStart`](#eventresizablefromstart) | `false` | 始まりの側からもリサイズできる |
| [`EventDragMinDistance`](#eventdragmindistance) | `5` | ドラッグが始まるまでに動かす距離 |
| [`Selectable`](#selectable) | `false` | 日や時間をドラッグで選択できる |
| [`SelectMinDistance`](#selectmindistance) | `5` | 範囲選択が始まるまでに動かす距離 |
| [`SelectBackgroundColor`](#selectbackgroundcolor) | `null`（テーマの色） | 選択範囲の色 |
| [`SnapDuration`](#snapduration) | `null`（`SlotDuration` と同じ） | ドラッグ・リサイズ・選択が動く時間の刻み |
| [`DragConstraint`](#dragconstraint) | `null` | ドラッグ中の位置を断る関数 |
| [`ResizeConstraint`](#resizeconstraint) | `null` | リサイズ中の長さを断る関数 |
| [`SelectConstraint`](#selectconstraint) | `null` | 選択中の範囲を断る関数 |
| [`UnselectAuto`](#unselectauto) | `true` | ほかの場所のクリックで選択を解除する |
| [`DragScroll`](#dragscroll) | `true` | ドラッグ中、端の近くで自動スクロールする |
| [`Pointer`](#pointer) | `false` | ポインターの下の時刻を示す目印 |

## Editable

利用者が、イベントをドラッグして別の日や時刻へ移したり、端をドラッグして長さを変えたり（リサイズ）できるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `Editable`、WinForms `Editable`、WPF `Editable`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `editable`

- 時間グリッドでは、イベントは [`SnapDuration`](#snapduration) の刻みで動き、別の日へも移せます。日グリッドと終日の段では日単位で動き、時刻はそのままです。タイムラインでは横方向に動きます。リソースのビューでは、別のリソースへも移せます。
- 終日の段と時間の枠の間は、ドラッグで移せません。
- リストと「+N more」のポップアップの中のイベントは、ドラッグできません。背景イベントも動かせません。
- イベントを離すと、カレンダーの中のイベントが変わり、`EventDrop` が通知されます。リサイズの後は `EventResize` です。どちらも `Revert()` で取り消せます。渡した `EventInput` は変わりません。
- ドラッグの途中で Esc キーを押すと、取り消されます。

移動とリサイズは、[`EventStartEditable`](#eventstarteditable) と [`EventDurationEditable`](#eventdurationeditable) で別々に許可できます。イベントごとに決めるには、`EventInput` の `Editable`、`StartEditable`、`DurationEditable` を使います（[イベント](../reference/event-object.md)）。

```csharp
calendar.Editable = true;
```

```csharp
engine.SetOptions(o =>
{
    o.Editable = true;
    o.EventDurationEditable = false;   // 移動はできるが、リサイズはできない
});
```

例の [ドラッグとリサイズ](../examples/drag-and-resize.md) も見てください。

## EventStartEditable

イベントをドラッグで動かせるかどうかを、リサイズとは別に決めます。

- **型**: `bool?`
- **既定値**: `null`（[`Editable`](#editable) に従う）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventStartEditable`

あるイベントを動かせるかどうかは、次のうち最初に値があるもので決まります。

1. イベントの `StartEditable`
2. このオプション
3. イベントの `Editable`
4. オプション [`Editable`](#editable)

::: warning
このオプションに値を設定すると、個々のイベントの `Editable` よりも優先されます。イベントごとに決めたいときは、このオプションを `null` のままにしてオプション `Editable` を使うか、イベントの `StartEditable` を設定してください。
:::

## EventDurationEditable

イベントをリサイズできるかどうかを、移動とは別に決めます。

- **型**: `bool?`
- **既定値**: `null`（[`Editable`](#editable) に従う）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventDurationEditable`

決まる順序は [`EventStartEditable`](#eventstarteditable) と同じで、`StartEditable` を `DurationEditable` に読み替えます。イベントの `DurationEditable`、このオプション、イベントの `Editable`、オプション `Editable` の順です。

[`Editable`](#editable) の例で、このオプションを使って「移動はできるがリサイズはできない」ようにしています。

## EventResizableFromStart

イベントの始まりの側をドラッグしても、リサイズできるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `EventResizableFromStart`、WinForms `EventResizableFromStart`、WPF `EventResizableFromStart`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `eventResizableFromStart`

| 場所 | リサイズできる端 | このオプションで加わる端 |
|---|---|---|
| 時間グリッドの時間の枠 | 下端 | 上端 |
| 日グリッド、終日の段、タイムライン | 右端 | 左端 |

このオプションは、リサイズできるイベント（[`Editable`](#editable)）にだけ意味があります。

```csharp
calendar.EventResizableFromStart = true;
```

## EventDragMinDistance

イベントの上でボタンを押してから、ドラッグやリサイズが始まるまでに、ポインターを動かす距離です。

- **型**: `double`
- **既定値**: `5`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventDragMinDistance`

この距離を動かす前にボタンを離すと、クリックになり、`EventClick` が通知されます。

単位は、Avalonia と WPF ではデバイス非依存のピクセル（1/96 インチ）、WinForms では実際のピクセルです。

```csharp
engine.SetOptions(o =>
{
    o.SnapDuration = TimeSpan.FromMinutes(15);   // 15 分刻みで動かす
    o.EventDragMinDistance = 10;                 // 10 ピクセル動かすとドラッグになる
    o.SelectMinDistance = 10;                    // 範囲選択も同じ
});
```

## Selectable

利用者が、空いている場所をドラッグして、日や時間帯を選択できるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `Selectable`、WinForms `Selectable`、WPF `Selectable`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `selectable`

- ボタンを離すと、コントロールは `Select`（Avalonia・WPF）または `DatesSelected`（WinForms）を通知します。名前が違うのは、WinForms のコントロールに `Select()` メソッドが元からあるためです。
- 日のセルと終日の段では日単位、時間の枠では [`SnapDuration`](#snapduration) の刻みで選択されます。
- リストでは選択できません。リソースのビューでは、選択は始めたリソースの中だけで広がります。
- 動かさずに押して離せば、クリック（`DateClick`）のままです（[`SelectMinDistance`](#selectmindistance)）。
- 選択範囲は、選択した後も色が付いたまま残ります。解除されるときは [`UnselectAuto`](#unselectauto) に書いてあります。

```csharp
calendar.Selectable = true;
```

例の [選択して予定を作る](../examples/select-to-create.md) も見てください。

## SelectMinDistance

ボタンを押してから、範囲選択が始まるまでに、ポインターを動かす距離です。

- **型**: `double`
- **既定値**: `5`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `selectMinDistance`

この距離を動かす前にボタンを離すと、クリックになり、`DateClick` が通知されます。

単位は [`EventDragMinDistance`](#eventdragmindistance) と同じです。そちらの例で、このオプションも設定しています。

## SelectBackgroundColor

選択した範囲の色です。

- **型**: `string`（色の文字列。`"#RRGGBB"` か、`"red"` のような名前）
- **既定値**: `null`（テーマの `EventBackground`）
- **コントロールのプロパティ**: Avalonia `SelectBackgroundColor`（`string`）、WinForms `SelectBackgroundColor`（`System.Drawing.Color`）、WPF `SelectBackgroundColor`（`string`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `selectBackgroundColor`

選択範囲は、この色を薄くした色で塗られます。

::: code-group

```csharp [Avalonia]
calendar.SelectBackgroundColor = "#FFB300";
```

```csharp [WinForms]
calendar.SelectBackgroundColor = Color.Orange;
```

```csharp [WPF]
calendar.SelectBackgroundColor = "#FFB300";
```

:::

```csharp
engine.SetOption(CalendarOptionKeys.SelectBackgroundColor, "#FFB300");
```

Avalonia と WPF では `null` か空文字、WinForms では `Color.Empty` で、テーマの色に戻ります。

## SnapDuration

時間の枠のあるビュー（時間グリッドと、タイムラインの日・週表示）で、ドラッグ・リサイズ・選択が動く時間の刻みです。

- **型**: `CalendarDuration?`
- **既定値**: `null`（[`SlotDuration`](time-grid.md#slotduration) と同じ。既定では 30 分）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `snapDuration`

- 時間の枠での `DateClick` の時刻と、[`Pointer`](#pointer) の目印も、この刻みに合わせられます。
- イベントは、1 刻みより短くはリサイズできません。
- 日のセルでは、常に 1 日単位です。

```csharp
engine.SetOption(CalendarOptionKeys.SnapDuration, CalendarDuration.Parse("00:15"));
```

## DragConstraint

イベントをドラッグしている間、位置ごとに呼ばれる関数です。`false` を返すと、その位置を断ります。

- **型**: `Func<EventChangeEventArgs, bool>`
- **既定値**: `null`（どの位置も許可）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `dragConstraint`

引数の `Event` は移動先に置いた場合のイベント、`OldEvent` はドラッグ前のイベントです。リソースのビューでは、`Event.ResourceIds` もポインターの下のリソースのものになっています。

- 断られた位置では、プレビューは最後に許可された位置に留まり、カーソルが禁止のマークになります。そこでボタンを離すと、ドラッグは取り消されます。
- 関数は、ポインターが動くたびに呼ばれます。データベースへの問い合わせのような重い処理は入れないでください。
- ここでは、引数の `Revert()` は何もしません。離した後に利用者に確認して取り消したいときは、`EventDrop` を受け取って、その `Revert()` を呼びます。

```csharp
engine.SetOptions(o =>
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

例の [ドラッグの制約](../examples/drag-constraints.md) と [確認して取り消す](../examples/confirm-and-revert.md) も見てください。

## ResizeConstraint

イベントをリサイズしている間、長さごとに呼ばれる関数です。`false` を返すと、その長さを断ります。

- **型**: `Func<EventChangeEventArgs, bool>`
- **既定値**: `null`（どの長さも許可）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `resizeConstraint`

引数の `Event` は始まりか終わりを変えた後のイベント、`OldEvent` はリサイズ前のイベントです。そのほかは [`DragConstraint`](#dragconstraint) と同じで、プレビューは最後に許可された長さに留まり、断られた長さで離すとリサイズは取り消されます。`DragConstraint` の例で、このオプションも設定しています。

## SelectConstraint

利用者が範囲を選択している間、範囲ごとに呼ばれる関数です。`false` を返すと、その範囲を断ります。

- **型**: `Func<SelectEventArgs, bool>`
- **既定値**: `null`（どの範囲も許可）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `selectConstraint`

引数の `Start` と `End` は選択しようとしている範囲（`End` は含みません）、`Resource` は選択を始めたリソース（リソースのビューの場合）です。断られた範囲でボタンを離すと、選択は破棄されます。[`DragConstraint`](#dragconstraint) の例で、このオプションも設定しています。

## UnselectAuto

カレンダーのほかの場所をクリックしたときに、選択を解除するかどうかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: Avalonia `UnselectAuto`、WinForms `UnselectAuto`、WPF `UnselectAuto`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `unselectAuto`

`false` にすると、クリックでは解除されなくなります。その場合も、新しいドラッグ・リサイズ・範囲選択を始めたときと、コードから `engine.Unselect()` を呼んだときには解除されます。選択が解除されるたびに、`Engine.Unselected` が通知されます。

```csharp
calendar.UnselectAuto = false;
```

## DragScroll

ドラッグ・リサイズ・範囲選択の途中で、ポインターがビューの端に近づいたときに、自動でスクロールするかどうかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: Avalonia `DragScroll`、WinForms `DragScroll`、WPF `DragScroll`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `dragScroll`

ポインターが端に近いほど、速くスクロールします。タイムラインでは、縦横の両方に動きます。

```csharp
calendar.DragScroll = false;
```

## Pointer

時間グリッドで、ポインターの下の時刻に目印を表示するかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `Pointer`、WinForms `Pointer`、WPF `Pointer`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `pointer`

目印は、ポインターの下の時間の枠（[`SnapDuration`](#snapduration) の刻みに合わせた時刻）に表示される薄い枠です。クリックするとどの時刻になるかが、利用者に分かります。

```csharp
calendar.Pointer = true;
```
