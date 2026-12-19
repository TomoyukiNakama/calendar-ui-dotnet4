# 日付の書式

`DateFormat`（名前空間 `CalendarUI`）は、日付・時刻・日付の範囲をどのような文字にするかを表します。タイトル、日の見出し、
イベントの時刻など、日付の書き方を決めるオプションは、すべて `DateFormat` を受け取ります。

いちばん簡単な `DateFormat` は、.NET の書式文字列です。文字列をそのまま代入できます。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.DayHeaderFormat = "M/d (ddd)";
    o.EventTimeFormat = "H:mm";
});
```

書式のオプションは、どれもコントロールのプロパティにはありません。`calendar.Engine` から設定します（3 つの UI で同じ
書き方です）。

## 作り方

| 作り方 | 内容 |
|---|---|
| 文字列を代入、または `DateFormat.FromPattern("M/d (ddd)")` | .NET の日付の書式文字列。曜日名や月名は `Culture` の言語で出ます |
| `DateFormat.FromFunc(date => ...)` | 日付から文字列を作る関数（`Func<DateTime, string>`） |
| `DateFormat.FromFunc((date, culture) => ...)` | 日付とカレンダーの `Culture` から作る関数 |
| `DateFormat.FromRangeFunc((start, end, culture) => ...)` | 開始と終了の 2 つから作る関数（タイトルとイベントの時刻） |
| `DateFormat.LongDate` などの静的プロパティ | 内蔵の書式（既定値に使われているもの。下に一覧があります） |

```csharp
calendar.Engine.SetOptions(o =>
{
    // .NET の書式文字列（文字列から DateFormat へ暗黙に変換されます）
    o.SlotLabelFormat = "H:mm";

    // 関数
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day.ToString());
    o.ListDayFormat = DateFormat.FromFunc((date, culture) => date.ToString("M月d日 (ddd)", culture));

    // 範囲から作る関数。タイトルでは、終了は期間の最後の日です
    o.TitleFormat = DateFormat.FromRangeFunc((start, end, culture) =>
        start == end ? start.ToString("yyyy/M/d", culture) : start.ToString("yyyy/M/d", culture) + " - " + end.ToString("M/d", culture));
});
```

`FromPattern`・`FromFunc`・`FromRangeFunc` に `null` を渡すと `ArgumentNullException` になります。`DateFormat` は、
作った後は変えられません。

## 範囲の書式

1 つの日付ではなく範囲を書式にかけるオプションが 2 つあります。タイトル（`TitleFormat`。期間の最初の日から最後の日まで）と、
イベントの時刻（`EventTimeFormat`。終わりも表示するときは、始まりから終わりまで）です。

- `FromRangeFunc` で作った書式は、2 つの日付を受け取って、すべてを自分で決めます。
- それ以外の書式は、開始と終了をそれぞれ書式にかけて、「 – 」（日本語では「～」）でつなぎます。2 つが同じ文字列になるときは、
  1 つだけ出ます。そのため、月のビューのタイトルに `"yyyy年M月"` を指定すると、「2026年12月～2026年12月」ではなく
  「2026年12月」になります。

## 使われる場所

既定の表示は、カルチャが `en-US` のときと `ja-JP` のときの例です。

| オプション | どこの文字か | 既定の表示（en-US / ja-JP） |
|---|---|---|
| `TitleFormat` | ツールバーのタイトル | 週: `Dec 6 – 12, 2026` / `2026年12月6日～12日`、月: `December 2026` / `2026年12月`、日: `December 10, 2026` / `2026年12月10日`、年: `2026` / `2026年` |
| `DayHeaderFormat` | 日の列の見出し | 週: `Thu, 12/10` / `12/10(木)`、月: `Thu` / `木`、日: `Thursday` / `木曜日`、タイムラインの月・年: `10 Thu` / `10日(木)` |
| `DayCellFormat` | 日グリッドのマスの日付 | `10` / `10日` |
| `DayPopoverFormat` | 「+N more」のポップアップのタイトル | `December 10, 2026` / `2026年12月10日` |
| `EventTimeFormat` | イベントの時刻 | `10:00 AM`、終了付きは `10:00 – 11:30 AM` / `10:00`、終了付きは `10:00～11:30` |
| `SlotLabelFormat` | 時間グリッドとタイムラインの時刻の目盛り | `10:00 AM` / `10:00` |
| `ListDayFormat` | リストのビューの日の見出しの左側 | `Thursday` / `木曜日` |
| `ListDaySideFormat` | リストのビューの日の見出しの右側 | `December 10, 2026` / `2026年12月10日` |
| `MonthHeaderFormat` | タイムラインの月・年のビューの月の段（v1.4 から） | `December` / `12月` |

`TitleFormat` と `DayHeaderFormat` の既定は、ビューによって違います。オプションを設定すると、**すべての**ビューがその書式に
なります。1 つのビューだけ変えたいときは、そのビューに書式を設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("yyyy年M月"));
    o.Views[BuiltInViews.TimeGridDay].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("M月d日 (dddd)"));
});
```

