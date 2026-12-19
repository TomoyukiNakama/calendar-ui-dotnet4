# 07. テーマ・日付書式・ロケール

参照: `packages/core/src/styles/theme.css`, `docs/.../theming.md`, 各 `*Format` オプション

## 1. テーマトークン

両 UI 共通の `CalendarTheme`（Core に定義、色は `#AARRGGBB` 文字列、寸法は DIP）。Avalonia はこれをリソースに展開、WinForms は直接参照。
参照 CSS の oklch 値を sRGB に変換した値を既定とする（`CalendarTheme.Light` / `CalendarTheme.Dark`、P2 で確定。色は `#RRGGBB`）。

| トークン | 参照 CSS 変数 | Light（目安） | Dark（目安） |
|---|---|---|---|
| Background | --ec-bg-color | #FFFFFF | #171717 |
| Border | --ec-border-color (color-300) | #D4D4D4 | #404040 |
| ButtonBackground / ButtonActiveBackground | --ec-button-*-bg-color | #FFFFFF / #E5E5E5 | #171717 / #262626 |
| TodayBackground | --ec-today-bg-color | #FEFCE8 | #262626 |
| HighlightBackground | --ec-highlight-color | #ECFEFF | #053345 |
| EventBackground | --ec-event-bg-color | #51A2FF | 同左 |
| EventText | --ec-event-text-color | #FFFFFF | #FFFFFF |
| BgEventColor / BgEventOpacity | --ec-bg-event-* | color-300 / 0.3 | color-300 / 0.5 |
| NowIndicator | --ec-now-indicator-color | #FB2C36 | 同左 |
| OtherMonthOpacity | days.css（他月の日付） | 0.3 | 0.3 |
| PopupBackground | --ec-popup-bg-color | = Background | = Background |

適用: Avalonia は `EventCalendar.CalendarTheme`、WinForms は `EventCalendarControl.CalendarTheme`。どちらもビュー・ツールバー・ポップアップ
すべてに反映される（v1.0 で確認）。独自テーマは `CalendarTheme.Light.WithEventBackground("#...")` のように作る
（プロパティごとに `WithXxx` メソッドがある。プロパティは init 専用で、.NET Framework の既定の C# 7.3 では
`with` 式も初期化子も使えないため。C# 9 以降は `with { EventBackground = "#..." }` でもよい）。

寸法トークン: `EventHeight`(dayGrid の 1 イベント行), `EventCornerRadius`, `EventColumnGap`(=.375rem → 6), `SlotHeight` 既定 24,
`ToolbarHeight`, `DayHeaderHeight`, `TimeAxisWidth`, `MinTimedEventHeight`。

イベント色の優先順: `event.BackgroundColor` → `EventBackgroundColor ?? EventColor` → テーマ `EventBackground`（文字色も同様）。

## 2. 日付書式

`DateFormat` 型で表す:
- `.NET 書式文字列`（例 `"M/d (ddd)"`）、または
- `Func<DateTime, string>`、または
- 範囲書式用 `Func<DateTime, DateTime, string>`（titleFormat, eventTimeFormat）

参照の Intl 既定値を次のとおり既定化する（カルチャ依存部分は CultureInfo の `DateTimeFormat` から組み立てる）:

| オプション | Intl 既定 | en-US 例 | ja-JP 例 |
|---|---|---|---|
| titleFormat（週/リスト週） | y, M short, d | `Dec 6 – 12, 2026` | `2026年12月6日～12日` |
| titleFormat（月） | y, M long | `December 2026` | `2026年12月` |
| titleFormat（日） | y, M long, d | `December 10, 2026` | `2026年12月10日` |
| dayHeaderFormat（週） | weekday short, M/d | `Thu, 12/10` | `12/10(木)` |
| dayHeaderFormat（月） | weekday short | `Thu` | `木` |
| dayHeaderFormat（日） | weekday long | `Thursday` | `木曜日` |
| dayCellFormat | day numeric | `10` | `10日` |
| eventTimeFormat / slotLabelFormat | h numeric, mm | `10:00 AM`（範囲 `9:00 – 10:00 AM`） | `10:00`（範囲 `9:00～10:00`） |
| listDayFormat / listDaySideFormat | weekday long / y M long d | `Thursday` / `December 10, 2026` | `木曜日` / `2026年12月10日` |
| dayPopoverFormat | M long d, y | `December 10, 2026` | `2026年12月10日` |

範囲書式（Intl `formatRange` 相当）は `RangeFormatter` を自前実装: 同年なら年を 1 回、同月なら月を 1 回にまとめる。
en-US / ja-JP はゴールデンテストで固定し、その他のカルチャは「start – end」の単純結合にフォールバック。

## 3. ロケール

- `Culture`（`CultureInfo`）既定は `CultureInfo.CurrentCulture`。`FirstDay` は明示指定がなければ `Culture.DateTimeFormat.FirstDayOfWeek` ではなく
  **参照と同じく Sunday**（参照互換を優先）。
- 文言（`ButtonText` 既定、`AllDay`, `NoEvents`, `+N more`, `Close`）は Core の `CalendarTexts` に en / ja の表として内蔵
  （netstandard2.0 でサテライトアセンブリを増やさないため .resx は使わない）。ja 以外のカルチャは en:

| キー | en | ja |
|---|---|---|
| today | Today | 今日 |
| dayGridMonth / listMonth / timelineMonth | Month | 月 |
| timeGridWeek / dayGridWeek / listWeek / timelineWeek / resourceTimeGridWeek | Week | 週 |
| timeGridDay / dayGridDay / listDay / timelineDay / resourceTimeGridDay | Day | 日 |
| listYear / timelineYear | Year | 年 |
| close | Close | 閉じる |
| allDay | All-day | 終日 |
| noEvents | No events | 予定はありません |
| moreLink | +{0} more | 他 {0} 件 |
| expand / collapse | Expand / Collapse | 展開 / 折りたたむ |
