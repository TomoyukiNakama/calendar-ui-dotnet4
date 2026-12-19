# 日付の強調

いくつかの日の背景の色を変えます。ここでは、会社の休日 2 日と 12 月 25 日です。祝日、休業日、締め切りなど、
イベントではない特別な日に使います。

![日付を強調した月ビュー](/images/ja/highlighted-dates.png)

## コード

3 つの UI で同じコードです。

```csharp
DateTime today = DateTime.Today;
calendar.Engine.SetOption(CalendarOptionKeys.HighlightedDates, new[]
{
    today.AddDays(3),
    today.AddDays(10),
    new DateTime(today.Year, 12, 25),
});

// 必要なら、強調の色を変える（v1.4 から）
calendar.CalendarTheme = CalendarTheme.Light.WithHighlightBackground("#FFE4E6");
```

## しくみ

- [`HighlightedDates`](../options/date-navigation.md#highlighteddates): 強調する日の一覧です。時刻は無視されます。
  コントロールのプロパティにはないので、`calendar.Engine` から設定します。
- それらの日は、テーマの `HighlightBackground` の色になります。ライト テーマでは薄い青（`#ECFEFF`）、ダーク テーマでは
  濃い青（`#053345`）です。
- 強調は、どの種類のビューにも表示されます。日グリッドでは日のセル、時間グリッドとタイムラインでは日の列、リストでは日の見出しの
  背景が変わります。
- `WithHighlightBackground` は、強調の色を変えたテーマを作ります。[ダーク テーマと独自のテーマ](dark-theme.md) を見てください。

## バリエーション

- **後から日を変える**: 新しい一覧でオプションを設定し直します。カレンダーは一覧の変更を見ていないので、
  前に渡した配列やリストを書き換えるのではなく、設定し直してください。
- **表示している日だけ**: 表示する期間が変わったときに一覧を作ります。コントロールは、表示している期間を、
  通知（.NET のイベント）`DatesSet` で知らせます。[通知](../reference/notifications.md) を見てください。
- **強調をすべてやめる**: `calendar.Engine.ResetOption(CalendarOptionKeys.HighlightedDates);`

## 注意

- 強調は表示だけのものです。強調した日も、クリックや選択ができ、イベントをドラッグして置けます。利用者に使わせたくない日には、
  [移動できる範囲](valid-range.md) や [ドラッグの制約](drag-constraints.md) を使います。
- 今日には、別の背景の色（テーマの `TodayBackground`）が付きます。
- 期間に色と**名前**を付けたいときは、背景イベントのほうが向いています。[背景イベント](background-events.md) を見てください。

## 関連ページ

- [ダーク テーマと独自のテーマ](dark-theme.md)
- [テーマと見た目](../more/theming.md): テーマの色の一覧
- [日付と移動のオプション](../options/date-navigation.md)
