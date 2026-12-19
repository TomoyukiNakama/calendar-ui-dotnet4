# 独自のビュー

自分のビューを 2 つ定義します。4 日分の時間グリッドと、2 週間分のリストです。独自のビューは、組み込みのビューに新しい名前を付け、
期間やオプションを変えたものです。組み込みの期間（日・週・月・年）が合わないときに使います。

![4 日間の時間グリッド](/images/ja/custom-view.png)

## コード

3 つの UI で同じコードです。`using System.Collections.Generic;` が必要です。

```csharp
calendar.Engine.SetOptions(o =>
{
    // 4 日分の時間グリッド
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;                  // 元にする組み込みのビュー
    fourDays.Duration = CalendarDuration.FromDays(4);          // 4 日分を表示
    fourDays.Set(CalendarOptionKeys.TitleFormat, DateFormat.MediumDateRange);
    fourDays.Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));

    // 2 週間分のリスト
    ViewOptions twoWeeks = o.Views["twoWeeks"];
    twoWeeks.Type = BuiltInViews.ListWeek;
    twoWeeks.Duration = CalendarDuration.FromWeeks(2);

    o.ButtonText = new Dictionary<string, string>
    {
        ["fourDays"] = "4 日",
        ["twoWeeks"] = "2 週間",
    };
    o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays,twoWeeks");
});
calendar.View = "fourDays";   // ビューを定義した後で設定する
```

## しくみ

- `Views["名前"]` は、その名前のビューのオプションを返します。新しい名前なら、そこで作られます。名前は自由に決められます。
- `Type`: 元にする組み込みのビューです。表示の種類（日グリッド、時間グリッド、リスト、タイムライン）と、書式などの既定値が
  これで決まります。
- `Duration`: 1 つの画面に表示する期間です（[`Duration`](../options/date-navigation.md#duration)）。`prev` と `next` も、この期間ずつ動きます。
  値は [`CalendarDuration`](../reference/duration-object.md) で作ります。週単位の期間は、週の最初の曜日から始まります。
- `Set(CalendarOptionKeys.X, 値)`: そのほかのオプションを、このビューだけに設定します。ここでは、タイトルを日付の範囲の書式にし
  （[`TitleFormat`](../options/locale-formats.md#titleformat)）、枠を 15 分にしています。
- [`ButtonText`](../options/view-toolbar.md#buttontext) でボタンに名前を付け、[`HeaderToolbar`](../options/view-toolbar.md#headertoolbar) で
  並べます。独自のビューは、組み込みのビューと同じように、ツールバーにも `View` にも使えます。

## 注意

- `View` に新しい名前を設定するのは、**定義した後**にしてください。知らない名前を設定すると `InvalidOperationException` になります。
  同じ理由で、XAML の `View` 属性には書かず、上のようにコードから設定します。
- `Type` は、組み込みのビューの名前でなければなりません。期間とオプションは変えられますが、新しい種類の表示を作ることはできません。
- リソースのビュー（`resourceTimeGridDay`、`resourceTimelineWeek` など）を元にしたビューは、リソースも表示します（v1.4 から）。
- 組み込みのビューのオプションをそのビューだけ変えるときも、同じ `Views` に組み込みの名前で設定します。
  `o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));`
  （[オプションの設定方法](../options/index.md)）

## 関連ページ

- [ツールバーのボタン](toolbar-buttons.md)
- [日ビュー](day-view.md)、[リスト ビュー](list-view.md): この例の元になっているビュー
- [ビュー](../reference/view-object.md): 今のビューの名前・タイトル・期間を読む
