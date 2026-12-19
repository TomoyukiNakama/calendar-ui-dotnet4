# ビューとツールバー

カレンダーが表示するビューと、その上のツールバーに並べるもの（タイトル、移動のボタン、ビューのボタン、独自のボタン）を決めるオプションです。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`View`](#view) | `"dayGridMonth"` | 表示するビュー |
| [`HeaderToolbar`](#headertoolbar) | 左にタイトル、右に `today prev,next` | ツールバーに並べるもの |
| [`ButtonText`](#buttontext) | 空（内蔵の文言） | ツールバーのボタンの文字 |
| [`CustomButtons`](#custombuttons) | 空 | ツールバーに置く独自のボタン |
| [`Icons`](#icons) | 空（内蔵の記号） | 前後ボタンと開閉ボタンの記号 |

## View

表示するビューの名前です。

- **型**: `string`
- **既定値**: `"dayGridMonth"`
- **コントロールのプロパティ**: Avalonia `View`、WinForms `View`、WPF `View`
- **EventCalendar（JavaScript）での名前**: `view`

値は、組み込みのビューの名前か、`Views` で定義したビューの名前です（[`Duration`](date-navigation.md#duration)）。名前は大文字と小文字を区別します。クラス `BuiltInViews` に、組み込みの名前ごとの定数があります（`BuiltInViews.TimeGridWeek` は `"timeGridWeek"`）。

| ビュー | 表示 | 対応バージョン |
|---|---|---|
| `dayGridMonth`、`dayGridWeek`、`dayGridDay` | 1 日が 1 つのセルで、イベントはセルの中に積まれます | v1.0 |
| `timeGridWeek`、`timeGridDay` | 1 日が 1 列で、時刻が縦に進みます | v1.0 |
| `listDay`、`listWeek`、`listMonth`、`listYear` | イベントを、日付の見出しの下にリストで並べます | v1.0 |
| `timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` | 時間が左から右へ進みます | v1.4 |
| `resourceTimeGridDay`、`resourceTimeGridWeek` | リソースごとに列を分けた時間グリッド | v1.4 |
| `resourceTimelineDay`、`resourceTimelineWeek`、`resourceTimelineMonth`、`resourceTimelineYear` | リソースごとに行を分けたタイムライン | v1.4 |

- 組み込みでも定義済みでもない名前を設定すると、`InvalidOperationException` になります。
- 利用者がツールバーのボタンでビューを切り替えたときも、コントロールの `View` プロパティは新しい名前になります。
- ビューを切り替えても、今の [`Date`](date-navigation.md#date) は変わりません。月表示で 12 月を見ているときに週表示へ切り替えると、その日付を含む週が表示されます。
- `View` は、ビュー別には設定できません。

今のビューが表示しているもの（タイトルや日付の範囲）は、`engine.View` で読めます。[ビュー](../reference/view-object.md) を見てください。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp
engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
```

## HeaderToolbar

カレンダーの上のツールバーに並べるものです。

- **型**: `HeaderToolbar`（3 つの文字列 `Start`、`Center`、`End`）
- **既定値**: `HeaderToolbar.Default`（左が `title`、中央はなし、右が `today prev,next`）
- **コントロールのプロパティ**: Avalonia `HeaderToolbar`、WinForms `HeaderToolbar`、WPF `HeaderToolbar`（XAML とデザイナーでは `"左 | 中央 | 右"` の文字列）
- **EventCalendar（JavaScript）での名前**: `headerToolbar`

ツールバーは、左（`Start`）・中央（`Center`）・右（`End`）の 3 つの部分に分かれています。それぞれに、置くものの名前を文字列で書きます。

- **空白**で区切ったものは、離れて並びます。**コンマ**で区切ったものは、つながったボタンのグループになります。`"prev,next today"` は、2 つのボタンのグループと、その隣の今日ボタンです。
- XAML、デザイナー、`HeaderToolbar.Parse` で使う文字列の形は `"左 | 中央 | 右"` です。後ろの部分は省略できます（`"title"` は、左にタイトルだけ）。
- `HeaderToolbar.None` にすると、ツールバーを表示しません。

| 名前 | 内容 |
|---|---|
| `title` | タイトル（表示している期間。「2026年12月」など）。ボタンではなく文字です |
| `prev` / `next` | 前 / 次の期間へ移動するボタン |
| `today` | 今日へ移動するボタン。今日がすでに表示されているときは押せません |
| ビュー名（`dayGridMonth` など） | そのビューに切り替えるボタン。今のビューのボタンは、押された状態で表示されます |
| [`CustomButtons`](#custombuttons) の名前 | 独自のボタン |

どれにも当てはまらない名前は、無視されます。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listWeek");

// 文字列の形から作る
calendar.HeaderToolbar = HeaderToolbar.Parse("prev,next today | title | dayGridMonth,timeGridWeek,listWeek");

// ツールバーを表示しない
calendar.HeaderToolbar = HeaderToolbar.None;
```

```csharp
engine.SetOption(CalendarOptionKeys.HeaderToolbar,
    new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listWeek"));
```

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

:::

ツールバーを使わずに、自分のボタンから操作することもできます。`Next()`、`Prev()`、`GotoToday()` を呼び、`View` を設定します。タイトルの文字は `engine.View.Title` です。

例の [ツールバーのボタン](../examples/toolbar-buttons.md) も見てください。

## ButtonText

ツールバーのボタンの文字を、名前ごとに決めます。

- **型**: `IReadOnlyDictionary<string, string>`
- **既定値**: 空（すべてのボタンが内蔵の文言）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `buttonText`

| キー | 何の文字か | 内蔵の文言（英語 / 日本語） |
|---|---|---|
| `today` | 今日ボタン | Today / 今日 |
| ビュー名（`dayGridMonth`、`timeGridWeek` など） | そのビューに切り替えるボタン | ビューの期間の名前: Day・Week・Month・Year / 日・週・月・年 |
| `prev` / `next` | 前後ボタンのツールチップ | Previous week・Next week など / 前の週・次の週 など（今のビューの期間による） |
| `close` | 「+N more」のポップアップを閉じるボタン | Close / 閉じる |
| `expand` / `collapse` | リソース タイムラインの開閉ボタンのツールチップ（v1.4 から） | Expand・Collapse / 展開・折りたたむ |

- 書かなかった名前は、内蔵の文言のままです。内蔵の文言の言語は [`Culture`](locale-formats.md#culture) で決まります。
- ビューのボタンの内蔵の文言は期間の名前なので、`timeGridWeek`、`listWeek`、`timelineWeek` を並べると、どれも「週」になります。このオプションで名前を付けてください。
- 設定し直すと、辞書は丸ごと置き換わります。変えたい文字は、1 つの辞書にまとめてください。
- `null` は空の辞書と同じです。

```csharp
engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    [BuiltInViews.DayGridMonth] = "月",
    [BuiltInViews.TimeGridWeek] = "週",
    [BuiltInViews.ListWeek] = "リスト",
    ["today"] = "今日へ",
});
```

`Dictionary<string, string>` には `using System.Collections.Generic;` が必要です。

## CustomButtons

ツールバーに置ける独自のボタンです。

- **型**: `IReadOnlyDictionary<string, CustomButton>`
- **既定値**: 空
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `customButtons`

キーが、[`HeaderToolbar`](#headertoolbar) に書く名前になります。ボタンは `new CustomButton(文字, 押されたときの処理, 押された状態で表示するか)` で作ります。2 番目と 3 番目の引数は省略できます。

- ボタンは、`HeaderToolbar` に名前を書いた場所にだけ表示されます。
- 文字や押された状態を後から変えるときは、新しい辞書でオプションを設定し直します。
- ビュー名と同じ名前で登録すると、そのビューのボタンの代わりに独自のボタンが使われます。
- `null` は空の辞書と同じです。

```csharp
engine.SetOptions(o =>
{
    o.CustomButtons = new Dictionary<string, CustomButton>
    {
        ["add"] = new CustomButton("追加", () => Debug.WriteLine("追加ボタンが押されました")),
    };
    o.HeaderToolbar = new HeaderToolbar("prev,next today add", "title", "dayGridMonth,timeGridWeek");
});
```

この例には `using System.Collections.Generic;` と `using System.Diagnostics;` が必要です。

## Icons

前後ボタンと、リソース タイムラインの開閉ボタンに表示する記号です。

- **型**: `IReadOnlyDictionary<string, string>`
- **既定値**: 空（内蔵の記号）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `icons`

| キー | ボタン | 内蔵の記号 |
|---|---|---|
| `prev` / `next` | ツールバーの前後ボタン | `‹` / `›` |
| `expand` / `collapse` | リソース タイムラインで、リソースの子を表示する / 隠すボタン（v1.4 から） | `+` / `−` |

値は文字で、画像ではありません。書かなかったキーは内蔵の記号のままです。`null` は空の辞書と同じです。

```csharp
engine.SetOption(CalendarOptionKeys.Icons, new Dictionary<string, string>
{
    ["prev"] = "◀",
    ["next"] = "▶",
});
```
