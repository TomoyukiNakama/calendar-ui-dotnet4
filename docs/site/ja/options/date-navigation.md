# 日付と移動

カレンダーがどの日付を表示するかを決めるオプションです。表示の基準になる日付、表示する期間の長さ、前後ボタンで動く長さ、週の始まり、そして表示しない曜日・強調する日・移動できる範囲を設定します。

日時は壁時計時刻（`Kind=Unspecified` の `DateTime`）で、タイムゾーンの変換はしません。例外として、`Kind=Utc` の `DateTime` は PC のローカル時刻に変換されます。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`Date`](#date) | 今日 | 表示する期間の基準になる日付 |
| [`Duration`](#duration) | ビューによる | 表示する期間の長さ |
| [`DateIncrement`](#dateincrement) | `null`（`Duration` と同じ） | 前後ボタンで動く長さ |
| [`FirstDay`](#firstday) | `Sunday` | 週の最初の曜日 |
| [`HiddenDays`](#hiddendays) | 空 | 表示しない曜日 |
| [`HighlightedDates`](#highlighteddates) | 空 | 背景を強調する日付 |
| [`ValidRange`](#validrange) | 制限なし | 移動と操作ができる日付の範囲 |

## Date

表示する期間の基準になる日付です。カレンダーは、この日を含む期間を表示します。月表示ならその月、週表示ならその週です。

- **型**: `DateTime?`
- **既定値**: `null`（今日）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定するか、コントロールの `GotoDate` メソッドで移動します
- **EventCalendar（JavaScript）での名前**: `date`

時刻は切り捨てられ、その日の 0 時として保存されます。`null` を設定すると今日になります。

「今日」は、カレンダーを作った時点の今日です。アプリを日をまたいで動かし続けても、基準の日付は自動では進みません。

今の値は `engine.Date` で読めます。ツールバーの前後ボタンと今日ボタン、メソッドの `Next()`、`Prev()`、`GotoToday()`、`GotoDate()` で変わります（[メソッド](../reference/methods.md)）。ビューを切り替えても変わりません。

```csharp
engine.SetOption(CalendarOptionKeys.Date, new DateTime(2026, 12, 1));
```

## Duration

1 つの画面に表示する期間の長さです。

- **型**: `CalendarDuration`
- **既定値**: ビューで決まります（下の表）。決めていないビューでは 1 週間
- **コントロールのプロパティ**: なし。`Views[名前].Duration` でビュー別に設定します
- **EventCalendar（JavaScript）での名前**: `duration`

| ビュー | 既定値 |
|---|---|
| `dayGridMonth`、`listMonth`、`timelineMonth`、`resourceTimelineMonth` | 1 か月 |
| `dayGridWeek`、`timeGridWeek`、`listWeek`、`timelineWeek`、`resourceTimeGridWeek`、`resourceTimelineWeek` | 1 週間 |
| `dayGridDay`、`timeGridDay`、`listDay`、`timelineDay`、`resourceTimeGridDay`、`resourceTimelineDay` | 1 日 |
| `listYear`、`timelineYear`、`resourceTimelineYear` | 1 年 |

このオプションは、ふつう独自のビューを定義するときに設定します。`Views` に新しい名前を使い、元にする組み込みビュー（`Type`）と `Duration` を設定します。ビューは、表示するビューに指定する前に定義してください。知らないビュー名を指定すると `InvalidOperationException` になります。

```csharp
engine.SetOptions(o =>
{
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;            // 元にする組み込みビュー
    fourDays.Duration = CalendarDuration.FromDays(4);    // 4 日分を表示
});
engine.SetOption(CalendarOptionKeys.View, "fourDays");
```

::: warning
`Duration` を全体に設定すると（`SetOption` や `o.Duration = ...`）、組み込みのビューも含めて、すべてのビューの期間が変わります。ビュー別に設定してください。
:::

ツールバーのボタンまで含めた独自のビューの例は、[独自のビュー](../examples/custom-view.md) にあります。

## DateIncrement

ツールバーの前後ボタンと、`Next()`、`Prev()` で動く長さです。

- **型**: `CalendarDuration?`
- **既定値**: `null`（ビューの [`Duration`](#duration) と同じ。月表示なら 1 か月ずつ動きます）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `dateIncrement`

表示している期間より短く動かしたいときに使います。たとえば、週表示を 1 日ずつ動かす場合です。

```csharp
// 週表示を 1 日ずつ動かす
engine.SetOption(CalendarOptionKeys.DateIncrement, CalendarDuration.FromDays(1));
```

## FirstDay

週の最初の曜日です。月表示の列の並びと、週表示が何曜日から始まるかが決まります。

- **型**: `DayOfWeek`
- **既定値**: `DayOfWeek.Sunday`
- **コントロールのプロパティ**: Avalonia `FirstDay`、WinForms `FirstDay`、WPF `FirstDay`
- **EventCalendar（JavaScript）での名前**: `firstDay`

週の最初の曜日は、[`Culture`](locale-formats.md#culture) からは決まりません。変えるまでは日曜です。

[`WeekNumbers`](day-grid.md#weeknumbers) を使うときは、週番号の数え方もこのオプションで決まります。

```csharp
calendar.FirstDay = DayOfWeek.Monday;
```

```csharp
engine.SetOption(CalendarOptionKeys.FirstDay, DayOfWeek.Monday);
```

## HiddenDays

表示しない曜日です。

- **型**: `IReadOnlyList<DayOfWeek>`
- **既定値**: 空（すべての曜日を表示）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `hiddenDays`

隠した曜日の列がなくなり、`Next()` / `Prev()` もその曜日を飛ばします。同じ曜日を 2 回書いても 1 回として扱われます。`null` は空の一覧と同じです。

```csharp
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

## HighlightedDates

背景を強調して表示する日付です。祝日などに使えます。

- **型**: `IReadOnlyList<DateTime>`
- **既定値**: 空
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `highlightedDates`

それぞれの値の時刻は切り捨てられます。`null` は空の一覧と同じです。色は、テーマの `HighlightBackground` です（[テーマと見た目](../more/theming.md)）。

```csharp
engine.SetOption(CalendarOptionKeys.HighlightedDates, new[]
{
    new DateTime(2026, 12, 24),
    new DateTime(2026, 12, 25),
});
```

例の [日付の強調](../examples/highlighted-dates.md) も見てください。

## ValidRange

利用者が移動と操作をできる日付の範囲です。

- **型**: `ValidRange`（開始と終了。どちらも `DateTime?`）
- **既定値**: `ValidRange.Unbounded`（制限なし）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `validRange`

値は `new ValidRange(開始, 終了)` で作ります。どちらかを `null` にすると、その側は制限なしです。開始と終了の時刻は切り捨てられます。**終了の日そのものは、範囲に含まれます。**

範囲を設定すると、次のようになります。

- 範囲の外の日は、無効の表示になります。クリック・選択・ドラッグの対象になりません。
- 移動先に表示される日がすべて範囲の外になるとき、ツールバーの前後ボタンと今日ボタンは押せなくなります。
- コードから呼んだ `Next()`、`Prev()`、`GotoDate()` は **制限されません**。必要なら、呼ぶ側で日付を確かめてください。

```csharp
// 2026 年の中だけ（終了の日は範囲に含まれる）
engine.SetOption(CalendarOptionKeys.ValidRange,
    new ValidRange(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)));

// 今日から先。上限なし
engine.SetOption(CalendarOptionKeys.ValidRange, new ValidRange(DateTime.Today, null));

// 制限をなくす
engine.ResetOption(CalendarOptionKeys.ValidRange);
```

例の [移動できる範囲](../examples/valid-range.md) も見てください。
