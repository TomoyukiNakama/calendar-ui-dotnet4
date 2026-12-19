# 週番号

月ビューに週の番号を表示し、その文字を「W51」から「第 51 週」に変えます。週番号で予定を立てる職場で使います。

![週番号を表示した月ビュー](/images/ja/week-numbers.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.DayGridMonth;
calendar.FirstDay = DayOfWeek.Monday;   // 月曜から日曜までの週: ISO の週番号
calendar.WeekNumbers = true;
calendar.Engine.SetOptions(o =>
{
    o.WeekNumberContent = (week, date) => "第 " + week + " 週";
});
```

## しくみ

- [`WeekNumbers`](../options/day-grid.md#weeknumbers): 日グリッドのビュー（`dayGridMonth`、`dayGridWeek`、`dayGridDay`）に週番号を
  表示します。月曜のセルに書かれます。週が日曜から始まるときは、日曜のセルです。
- 週の数え方は [`FirstDay`](../options/date-navigation.md#firstday) で決まります。週が日曜から始まるとき（既定）は、1 月 1 日を含む週が
  第 1 週です。それ以外のときは ISO の決まりで、その年の最初の木曜を含む週が第 1 週です。
- [`WeekNumberContent`](../options/day-grid.md#weeknumbercontent): 週番号と、その週の日付から、表示する文字を返す関数です。設定しないと、
  「W」と 2 桁の数字（「W05」）になります。コントロールのプロパティにはないので、`calendar.Engine.SetOptions` で設定します。

## バリエーション

- **数字だけ**: `o.WeekNumberContent = (week, date) => week.ToString();`
- **タイムライン**（v1.4 から）: `WeekNumbers` を設定すると、タイムラインのビューの見出しに週の段が付きます（表示がちょうど 1 週間の
  ときは付きません）。文字には同じ `WeekNumberContent` が使われます。[タイムライン](timeline.md) を見てください。
- **XAML で設定する**（Avalonia・WPF）: `EventCalendar` 要素に `WeekNumbers="True"` と書きます。WinForms では、デザイナーの
  プロパティ グリッドにプロパティがあります。

## 注意

- 時間グリッドとリストのビューには、週番号は表示されません。
- 週番号の文字の大きさは、イベントの文字と同じく、コントロールのフォントの 0.85 倍です。

## 関連ページ

- [月ビュー](month-view.md)
- [日グリッドのオプション](../options/day-grid.md)
- [言語と地域](locale.md): 週の始まりの曜日は、カルチャからは決まりません