イベントの時刻に終わりを出すかどうかは、書式ではなく、オプション `DisplayEventEnd` で決まります（既定では、時間グリッドと
リストでは出し、日グリッドとタイムラインでは出しません）。

## 内蔵の書式

次の静的プロパティは、既定値に使われている書式です。カルチャに合わせて変わります。`en-US` と `ja-JP` では下の表の文字に
なり、ほかのカルチャでは、そのカルチャの書式から作った近い形になります。

| プロパティ | en-US | ja-JP |
|---|---|---|
| `DateFormat.Year` | `2026` | `2026年` |
| `DateFormat.YearMonth` | `December 2026` | `2026年12月` |
| `DateFormat.LongDate` | `December 10, 2026` | `2026年12月10日` |
| `DateFormat.MediumDateRange` | `Dec 6 – 12, 2026`（1 日なら `Dec 10, 2026`） | `2026年12月6日～12日` |
| `DateFormat.MonthLong` | `December` | `12月` |
| `DateFormat.WeekdayShort` | `Thu` | `木` |
| `DateFormat.WeekdayLong` | `Thursday` | `木曜日` |
| `DateFormat.WeekdayShortMonthDay` | `Thu, 12/10` | `12/10(木)` |
| `DateFormat.WeekdayShortDay` | `10 Thu` | `10日(木)` |
| `DateFormat.DayNumber` | `10` | `10日` |
| `DateFormat.Time` | `10:00 AM`（範囲: `10:00 – 11:30 AM`） | `10:00`（範囲: `10:00～11:30`） |

あるビューだけ既定の書式に戻すときや、別の場所で同じ書式を使うときに使えます。

```csharp
calendar.Engine.SetOptions(o => o.ListDaySideFormat = DateFormat.WeekdayShortMonthDay);
```

## 自分で書式を使う

`DateFormat` にはメソッドが 2 つあり、カレンダーと同じ文字を自分の画面でも作れます。

| メソッド | 返すもの |
|---|---|
| `Format(date, culture)` | 1 つの日付の文字 |
| `FormatRange(start, end, culture)` | 範囲の文字（上の「範囲の書式」） |

```csharp
CalendarEngine engine = calendar.Engine;
DateFormat format = engine.GetOption(CalendarOptionKeys.DayPopoverFormat);
string text = format.Format(new DateTime(2026, 12, 10), engine.Culture);   // ja-JP なら「2026年12月10日」
```

## 関連ページ

- [オプション: ロケールと書式](../options/locale-formats.md)
- [例: 日付の書式](../examples/date-formats.md) と [言語と地域](../examples/locale.md)
- [ビュー](view-object.md): ビューの `Title` は `TitleFormat` で作られます
