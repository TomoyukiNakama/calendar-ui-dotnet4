# 時間の長さ

`CalendarDuration`（名前空間 `CalendarUI`）は、時間の長さを表します。オプションでは 2 つの用途に使われます。
1 つは本当の長さで、スロットの長さ（`SlotDuration`）や前後ボタンで動く長さ（`DateIncrement`）です。もう 1 つは 0 時から数えた
時刻で、表示する最初の時刻（`SlotMinTime`）などです。

.NET の `TimeSpan` とは別にこの型があるのは、`TimeSpan` では「1 か月」や「1 年」を表せないためです。時間と分だけなら、
`TimeSpan` をそのまま使えます（自動で変換されます）。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);            // TimeSpan をそのまま代入できる
    o.SlotMinTime = CalendarDuration.Parse("08:00");      // "hh:mm" または "hh:mm:ss"
    o.SlotMaxTime = CalendarDuration.Parse("26:00");      // 24 時間を超える値（翌日 2:00 まで）
    o.DateIncrement = CalendarDuration.FromDays(1);       // 日・週・月・年は From... で作る
});
```

## 作り方

| 作り方 | できるもの |
|---|---|
| `TimeSpan` を代入、または `CalendarDuration.FromTimeSpan(t)` | 時間（秒単位で保持されます） |
| `CalendarDuration.Parse("hh:mm:ss")` | 時間。`"hh"`、`"hh:mm"` も書けます。時は 24 以上でもかまいません |
| `CalendarDuration.FromSeconds(n)` | 秒。時刻として使うなら、`FromSeconds(6 * 3600)` が 6:00 です |
| `CalendarDuration.FromDays(n)` | 日 |
| `CalendarDuration.FromWeeks(n)` | 週 |
| `CalendarDuration.FromMonths(n)` | 月 |
| `CalendarDuration.FromYears(n)` | 年 |
| `CalendarDuration.Create(years, months, weeks, days, hours, minutes, seconds)` | 組み合わせ。引数はすべて省略できるので、必要なものだけ名前を付けて書きます |
| `CalendarDuration.Zero` | 長さなし |

```csharp
CalendarDuration quarterHour = TimeSpan.FromMinutes(15);            // 暗黙の変換
CalendarDuration eight = CalendarDuration.Parse("08:00");
CalendarDuration twoWeeks = CalendarDuration.FromWeeks(2);
CalendarDuration oneMonth = CalendarDuration.FromMonths(1);
CalendarDuration dayAndHalf = CalendarDuration.Create(days: 1, hours: 12);
```

### TimeSpan から

`TimeSpan` は `CalendarDuration` に暗黙に変換されるので、時間の長さを渡すところにそのまま代入できます。`TimeSpan` の全体が
（日の部分も含めて）秒になり、1 秒未満は切り捨てられます。月と年は `TimeSpan` では書けないので、`FromMonths` と
`FromYears` を使います。

### 文字列から

`CalendarDuration.Parse` は、`hh`、`hh:mm`、`hh:mm:ss` の形を読み取ります。時は 23 までに限られないので、`"24:00"` や
`"36:00:00"` も書けます。形が違う文字列は `FormatException`、`null` は `ArgumentNullException` になります。

### XAML とデザイナーでは

時間のオプションのうち、コントロールのプロパティになっているもの（`SlotDuration`、`SlotMinTime`、`SlotMaxTime`、
`ScrollTime`）は、コントロールでは `CalendarDuration` ではなく `TimeSpan` 型です。XAML とプロパティ グリッドでは、
`TimeSpan` の文字列（`時:分:秒`）で書きます。

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar View="timeGridWeek"
                   SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" ScrollTime="09:00:00" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar View="timeGridWeek"
                   SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" ScrollTime="09:00:00" />
```

:::

```csharp
// コードで同じ設定をする場合（3 つの UI で同じ）
calendar.SlotDuration = TimeSpan.FromMinutes(15);
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.ScrollTime = TimeSpan.FromHours(9);
```

`TimeSpan` の文字列では、時に 24 以上の値を書けません（`"26:00:00"` は使えません）。`SlotMaxTime` を 0 時より後まで
延ばすときは、コードで設定します（`calendar.SlotMaxTime = TimeSpan.FromHours(26);`）。

## プロパティ

時間の長さは、4 つの部分に分けて保持されます。時間と分は秒に、週は日に直されます。

| プロパティ | 型 | 内容 |
|---|---|---|
| `Years` | `int` | 年 |
| `Months` | `int` | 月 |
| `Days` | `int` | 日。週は 1 週 7 日としてここに入ります |
| `Seconds` | `long` | 時間の部分（秒）。時間と分はここに入ります |
| `InWeeks` | `bool` | 週で指定されたものなら `true` |
| `IsZero` | `bool` | すべての部分が 0 なら `true` |

```csharp
CalendarDuration d = CalendarDuration.Create(weeks: 1, hours: 2, minutes: 30);
// d.Days == 7, d.Seconds == 9000, d.InWeeks == true

TimeSpan time = TimeSpan.FromSeconds(d.Seconds);   // 02:30:00
```

`CalendarDuration` は値で、作った後は変えられません。2 つの長さは、すべての部分が同じときに等しくなります。
そのため、`FromDays(7)` と `FromWeeks(1)` は**等しくありません**（`InWeeks` が違います）。`FromDays(1)` と
`FromSeconds(86400)` も同じです。

日付に時間の長さを足すには、`DateMath.AddDuration` を使います。

```csharp
DateTime nextMonth = DateMath.AddDuration(new DateTime(2026, 12, 10), CalendarDuration.FromMonths(1));   // 2027/1/10
```

## 使われる場所

| 場所 | 型 | 備考 |
|---|---|---|
| オプション `SlotDuration`、`SlotMinTime`、`SlotMaxTime`、`ScrollTime` | `CalendarDuration` | 時間。コントロールでは `TimeSpan` 型のプロパティです |
| オプション `SlotLabelInterval`、`SnapDuration`、`DateIncrement` | `CalendarDuration?` | `null` は「自動で決める」の意味です |
| オプション `Duration` と `ViewOptions.Duration` | `CalendarDuration` | ビューが表示する期間。自分のビューを定義するときに使います |
| `EventDrop` / `EventResize` の `Delta`、`StartDelta`、`EndDelta` | `CalendarDuration` | イベントが動いた量 |

知っておくとよい点が 2 つあります。

- **`EventDrop` と `EventResize` の動いた量は、常に `Seconds` に入っています。** 1 日後へ移したイベントは
  `Delta.Seconds == 86400` で、`Delta.Days == 0` です。前へ動かすと負の数になります。`TimeSpan.FromSeconds(e.Delta.Seconds)` で
  変換できます。
- **ビューの `Duration` では、単位によって期間の始まりが決まります。** 週で指定した期間は週の最初の曜日（`FirstDay`）から、
  月で指定した期間は月の 1 日から、年で指定した期間は 1 月 1 日から始まります。日で指定した期間は、基準の日付から始まります。
  そのため、`FromWeeks(2)` と `FromDays(14)` では表示される期間が違います。

`SlotDuration` に 0 以下の値を設定すると、30 分として扱われます。

## 関連ページ

- [オプション](../options/index.md)
- [オプション: 時間グリッド](../options/time-grid.md)
- [通知](notifications.md): `EventDrop`、`EventResize`
- [独自のビュー](../examples/custom-view.md)
