# 時間グリッド

時間グリッドのビュー（`timeGridWeek`、`timeGridDay`、`resourceTimeGridWeek`、`resourceTimeGridDay`）のオプションです。時間グリッドでは 1 日が 1 列で、時刻が縦に進みます。時間の枠の長さと高さ、表示する時間帯、最初のスクロール位置、現在時刻の線、終日の段を設定します。

`SlotDuration`、`SlotLabelInterval`、`SlotMinTime`、`SlotMaxTime`、`FlexibleSlotTimeLimits`、`ScrollTime`、`NowIndicator` は、時間が左から右へ進むタイムラインの日・週表示（`timelineDay`、`timelineWeek`、`resourceTimelineDay`、`resourceTimelineWeek`。v1.4 から）にも使われます。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`SlotDuration`](#slotduration) | 30 分 | 時間の枠 1 つの長さ |
| [`SlotHeight`](#slotheight) | `24` | 時間の枠 1 つの高さ |
| [`SlotLabelInterval`](#slotlabelinterval) | `null`（自動） | 時刻のラベルを出す間隔 |
| [`SlotMinTime`](#slotmintime) | `00:00:00` | 1 日のうち表示する最初の時刻 |
| [`SlotMaxTime`](#slotmaxtime) | `24:00:00` | 1 日のうち表示する最後の時刻 |
| [`FlexibleSlotTimeLimits`](#flexibleslottimelimits) | `false` | 表示する時間帯を、イベントに合わせて広げる |
| [`ScrollTime`](#scrolltime) | `06:00:00` | 最初にスクロールしておく時刻 |
| [`NowIndicator`](#nowindicator) | `false` | 現在時刻の線 |
| [`AllDaySlot`](#alldayslot) | `true` | 終日の段を表示するかどうか |
| [`AllDayContent`](#alldaycontent) | `null`（内蔵の文言） | 終日の段の見出しの文字 |
| [`SlotEventOverlap`](#sloteventoverlap) | `true` | 時間が重なるイベントを重ねて表示する |

勤務時間帯だけを表示する、よくある設定の例です。コントロールのプロパティで書いたものと、`SetOptions` で書いたもの（プロパティのないオプションも設定できます）を示します。

```csharp
calendar.SlotDuration = TimeSpan.FromMinutes(15);
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.ScrollTime = TimeSpan.FromHours(9);
calendar.NowIndicator = true;
calendar.AllDaySlot = false;
```

```csharp
engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);        // 15 分刻み
    o.SlotLabelInterval = TimeSpan.FromHours(1);      // 時刻のラベルは 1 時間ごと
    o.SlotMinTime = TimeSpan.FromHours(8);            // 8:00 から
    o.SlotMaxTime = TimeSpan.FromHours(20);           // 20:00 まで
    o.ScrollTime = TimeSpan.FromHours(9);             // 最初は 9:00 の位置までスクロール
    o.NowIndicator = true;                            // 現在時刻の線
    o.AllDaySlot = false;                             // 終日の段を出さない
});
```

時刻のラベルの書式は [`SlotLabelFormat`](locale-formats.md#slotlabelformat)、日付の見出しの書式は [`DayHeaderFormat`](locale-formats.md#dayheaderformat) で決まります。例の [週ビュー](../examples/week-view.md) と [日ビュー](../examples/day-view.md) も見てください。

## SlotDuration

時間の枠 1 つの長さです。グリッドの線と線の間隔に当たります。

- **型**: `CalendarDuration`
- **既定値**: 30 分。`timelineMonth`、`timelineYear`、`resourceTimelineMonth`、`resourceTimelineYear` では 1 日
- **コントロールのプロパティ**: Avalonia `SlotDuration`、WinForms `SlotDuration`、WPF `SlotDuration`（`TimeSpan`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `slotDuration`

- 0 以下の値は、30 分に置き換えられます。
- 時間グリッドでは、時・分・秒の部分だけが使われます。日単位の長さにすると、タイムラインの枠が 1 日幅になります（タイムラインの月・年表示はこのしくみです）。その場合、時間グリッドは 30 分になります。
- 全体に設定すると、タイムラインの月・年表示の既定値（1 日）も置き換わります。それらのビューを使うときは、`SlotDuration` をビュー別に設定してください（[オプションの設定方法](index.md)）。
- [`SnapDuration`](interaction.md#snapduration) を設定していなければ、枠の長さがドラッグ・リサイズ・選択の刻みにもなります。

```csharp
calendar.SlotDuration = TimeSpan.FromMinutes(15);
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotDuration, TimeSpan.FromMinutes(15));
```

## SlotHeight

時間グリッドの、時間の枠 1 つの高さです。

- **型**: `double`
- **既定値**: `24`
- **コントロールのプロパティ**: Avalonia `SlotHeight`、WinForms `SlotHeight`、WPF `SlotHeight`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `slotHeight`

0 以下の値は、24 に置き換えられます。

単位は、96 DPI でのピクセルです。Avalonia と WPF では、フレームワークのデバイス非依存の単位なので、画面の拡大率に合わせて枠も大きくなります。WinForms では実際のピクセル数として使われ、拡大されません。高 DPI の画面では `calendar.DeviceDpi / 96.0` を掛けた値を設定してください。

タイムラインの枠の幅は [`SlotWidth`](timeline.md#slotwidth) です。

```csharp
calendar.SlotHeight = 32;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotHeight, 32.0);
```

## SlotLabelInterval

枠の横に時刻のラベルを出す間隔です。

- **型**: `CalendarDuration?`
- **既定値**: `null`（自動）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `slotLabelInterval`

`null` のときは、枠が 1 時間より短ければ 2 枠ごと（既定の 30 分の枠なら 1 時間ごと）、そうでなければ枠ごとにラベルが出ます。

値は枠の数に直され、端数は切り上げられます。30 分の枠で 45 分を指定すると、2 枠ごとにラベルが出ます。

```csharp
engine.SetOption(CalendarOptionKeys.SlotLabelInterval, CalendarDuration.Parse("01:00"));
```

## SlotMinTime

1 日のうち、表示する最初の時刻です。

- **型**: `CalendarDuration`（0 時からの時間で表した時刻）
- **既定値**: `00:00:00`
- **コントロールのプロパティ**: Avalonia `SlotMinTime`、WinForms `SlotMinTime`、WPF `SlotMinTime`（`TimeSpan`。XAML では `"08:00:00"`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `slotMinTime`

この時刻より前のイベント（またはイベントのその部分）は、[`FlexibleSlotTimeLimits`](#flexibleslottimelimits) を使わないかぎり見えません。

```csharp
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.SlotMaxTime, TimeSpan.FromHours(20));
```

## SlotMaxTime

1 日のうち、表示する最後の時刻です。グリッドはこの時刻で終わります。

- **型**: `CalendarDuration`（0 時からの時間で表した時刻）
- **既定値**: `24:00:00`
- **コントロールのプロパティ**: Avalonia `SlotMaxTime`、WinForms `SlotMaxTime`、WPF `SlotMaxTime`（`TimeSpan`。XAML では `"20:00:00"`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `slotMaxTime`

24 時間を超える値も指定できます。その場合、1 日の列が翌朝まで続きます。26 時間なら、それぞれの列が翌日の 2:00 まで続きます。深夜まで営業する店舗などに向いています。

```csharp
calendar.SlotMaxTime = TimeSpan.FromHours(26);
```

```csharp
// 翌日の 2:00 までを同じ列に表示する
engine.SetOption(CalendarOptionKeys.SlotMaxTime, CalendarDuration.Parse("26:00"));
```

XAML では、26 時間の `TimeSpan` は `"1.02:00:00"` と書きます。

## FlexibleSlotTimeLimits

表示している期間の時刻のあるイベントがすべて見えるように、表示する時間帯を自動で広げるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `flexibleSlotTimeLimits`

`true` にすると、[`SlotMinTime`](#slotmintime) と [`SlotMaxTime`](#slotmaxtime) は「少なくとも表示する時間帯」になります。表示している期間に、その外にかかる時刻のあるイベントがあると、そのイベントが入るように、グリッドの始まりが早く、または終わりが遅くなります。広がるのは、1 日の 24 時間の範囲内です。

```csharp
engine.SetOption(CalendarOptionKeys.FlexibleSlotTimeLimits, true);
```

## ScrollTime

ビューを開いたときに、最初にスクロールしておく時刻です。

- **型**: `CalendarDuration`（0 時からの時間で表した時刻）
- **既定値**: `06:00:00`
- **コントロールのプロパティ**: Avalonia `ScrollTime`、WinForms `ScrollTime`、WPF `ScrollTime`（`TimeSpan`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `scrollTime`

スクロール位置は、ビューを切り替えたとき、表示する期間が変わったとき、`ScrollTime` そのものを設定したときに適用されます。

時間グリッドはこの時刻まで縦に、タイムラインの日・週表示は横にスクロールします。

```csharp
calendar.ScrollTime = TimeSpan.FromHours(9);
```

```csharp
engine.SetOption(CalendarOptionKeys.ScrollTime, TimeSpan.FromHours(9));
```

## NowIndicator

現在時刻の位置に線を表示するかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `NowIndicator`、WinForms `NowIndicator`、WPF `NowIndicator`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `nowIndicator`

- 時間グリッドでは、今日の列に横線が引かれます。
- タイムラインの日・週表示では、縦線が引かれます。
- 日グリッド、リスト、タイムラインの月・年表示には、線はありません。
- 線は、時間の経過に合わせて自動で動きます。時刻は PC のローカル時刻です。
- 線の色は、テーマの `NowIndicator` です（[テーマと見た目](../more/theming.md)）。

```csharp
calendar.NowIndicator = true;
```

## AllDaySlot

時間グリッドで、時間の枠の上に終日の段を表示するかどうかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: Avalonia `AllDaySlot`、WinForms `AllDaySlot`、WPF `AllDaySlot`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `allDaySlot`

終日の段は、時間グリッドで終日イベントを表示する場所です。中のイベントの数に合わせて高くなります。`false` にすると、段は表示されません。

```csharp
calendar.AllDaySlot = false;
```

## AllDayContent

終日の段の見出しの文字です。

- **型**: `string`
- **既定値**: `null`（内蔵の文言。「All-day」、[`Culture`](locale-formats.md#culture) の言語が日本語なら「終日」）
- **コントロールのプロパティ**: Avalonia `AllDayContent`、WinForms `AllDayContent`、WPF `AllDayContent`（空文字は内蔵の文言）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `allDayContent`

```csharp
calendar.AllDayContent = "一日中";
```

```csharp
engine.SetOption(CalendarOptionKeys.AllDayContent, "一日中");
```

## SlotEventOverlap

時間が重なる、時刻のあるイベントを、1 つの列の中でどう並べるかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: Avalonia `SlotEventOverlap`、WinForms `SlotEventOverlap`、WPF `SlotEventOverlap`。v1.1 から
- **EventCalendar（JavaScript）での名前**: `slotEventOverlap`

`true` のときは、重なるイベントを幅を広めにして、少し重ねて表示します。`false` にすると、イベント同士は重ならず、列の幅を分け合います。

```csharp
calendar.SlotEventOverlap = false;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotEventOverlap, false);
```
