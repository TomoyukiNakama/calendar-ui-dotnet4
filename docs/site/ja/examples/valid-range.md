# 移動できる範囲

カレンダーを、今月とその後の 2 か月に限ります。範囲の外の日は無効の表示になり、ツールバーのボタンは範囲の端で止まります。
決まった期間だけ予約を受け付ける画面などに使います。

![範囲の外の日は無効になる](/images/ja/valid-range.png)

## コード

3 つの UI で同じコードです。

```csharp
DateTime today = DateTime.Today;
DateTime first = new DateTime(today.Year, today.Month, 1);
DateTime last = first.AddMonths(3).AddDays(-1);   // 再来月の最後の日。この日も範囲に含む

calendar.Editable = true;
calendar.Selectable = true;
calendar.Engine.SetOption(CalendarOptionKeys.ValidRange, new ValidRange(first, last));
```

## しくみ

- [`ValidRange`](../options/date-navigation.md#validrange): 利用者が移動と操作をできる日付の範囲です。`new ValidRange(開始, 終了)` で作ります。
  開始の日も終了の日も範囲に含みます。コントロールのプロパティにはないので、`calendar.Engine` から設定します。
- 範囲の外の日は、無効の表示になります。クリックも選択もできず、イベントをドラッグして置くこともできません。
- ツールバーの `prev`、`next`、`today` のボタンは、移動先に表示される日がすべて範囲の外になるとき、押せなくなります。
- [`Editable`](../options/interaction.md#editable) と [`Selectable`](../options/interaction.md#selectable) は、範囲の端でドラッグや選択を
  試せるようにするために有効にしています。

## バリエーション

- **片側だけ限る**: 限らない側に `null` を渡します。`new ValidRange(DateTime.Today, null)` は今日と未来、
  `new ValidRange(null, DateTime.Today)` は今日と過去だけになります。
- **制限をなくす**: `calendar.Engine.SetOption(CalendarOptionKeys.ValidRange, ValidRange.Unbounded);`
- **日付を自分で確かめる**: `calendar.Engine.GetOption(CalendarOptionKeys.ValidRange).IsOutside(date)` は、範囲の外の日付に `true` を返します。
  時刻のない日付（`date.Date`）を渡してください。

## 注意

- コードから呼んだ `calendar.Next()`、`calendar.Prev()`、`calendar.GotoDate(...)` は**制限されません**。必要なら、呼ぶ前に日付を確かめてください。
- 開始と終了の時刻は無視され、範囲は日単位になります。日時は壁時計時刻で、タイムゾーンの変換はしません。

## 関連ページ

- [ドラッグの制約](drag-constraints.md): 個々のイベントを動かせる場所を限る
- [日付の強調](highlighted-dates.md)
- [日付と移動のオプション](../options/date-navigation.md)
