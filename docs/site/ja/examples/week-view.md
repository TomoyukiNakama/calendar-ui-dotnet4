# 週ビュー

1 週間を時間グリッドで表示します。1 日が 1 列で、時刻が上から下へ進みます。この例では、表示する時間帯を仕事の時間に絞り、
現在時刻に線を引きます。時間割のように、時刻が大事な画面に使います。

![週ビュー](/images/ja/week-view.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(7);    // 7:00 から
calendar.SlotMaxTime = TimeSpan.FromHours(21);   // 21:00 までを表示
calendar.NowIndicator = true;                    // 現在時刻の線

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "conference", Title = "カンファレンス", AllDay = true,
    Start = today, End = today.AddDays(2),
});
calendar.AddEvent(new EventInput
{
    Id = "standup", Title = "朝会",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "設計レビュー", Color = "#6C5CE7",
    Start = today.AddHours(13), End = today.AddHours(14).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "pairing", Title = "ペア作業",               // 設計レビューと時間が重なる
    Start = today.AddHours(14), End = today.AddHours(15),
});
```

## しくみ

- [`View`](../options/view-toolbar.md#view): `timeGridWeek` は、カレンダーの基準の日付（最初は今日）を含む週を表示します。
- [`SlotMinTime`](../options/time-grid.md#slotmintime) と [`SlotMaxTime`](../options/time-grid.md#slotmaxtime): 1 日のうち、表示する最初と
  最後の時刻です（既定は 0:00〜24:00）。コントロールのプロパティの型は `TimeSpan` です。
- [`NowIndicator`](../options/time-grid.md#nowindicator): 今日の列の、現在時刻の位置に線を引きます。線は時間の経過に合わせて動きます。
- 時刻のあるイベントは、その時刻の位置に置かれます。終日イベントは、グリッドの上の「終日」の段に表示されます。
- 時間が重なるイベントは、少し重ねて表示されます（[`SlotEventOverlap`](../options/time-grid.md#sloteventoverlap)）。

## バリエーション

- **枠を細かくする**: `calendar.SlotDuration = TimeSpan.FromMinutes(15);`（既定は 30 分）。枠を高くするには
  `calendar.SlotHeight = 32;` です（[`SlotDuration`](../options/time-grid.md#slotduration)、
  [`SlotHeight`](../options/time-grid.md#slotheight)）。
- **平日だけ**: `calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });`
  で土日の列がなくなります（[`HiddenDays`](../options/date-navigation.md#hiddendays)）。
- **時間帯の外のイベント**: 上の設定では、22:00 のイベントは見えません。
  [`FlexibleSlotTimeLimits`](../options/time-grid.md#flexibleslottimelimits) を `true` にすると、そのようなイベントがあるときにグリッドが広がります。
- **終日の段を出さない**: `calendar.AllDaySlot = false;`（[`AllDaySlot`](../options/time-grid.md#alldayslot)）。
- `dayGridWeek` は 1 週間を日のセル 1 行で、`listWeek` はリストで、`timelineWeek` はタイムラインで表示します。

## 関連ページ

- [日ビュー](day-view.md)、[リスト ビュー](list-view.md)、[タイムライン](timeline.md)
- [時間グリッドのオプション](../options/time-grid.md)
- [リソースの列](resource-columns.md): 同じグリッドを、リソースごとの列に分ける
