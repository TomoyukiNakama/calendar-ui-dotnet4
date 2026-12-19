# タイムライン

時刻が左から右へ進み、イベントを横長の帯で表示します。ツールバーのボタンで、日・週・月を切り替えられるようにします。
工程表のように、長い期間の中でイベントがどう続くかを見たいときに使います。
タイムラインのビューは v1.4 から使えます。この例では、リソースなしで使います。

![1 日のタイムライン](/images/ja/timeline.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.TimelineWeek;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "timelineDay,timelineWeek,timelineMonth");
calendar.SlotWidth = 40;                          // 枠 1 つの幅（既定 32）
calendar.SlotMinTime = TimeSpan.FromHours(8);     // 8:00 から
calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 までを表示
calendar.NowIndicator = true;
calendar.Engine.SetOptions(o =>
{
    // 日と週のタイムラインだけ、1 時間刻みにする
    o.Views[BuiltInViews.TimelineDay].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("01:00"));
    o.Views[BuiltInViews.TimelineWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("01:00"));
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "design", Title = "設計", Color = "#6C5CE7",
    Start = today.AddHours(9), End = today.AddHours(15),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "レビュー",               // 「設計」と重なるので、下に積まれる
    Start = today.AddHours(13), End = today.AddHours(17),
});
calendar.AddEvent(new EventInput
{
    Id = "build", Title = "製造", Color = "#00897B", AllDay = true,
    Start = today.AddDays(1), End = today.AddDays(4),
});
```

## しくみ

- [`View`](../options/view-toolbar.md#view): `timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` が、リソースなしの
  タイムラインのビューです。
- [`SlotWidth`](../options/timeline.md#slotwidth): 日・週のタイムラインで、枠 1 つの幅です。入りきらない分は横にスクロールします。
- [`SlotMinTime`](../options/time-grid.md#slotmintime)、[`SlotMaxTime`](../options/time-grid.md#slotmaxtime)、
  [`NowIndicator`](../options/time-grid.md#nowindicator) は、時間グリッドと同じように効きます。現在時刻は縦線になります。
- [`SlotDuration`](../options/time-grid.md#slotduration) は、カレンダー全体ではなく、`Views[名前]` で **2 つのビューだけに**設定しています。
  月・年のタイムラインは枠が 1 日です。カレンダー全体に `SlotDuration` を設定すると、それも置き換わってしまいます。
- 時間が重なるイベントは下に積まれ、行が高くなります。イベントの時刻は、始まりだけが表示されます。

## 注意

- **月と年**: 1 日が 1 列で、コントロールの幅に合わせて広がります（幅が足りないときは横にスクロールします）。年のタイムラインには、
  日の上に月の段が付きます。その文字は [`MonthHeaderFormat`](../options/locale-formats.md#monthheaderformat) に従います。
  この 2 つのビューには、現在時刻の線は表示されません。
- **週番号**: `calendar.WeekNumbers = true;` とすると、見出しに週の段が付きます（表示がちょうど 1 週間のときは付きません。
  [`WeekNumbers`](../options/day-grid.md#weeknumbers)）。
- 日・週のタイムラインは、最初に [`ScrollTime`](../options/time-grid.md#scrolltime)（既定 6:00）の位置まで横にスクロールします。
- **WinForms**: Shift キーを押しながらホイールを回すと、横にスクロールします。

## 関連ページ

- [リソース タイムライン](resource-timeline.md): 同じビューを、リソースごとの行に分ける
- [タイムラインのオプション](../options/timeline.md)
- [オプションの設定方法](../options/index.md): ビュー別のオプション
