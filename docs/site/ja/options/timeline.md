# タイムライン

タイムラインのビュー（`timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` と `resourceTimeline...`。v1.4 から）のオプションです。タイムラインでは時間が左から右へ進み、イベントは横長の帯で表示されます。

タイムラインだけのオプションは 1 つです。タイムラインの表示を決めるものの多くは、ほかのビューと共通のオプションです。

| 決めるもの | オプション |
|---|---|
| 枠の長さ、表示する時間帯、最初のスクロール位置、現在時刻の線（日・週表示） | [`SlotDuration`](time-grid.md#slotduration)、[`SlotLabelInterval`](time-grid.md#slotlabelinterval)、[`SlotMinTime`](time-grid.md#slotmintime)、[`SlotMaxTime`](time-grid.md#slotmaxtime)、[`FlexibleSlotTimeLimits`](time-grid.md#flexibleslottimelimits)、[`ScrollTime`](time-grid.md#scrolltime)、[`NowIndicator`](time-grid.md#nowindicator) |
| 見出しの週の段 | [`WeekNumbers`](day-grid.md#weeknumbers)、[`WeekNumberContent`](day-grid.md#weeknumbercontent) |
| 積んだイベントの間隔 | [`EventGap`](day-grid.md#eventgap) |
| 見出しの文字 | [`DayHeaderFormat`](locale-formats.md#dayheaderformat)、[`SlotLabelFormat`](locale-formats.md#slotlabelformat)、[`MonthHeaderFormat`](locale-formats.md#monthheaderformat) |
| リソース タイムラインの行 | [リソース](resources.md) |

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`SlotWidth`](#slotwidth) | `32` | タイムラインの時間の枠 1 つの幅 |

例の [タイムライン](../examples/timeline.md) も見てください。

## SlotWidth

タイムラインの日・週表示で、時間の枠 1 つの幅です。

- **型**: `double`
- **既定値**: `32`
- **コントロールのプロパティ**: Avalonia `SlotWidth`、WinForms `SlotWidth`、WPF `SlotWidth`
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `slotWidth`

0 以下の値は、32 に置き換えられます。

- `timelineDay`、`timelineWeek` と、そのリソース版では、枠（[`SlotDuration`](time-grid.md#slotduration)、既定 30 分）がこの幅で並びます。入りきらない分は、横にスクロールして見ます。WinForms では、Shift キーを押しながらホイールを回します。
- タイムラインの月・年表示では、1 日が 1 列で、列はコントロールの幅に合わせて広がります（幅が足りないときは横にスクロールします）。

単位は、96 DPI でのピクセルです。Avalonia と WPF では、画面の拡大率に合わせて枠も大きくなります。WinForms では実際のピクセル数として使われ、拡大されません。高 DPI の画面では `calendar.DeviceDpi / 96.0` を掛けた値を設定してください。

```csharp
calendar.SlotWidth = 48;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotWidth, 48.0);
```
