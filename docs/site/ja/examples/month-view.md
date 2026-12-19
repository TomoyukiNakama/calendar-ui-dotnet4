# 月ビュー

1 か月を日のセルの表で表示します。週を月曜から始め、予定の多い日は「他 N 件」にまとめます。
カレンダー アプリの全体を見渡す画面に使います。

![「+N 件」のある月ビュー](/images/ja/more-link.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.DayGridMonth;   // 既定のビュー
calendar.FirstDay = DayOfWeek.Monday;        // 週を月曜から始める
calendar.DayMaxEvents = true;                // 週の高さをそろえ、入りきらない分を「他 N 件」にする

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "trip", Title = "出張", AllDay = true,
    Start = today.AddDays(2), End = today.AddDays(5),   // 3 日間。End は最後の日の翌日
});
for (int i = 0; i < 6; i++)
{
    calendar.AddEvent(new EventInput
    {
        Id = "meeting" + i, Title = "会議 " + (i + 1),
        Start = today.AddHours(9 + i), End = today.AddHours(10 + i),
    });
}
```

Avalonia と WPF では、3 つのオプションを属性で書くこともできます。

```xml
<cal:EventCalendar x:Name="calendar" View="dayGridMonth" FirstDay="Monday" DayMaxEvents="True" />
```

## しくみ

- [`View`](../options/view-toolbar.md#view): ビューの名前です。`dayGridMonth` は、何も設定しないときのビューです。
- [`FirstDay`](../options/date-navigation.md#firstday): 週の最初の曜日です（既定は日曜）。列の並びが決まります。
- [`DayMaxEvents`](../options/day-grid.md#daymaxevents): `true` にすると、行がコントロールの高さを分け合い、入りきらないイベントは
  「他 N 件」（英語では「+N more」）に隠れます。利用者がそれを押すと、その日のイベントの一覧が小さなポップアップで開きます。
- 月ビューは週単位で表示するので、前後の月の日も含みます。それらの日付の数字は薄く表示されます。
- イベントの時刻は、始まりだけが表示されます。終日イベントと日をまたぐイベントは、日をまたぐ帯になります。

## バリエーション

- **`DayMaxEvents` を使わない**（既定）と、イベントは隠れません。行がイベントの数に合わせて高くなり、ビューが縦にスクロールします。
- **「他 N 件」の文字**: [`MoreLinkContent`](../options/day-grid.md#morelinkcontent) を設定します。
  例: `calendar.Engine.SetOptions(o => o.MoreLinkContent = count => "ほか " + count + " 件");`
- **コードからポップアップを開く**: `calendar.OpenPopup(date)` は表示されている日のポップアップを開き、`calendar.ClosePopup()` は閉じます。
  開いている日は `calendar.PopupDate` で分かります（[メソッド](../reference/methods.md)）。
- **土日を表示しない**: `calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });`
  で 2 つの列がなくなります（[`HiddenDays`](../options/date-navigation.md#hiddendays)）。
- `dayGridWeek` と `dayGridDay` は、同じ種類のセルを 1 週間分・1 日分だけ表示します。

## 関連ページ

- [週番号](week-numbers.md)、[日付の強調](highlighted-dates.md)
- [日グリッドのオプション](../options/day-grid.md)
- [日付の書式](date-formats.md): 曜日の見出しと、セルの日付の文字
