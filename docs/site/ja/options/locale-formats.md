# ロケールと書式

内蔵の文言の言語と、日付や時刻の書き方を決めるオプションです。タイトル、日付の見出し、時刻のラベル、イベントの時刻の書式を設定します。

書式のオプションの型は、すべて `DateFormat` です。.NET の書式文字列はそのまま代入でき、関数で作ることもできます。作り方は [日付の書式](../reference/date-format-object.md) で説明しています。書式のオプションは、どれもコントロールのプロパティにはありません。`Engine.SetOption` か `Engine.SetOptions` で設定します。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値（ja-JP） | 説明 |
|---|---|---|
| [`Culture`](#culture) | アプリの現在のカルチャ | 文言と日付の書式に使うカルチャ |
| [`TitleFormat`](#titleformat) | ビューによる | ツールバーのタイトル |
| [`DayHeaderFormat`](#dayheaderformat) | ビューによる | 日付の見出し |
| [`DayCellFormat`](#daycellformat) | `10日` | 日のセルの日付 |
| [`DayPopoverFormat`](#daypopoverformat) | `2026年12月10日` | 「+N more」のポップアップのタイトル |
| [`EventTimeFormat`](#eventtimeformat) | `10:00` | イベントの時刻 |
| [`SlotLabelFormat`](#slotlabelformat) | `10:00` | 時刻のラベル |
| [`ListDayFormat`](#listdayformat) | `木曜日` | リストの日付見出しの左側の文字 |
| [`ListDaySideFormat`](#listdaysideformat) | `2026年12月10日` | リストの日付見出しの右側の文字 |
| [`MonthHeaderFormat`](#monthheaderformat) | `12月` | タイムラインの見出しの月の段 |

既定値は、`Culture` に合わせて変わる内蔵の書式です。それぞれの節に、`en-US` と `ja-JP` での表示を載せています。

いくつかの書式をまとめて設定する例です。

```csharp
engine.SetOptions(o =>
{
    // .NET の書式文字列は、そのまま DateFormat に変換される
    o.DayHeaderFormat = "M/d (ddd)";
    o.EventTimeFormat = "H:mm";
    o.SlotLabelFormat = "H:mm";

    // 日付から、または日付とカレンダーのカルチャから作る関数
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day.ToString());
    o.ListDayFormat = DateFormat.FromFunc((date, culture) => date.ToString("M月d日 (ddd)", culture));

    // 表示している最初の日と最後の日から作る関数
    o.TitleFormat = DateFormat.FromRangeFunc((start, end, culture) =>
        start == end ? start.ToString("yyyy/M/d", culture) : $"{start:yyyy/M/d} - {end:M/d}");
});
```

`SetOption` では、書式文字列を `DateFormat.FromPattern` で包みます。

```csharp
engine.SetOption(CalendarOptionKeys.EventTimeFormat, DateFormat.FromPattern("H:mm"));
```

`TitleFormat` と `DayHeaderFormat` は、ビューごとに既定値が違います。そのため、上の例のように全体に設定すると、すべてのビューが変わります。1 つのビューだけ変えるには、ビュー別に設定します。

```csharp
engine.SetOptions(o =>
{
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("yyyy年M月"));
    o.Views[BuiltInViews.TimeGridDay].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("M月d日 (dddd)"));
});
```

例の [日付の書式](../examples/date-formats.md) と [言語と地域](../examples/locale.md) も見てください。

## Culture

内蔵の文言の言語と、日付・時刻の書式を決めるカルチャです。

- **型**: `CultureInfo`
- **既定値**: `null`（アプリの現在のカルチャ `CultureInfo.CurrentCulture`）
- **コントロールのプロパティ**: Avalonia `Culture`、WinForms `Culture`、WPF `Culture`（XAML とデザイナーでは `"ja-JP"` のようなカルチャ名）
- **EventCalendar（JavaScript）での名前**: `locale`

- **文言**: 内蔵の文言（ボタンの文字、「終日」、「予定はありません」、「他 N 件」）は、英語と日本語があります。カルチャの言語が日本語（`ja`）なら日本語、それ以外はすべて英語になります。ほかの言語にするには、[`ButtonText`](view-toolbar.md#buttontext)、[`AllDayContent`](time-grid.md#alldaycontent)、[`NoEventsContent`](list.md#noeventscontent)、[`MoreLinkContent`](day-grid.md#morelinkcontent) で文言を置き換えます。
- **書式**: 日付と時刻は、どのカルチャでも、そのカルチャで書式にかけられます（曜日名、月名、月と日の順、12 時間制か 24 時間制か）。自分で設定した書式文字列や関数にも使われます。
- **週の最初の曜日**: カルチャからは決まりません。[`FirstDay`](date-navigation.md#firstday) を設定してください。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

```csharp
engine.SetOption(CalendarOptionKeys.Culture, CultureInfo.GetCultureInfo("ja-JP"));
```

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar Culture="ja-JP" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar Culture="ja-JP" />
```

:::

`CultureInfo` には `using System.Globalization;` が必要です。

## TitleFormat

ツールバーのタイトルの書式です。

- **型**: `DateFormat`
- **既定値**: ビューで決まります（下の表）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `titleFormat`

| ビュー | 既定値 | en-US | ja-JP |
|---|---|---|---|
| `dayGridMonth`、`listMonth`、`timelineMonth`、`resourceTimelineMonth` | `DateFormat.YearMonth` | `December 2026` | `2026年12月` |
| `timeGridDay`、`listDay`、`resourceTimeGridDay`、`timelineDay`、`resourceTimelineDay` | `DateFormat.LongDate` | `December 10, 2026` | `2026年12月10日` |
| `listYear`、`timelineYear`、`resourceTimelineYear` | `DateFormat.Year` | `2026` | `2026年` |
| そのほかのビュー（週のビュー、`dayGridDay`、独自のビュー。独自のビューは、元にしたビューが上の行にあればその値） | `DateFormat.MediumDateRange` | `Dec 6 – 12, 2026` | `2026年12月6日～12日` |

タイトルは、2 つの日付から作られます。表示している期間の最初の日と、最後の日です（最後の日そのもので、その翌日ではありません）。

- `DateFormat.FromRangeFunc` で作った書式は、2 つの日付を両方受け取ります。
- それ以外の書式（書式文字列、日付 1 つの関数）は、それぞれの日付にかけられ、2 つの結果が「 – 」（日本語では「～」）でつながれます。2 つが同じ文字になるときは、1 つだけ表示されます。書式文字列 `"yyyy年M月"` は、1 か月の表示で「2026年12月」になります。

今のタイトルは `engine.View.Title` で読めます。

## DayHeaderFormat

日グリッド、時間グリッド、タイムラインの、日付の見出しの書式です。

- **型**: `DateFormat`
- **既定値**: ビューで決まります（下の表）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `dayHeaderFormat`

| ビュー | 既定値 | en-US | ja-JP |
|---|---|---|---|
| `dayGridMonth` | `DateFormat.WeekdayShort` | `Thu` | `木` |
| `dayGridDay`、`timeGridDay`、`resourceTimeGridDay`、`timelineDay`、`resourceTimelineDay` | `DateFormat.WeekdayLong` | `Thursday` | `木曜日` |
| `timelineMonth`、`timelineYear`、`resourceTimelineMonth`、`resourceTimelineYear` | `DateFormat.WeekdayShortDay` | `10 Thu` | `10日(木)` |
| そのほかのビュー（週のビュー） | `DateFormat.WeekdayShortMonthDay` | `Thu, 12/10` | `12/10(木)` |

リストでは、このオプションは使われません。[`ListDayFormat`](#listdayformat) を見てください。

## DayCellFormat

日グリッドのそれぞれのセルに表示する日付の書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.DayNumber`（en-US は `10`、ja-JP は `10日`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `dayCellFormat`

## DayPopoverFormat

「+N more」のリンクで開くポップアップ（[`DayMaxEvents`](day-grid.md#daymaxevents)）の、タイトルの書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.LongDate`（en-US は `December 10, 2026`、ja-JP は `2026年12月10日`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `dayPopoverFormat`

## EventTimeFormat

イベントに表示する時刻の書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.Time`（en-US は `10:00 AM`、ja-JP は `10:00`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventTimeFormat`

終わりの時刻も表示するかどうかは、[`DisplayEventEnd`](events.md#displayeventend) で決まります。表示する場合は、始まりと終わりが、[`TitleFormat`](#titleformat) に書いた決まりで期間として書式にかけられます。既定の書式では、`10:00 – 11:30 AM`（en-US）、`10:00～11:30`（ja-JP）になります。

終日イベントには、時刻は表示されません。書式にかけた時刻は、[`EventContent`](events.md#eventcontent) の関数が `TimeText` として受け取る値でもあります。

## SlotLabelFormat

時間グリッドとタイムラインの、時刻のラベルの書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.Time`（en-US は `10:00 AM`、ja-JP は `10:00`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `slotLabelFormat`

ラベルを出す間隔は、[`SlotLabelInterval`](time-grid.md#slotlabelinterval) で決まります。

## ListDayFormat

リストの日付見出しの、始まり側（左側）の文字の書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.WeekdayLong`（en-US は `Thursday`、ja-JP は `木曜日`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `listDayFormat`

## ListDaySideFormat

リストの日付見出しの、終わり側（右側）の文字の書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.LongDate`（en-US は `December 10, 2026`、ja-JP は `2026年12月10日`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `listDaySideFormat`

## MonthHeaderFormat

タイムラインの月・年表示（`timelineMonth`、`timelineYear` と、そのリソース版）の見出しにある、月の段の書式です。

- **型**: `DateFormat`
- **既定値**: `DateFormat.MonthLong`（en-US は `December`、ja-JP は `12月`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `monthHeaderFormat`

```csharp
engine.SetOption(CalendarOptionKeys.MonthHeaderFormat, DateFormat.FromPattern("MMM"));
```
