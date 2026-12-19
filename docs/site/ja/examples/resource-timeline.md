# リソース タイムライン

v1.4 から使えます。リソースごとに 1 行を取り、時間を左から右へ並べて表示する例です。リソースの数が多いときや、1 日・1 週間・1 か月・1 年の予約を見比べたいときに使います。

![1 週間のリソース タイムライン](/images/ja/resource-timeline-week.png)

## コード

リソースとイベントを用意します。ここは 3 つの UI で同じです（`Dictionary` には `using System.Collections.Generic;` が必要です）。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "会議室 B", EventBackgroundColor = "#00B894" },
    new ResourceInput
    {
        Id = "c", Title = "会議室 C",
        ExtendedProps = new Dictionary<string, object> { ["capacity"] = 12 },
    },
};

var events = new[]
{
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 15, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    new EventInput
    {
        Id = "training", Title = "研修",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 12, 0, 0),
        ResourceIds = new object[] { "c" },
    },
};

calendar.View = BuiltInViews.ResourceTimelineWeek;
calendar.SlotDuration = TimeSpan.FromHours(1);    // 1 時間で 1 列
calendar.SlotWidth = 40;                          // 1 列の幅（既定 32）
calendar.SlotMinTime = TimeSpan.FromHours(8);     // 各日の 8:00 から 20:00 までを表示
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.GotoDate(new DateTime(2026, 12, 10));

// 会議室の名前に定員を付ける
calendar.Engine.SetOptions(o => o.ResourceLabelContent = info =>
    info.Resource.ExtendedProps.ContainsKey("capacity")
        ? $"{info.Resource.Title}（{info.Resource.ExtendedProps["capacity"]} 名）"
        : null);   // null: Title がそのまま表示される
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

## しくみ

- リソース タイムラインのビュー（[`View`](../options/view-toolbar.md#view)）は、次の 4 つです。

  | ビュー | `BuiltInViews` の定数 | 表示 |
  |---|---|---|
  | `resourceTimelineDay` | `ResourceTimelineDay` | 1 日。時間の枠が列になる |
  | `resourceTimelineWeek` | `ResourceTimelineWeek` | 1 週間。時間の枠が列になる |
  | `resourceTimelineMonth` | `ResourceTimelineMonth` | 1 か月。1 日が 1 列 |
  | `resourceTimelineYear` | `ResourceTimelineYear` | 1 年。1 日が 1 列 |

- [`SlotWidth`](../options/timeline.md#slotwidth) は、日・週表示での時間の枠 1 つの幅です。入りきらない分は横にスクロールします。月・年表示では 1 日が 1 列で、コントロールの幅に合わせて広がります。
- [`SlotDuration`](../options/time-grid.md#slotduration)、[`SlotMinTime`](../options/time-grid.md#slotmintime)、[`SlotMaxTime`](../options/time-grid.md#slotmaxtime) は、時間グリッドと同じ働きです。枠 1 つの長さと、1 日のうち表示する時間帯を決めます。
- [`ResourceLabelContent`](../options/resources.md#resourcelabelcontent) は、左の欄に出すリソースの文字を作る関数です。引数（`ResourceLabelInfo`）には、`Resource`、`View`、`Date`（日付の下にリソースを並べた時間グリッドの週ビューでだけ値が入ります）があります。
- 時間が重なるイベントは下に積まれ、行が高くなります。

## 補足

- タイムラインでは、イベントの時刻は既定で始まりだけが表示されます（[`DisplayEventEnd`](../options/events.md#displayeventend) の既定値が `false` です）。
- 最初は、[`ScrollTime`](../options/time-grid.md#scrolltime)（既定 6:00）の位置まで横にスクロールします。WinForms では、Shift キーを押しながらホイールを回すと横にスクロールします。
- [`NowIndicator`](../options/time-grid.md#nowindicator) は、日・週表示に現在時刻の線を表示します。月・年表示には線はありません。
- `Children` を持つリソースは、開閉できる木の形で表示されます（[入れ子のリソース](./nested-resources.md)）。
- リソースのない同じ形のビューは、`timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` です（[タイムライン](./timeline.md)）。

## 関連ページ

- [リソースの列](./resource-columns.md)
- [入れ子のリソース](./nested-resources.md)
- [リソースの絞り込み](./filter-resources.md)
- [タイムラインのオプション](../options/timeline.md)
