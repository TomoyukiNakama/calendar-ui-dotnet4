# 日グリッド

日グリッドのビュー（`dayGridMonth`、`dayGridWeek`、`dayGridDay`）のオプションです。日グリッドでは 1 日が 1 つのセルで、イベントはセルの中に積まれます。セルに入りきらないイベントの扱い、イベントの間隔、週番号を設定します。ほかのビューにも効くものがあり、それぞれの節に書いてあります。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`DayMaxEvents`](#daymaxevents) | `false` | セルに入る分だけ表示し、残りを「+N more」にまとめる |
| [`MoreLinkContent`](#morelinkcontent) | `null`（内蔵の文言） | 「+N more」の文字 |
| [`EventGap`](#eventgap) | `1` | 積んだイベントの縦の間隔 |
| [`WeekNumbers`](#weeknumbers) | `false` | 週番号を表示する |
| [`WeekNumberContent`](#weeknumbercontent) | `null`（「W」と 2 桁の数字） | 週番号の文字を返す関数 |

セルの日付と日付の見出しの書式は、[`DayCellFormat`](locale-formats.md#daycellformat) と [`DayHeaderFormat`](locale-formats.md#dayheaderformat) で決まります。

## DayMaxEvents

セルの高さに入るイベントだけを表示し、残りを「+N more」のリンクにまとめるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `DayMaxEvents`、WinForms `DayMaxEvents`、WPF `DayMaxEvents`
- **EventCalendar（JavaScript）での名前**: `dayMaxEvents`

- `false` のときは、イベントは隠れません。セルの行がイベントに合わせて高くなり、コントロールより高くなるとビューが縦にスクロールします。
- `true` にすると、行の高さがそろいます。入りきらないイベントは隠れ、セルに「+N more」（日本語では「他 N 件」）が表示されます。押すと、その日のすべてのイベントが小さなポップアップで開きます。
- このオプションは切り替えだけです。イベントの数は指定できません。
- 時間グリッドの終日の段には効きません。終日の段は、イベントに合わせて高くなります。

ポップアップは、コントロールの `OpenPopup(日付)`、`ClosePopup()`、`PopupDate` でコードからも操作できます（[メソッド](../reference/methods.md)）。ポップアップのタイトルの書式は [`DayPopoverFormat`](locale-formats.md#daypopoverformat)、閉じるボタンの文字は [`ButtonText`](view-toolbar.md#buttontext) の `close` です。

```csharp
calendar.DayMaxEvents = true;
```

```csharp
engine.SetOption(CalendarOptionKeys.DayMaxEvents, true);
```

例の [月ビュー](../examples/month-view.md) も見てください。

## MoreLinkContent

隠れているイベントの数から、「+N more」のリンクの文字を返す関数です。

- **型**: `Func<int, string>`
- **既定値**: `null`（内蔵の文言。「+N more」、[`Culture`](locale-formats.md#culture) の言語が日本語なら「他 N 件」）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `moreLinkContent`

リンクが表示されるのは、[`DayMaxEvents`](#daymaxevents) が `true` のときだけです。

```csharp
engine.SetOption(CalendarOptionKeys.MoreLinkContent, count => "ほか " + count + " 件");
```

## EventGap

縦に積んだイベントの間隔です。単位は、96 DPI でのピクセルです。

- **型**: `double`
- **既定値**: `1`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventGap`

日グリッドのほかに、時間グリッドの終日の段と、タイムラインの行の中で積まれたイベントの間にも使われます。

```csharp
engine.SetOption(CalendarOptionKeys.EventGap, 3.0);
```

## WeekNumbers

週番号を表示するかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `WeekNumbers`、WinForms `WeekNumbers`、WPF `WeekNumbers`
- **EventCalendar（JavaScript）での名前**: `weekNumbers`

- 日グリッドでは、週ごとに番号が表示されます。
- タイムライン（v1.4 から）では、見出しに週の段が付きます。表示がちょうど 1 週間のときは付きません。
- 週番号の数え方は [`FirstDay`](date-navigation.md#firstday) で変わります。週が日曜から始まるときは、1 月 1 日を含む週が第 1 週です。それ以外の曜日から始まるときは、ISO 8601 の週番号です。
- 文字は「W」と 2 桁の数字（「W05」）です。[`WeekNumberContent`](#weeknumbercontent) で変えられます。

```csharp
calendar.WeekNumbers = true;
```

```csharp
engine.SetOption(CalendarOptionKeys.WeekNumbers, true);
```

例の [週番号](../examples/week-numbers.md) も見てください。

## WeekNumberContent

週番号と、その週の日付から、表示する文字を返す関数です。

- **型**: `Func<int, DateTime, string>`
- **既定値**: `null`（「W」と 2 桁の番号）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `weekNumberContent`

関数が呼ばれるのは、[`WeekNumbers`](#weeknumbers) が `true` のときだけです。`null` を返した週は、既定の文字になります。

```csharp
engine.SetOption(CalendarOptionKeys.WeekNumberContent, (week, date) => "第 " + week + " 週");
```
