# ドラッグとリサイズ

イベントをドラッグして移動し、端をドラッグして長さを変えられるようにする例です。どちらか一方だけを許可する方法と、イベントごとに決める方法も示します。

## コード

イベントを用意します。ここは 3 つの UI で同じです。

```csharp
var events = new[]
{
    // オプションに従う: 移動もリサイズもできる
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
    // 移動もリサイズもできない
    new EventInput
    {
        Id = "fixed", Title = "定例会議", Editable = false,
        Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
    },
    // 移動はできるが、長さは変えられない
    new EventInput
    {
        Id = "lunch", Title = "昼休み", DurationEditable = false,
        Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

::: code-group

```csharp [Avalonia]
calendar.Events = events;
```

```csharp [WinForms]
calendar.CalendarEvents = events;
```

```csharp [WPF]
calendar.Events = events;
```

:::

編集を有効にして、結果を受け取ります。ここも 3 つの UI で同じです（`Debug` には `using System.Diagnostics;` が必要です）。

```csharp
calendar.Editable = true;                  // ドラッグで移動、終わりの端をドラッグしてリサイズ
calendar.EventResizableFromStart = true;   // 始まりの端もドラッグできる
calendar.Engine.SetOptions(o => o.SnapDuration = TimeSpan.FromMinutes(15));   // 15 分刻みで動かす

calendar.EventDrop += (sender, e) =>
    Debug.WriteLine("移動: " + e.Event.Title + " " + e.OldEvent.Start + " -> " + e.Event.Start);
calendar.EventResize += (sender, e) =>
    Debug.WriteLine("長さ変更: " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
```

## しくみ

- [`Editable`](../options/interaction.md#editable) で、移動とリサイズの両方ができるようになります。ドラッグ中は、元のイベントが薄くなり、移動先にプレビューが表示されます。
- [`EventResizableFromStart`](../options/interaction.md#eventresizablefromstart) で、イベントの始まりの側もつまめるようになります。時間枠では上端、日のマス・終日の段・タイムラインでは左端です。設定しなければ、終わりの側だけをドラッグできます。
- [`SnapDuration`](../options/interaction.md#snapduration) は、時間枠での移動・リサイズ・選択の刻みです。設定しなければ、スロットの長さ（[`SlotDuration`](../options/time-grid.md#slotduration)、既定 30 分）と同じになります。日のマスでは常に 1 日単位です。
- [`EventInput`](../reference/event-object.md) の `Editable`・`StartEditable`・`DurationEditable` で、イベントごとに決められます。
- [`EventDrop` と `EventResize`](../reference/notifications.md) は、イベントが変わったあとに通知されます。`e.Event` が変更後のイベント、`e.OldEvent` が変更前のイベントです。

### 移動だけ・リサイズだけを許可する

[`EventStartEditable`](../options/interaction.md#eventstarteditable) は移動、[`EventDurationEditable`](../options/interaction.md#eventdurationeditable) はリサイズの可否を、`Editable` とは別に決めます。どちらもコントロールのプロパティにはありません。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Editable = true;
    o.EventDurationEditable = false;   // 移動はできるが、リサイズはできない
});
```

移動できるかどうかは、次のうち最初に値が設定されているもので決まります（リサイズは `Start` を `Duration` に読み替えます）。

1. イベントの `StartEditable`
2. オプション `EventStartEditable`
3. イベントの `Editable`
4. オプション `Editable`

## 補足

- オプション `EventStartEditable` は、イベントの `Editable` より優先されます。イベントごとに決めるときは、オプションは `Editable` だけを使うか、イベントの `StartEditable` / `DurationEditable` で指定してください。
- 終日の段と時間枠の間では、イベントを移せません。リスト ビューと「+N more」のポップアップの中のイベント、背景イベントはドラッグできません。
- ドラッグの途中で Esc キーを押すと、操作を取り消します。`EventDrop` / `EventResize` は通知されません。
- ドラッグは、ポインターを [`EventDragMinDistance`](../options/interaction.md#eventdragmindistance)（既定 5）以上動かすと始まります。それより小さい動きはクリックです。ビューの端に近づくと、カレンダーが自動でスクロールします（[`DragScroll`](../options/interaction.md#dragscroll)）。
- ドラッグで変わるのは、カレンダーの中のイベントです。渡した `EventInput` は変わりません。変更の保存は [確認して取り消す](./confirm-and-revert.md) を見てください。

## 関連ページ

- [チュートリアル 4: ドラッグ・リサイズ・選択](../tutorial/04-editing.md)
- [ドラッグの制約](./drag-constraints.md)
- [確認して取り消す](./confirm-and-revert.md)
- [リソース間のドラッグ](./drag-between-resources.md)
