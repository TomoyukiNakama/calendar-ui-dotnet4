# 日付の書式

カレンダーの日付と時刻の書き方を変えます。時刻を「H:mm」の形にし、週ビューの日の見出しを短くし、タイトルを自分の形にします。
カルチャの書式が、アプリのほかの画面の書き方と合わないときに使います。

## コード

3 つの UI で同じコードです。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek");
calendar.Engine.SetOptions(o =>
{
    // .NET の書式文字列（文字列は DateFormat に変換されます）
    o.EventTimeFormat = "H:mm";
    o.SlotLabelFormat = "H:mm";

    // 日付から文字を作る関数
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day == 1 ? date.ToString("M/d") : date.Day.ToString());

    // 1 つのビューだけ: 週ビューの日の見出しとタイトル
    ViewOptions week = o.Views[BuiltInViews.TimeGridWeek];
    week.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
    week.Set(CalendarOptionKeys.TitleFormat, DateFormat.FromRangeFunc((start, end, culture) =>
        start.ToString("yyyy/M/d", culture) + " - " + end.ToString("M/d", culture)));

    // 1 つのビューだけ: 月ビューのタイトル
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("yyyy年 M月"));
});
```

## しくみ

書式のオプションの型は、どれも [`DateFormat`](../reference/date-format-object.md) です。作り方は 4 つあります。

| 作り方 | 使いどころ |
|---|---|
| 文字列、または `DateFormat.FromPattern("d (ddd)")` | .NET の日付の書式文字列です。曜日や月の名前は `Culture` の言語で出ます |
| `DateFormat.FromFunc(date => ...)` | 日付から文字を作る関数です。カルチャも受け取る形（`(date, culture) => ...`）もあります |
| `DateFormat.FromRangeFunc((start, end, culture) => ...)` | 開始と終了の 2 つから作る関数です。タイトルとイベントの時刻に使います |
| `DateFormat.MediumDateRange`、`DateFormat.Time` など | 内蔵の書式です（既定値に使われているもの） |

書式のオプションは、コントロールのプロパティにはありません。`calendar.Engine.SetOptions` で設定します。

| オプション | どこの文字か |
|---|---|
| [`TitleFormat`](../options/locale-formats.md#titleformat) | ツールバーのタイトル |
| [`DayHeaderFormat`](../options/locale-formats.md#dayheaderformat) | 日グリッド、時間グリッド、タイムラインの日の見出し |
| [`DayCellFormat`](../options/locale-formats.md#daycellformat) | 日グリッドのセルの日付 |
| [`DayPopoverFormat`](../options/locale-formats.md#daypopoverformat) | 「他 N 件」のポップアップのタイトル |
| [`EventTimeFormat`](../options/locale-formats.md#eventtimeformat) | イベントの時刻 |
| [`SlotLabelFormat`](../options/locale-formats.md#slotlabelformat) | 時間グリッドとタイムラインの時刻のラベル |
| [`ListDayFormat`](../options/locale-formats.md#listdayformat)、[`ListDaySideFormat`](../options/locale-formats.md#listdaysideformat) | リスト ビューの日の見出しの、左と右の文字 |
| [`MonthHeaderFormat`](../options/locale-formats.md#monthheaderformat) | タイムラインの月・年表示の、月の段（v1.4 から） |

## 注意

- **`TitleFormat` と `DayHeaderFormat` は、ビュー別に設定してください。** この 2 つは、既定値がビューによって違います（月のタイトルは
  「2026年12月」、週のタイトルは「2026年12月6日～12日」）。カレンダー全体に設定した値はすべてのビューで使われるので、たいていは
  望んだ結果になりません。上のように `Views[名前].Set(...)` を使うと、1 つのビューだけに設定できます。
- **タイトルとイベントの時刻は「期間」です。** 書式には開始と終了の 2 つが渡されます。タイトルの終了は、期間の最後の日です。
  `FromRangeFunc` 以外で作った書式は、開始と終了のそれぞれに適用され、結果が「～」（英語では「 – 」）でつながれます。2 つが同じ文字に
  なるときは 1 つだけ出ます。`"yyyy年 M月"` が月のタイトルに使えるのは、そのためです。
- イベントの時刻に終わりを出すかどうかは、書式ではなく [`DisplayEventEnd`](../options/events.md#displayeventend) で決まります。
- ほかの国のふつうの書式にしたいだけなら、[`Culture`](../options/locale-formats.md#culture) を設定します（[言語と地域](locale.md)）。

## 関連ページ

- [言語と地域](locale.md)
- [イベントの表示を変える](custom-event-content.md): 時刻だけでなく、イベントの文字全体を変える
- [ロケールと書式のオプション](../options/locale-formats.md): それぞれの書式の既定値
