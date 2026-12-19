# ビュー

ビューは、カレンダーの表示の種類です（月の表、週の時間割、イベントのリストなど）。このページでは、今どのビューで
どの日付を表示しているかを表す `CalendarView` と、組み込みのビューの名前の一覧を説明します。

## CalendarView

`CalendarView`（名前空間 `CalendarUI`）は、ある時点でカレンダーが表示している内容を写したものです。次の場所で受け取ります。

- `calendar.Engine.View`（いつでも読めます）
- すべての通知の引数の `e.View`（`DatesSet`、`DateClick`、`EventClick`、`EventDrop`、`Select` など）
- 関数を受け取るオプションの引数（`EventContent`、`EventFilter`、`ResourceLabelContent`、`NoEventsClick`）

| プロパティ | 型 | 内容 |
|---|---|---|
| `Type` | `string` | ビューの名前。`dayGridMonth`、`timeGridWeek` など、または自分で定義したビューの名前 |
| `Title` | `string` | ツールバーに表示されるタイトル（「2026年12月」など）。ビューの期間をオプション `TitleFormat` で書式にかけたものです |
| `CurrentStart` | `DateTime` | ビューの期間の始まり。月のビューなら、その月の 1 日 |
| `CurrentEnd` | `DateTime` | その期間の終わり（この日は含みません）。月のビューなら、翌月の 1 日 |
| `ActiveStart` | `DateTime` | 実際に表示している最初の日。`CurrentStart` より前のことがあります（月のビューは週単位で表示するため） |
| `ActiveEnd` | `DateTime` | 表示している範囲の終わり（この日は含みません） |

日時は壁時計時刻（`Kind=Unspecified`）の 0 時で、タイムゾーンの変換はしません。終わりはどれも「その日を含まない」終わりで、
最後の日の翌日です。

```csharp
CalendarView view = calendar.Engine.View;
Debug.WriteLine(view.Type);                                      // "dayGridMonth"
Debug.WriteLine(view.Title);                                     // "2026年12月"
Debug.WriteLine(view.CurrentStart + " - " + view.CurrentEnd);    // 12 月 1 日 - 1 月 1 日
Debug.WriteLine(view.ActiveStart + " - " + view.ActiveEnd);      // 11 月 29 日 - 1 月 3 日（日曜始まりの場合）
```

`CalendarView` は変わりません。利用者が別の日付へ移動したり、ビューを切り替えたりすると、`Engine.View` は新しい
オブジェクトを返します。前に取っておいたものは、古い状態のままです。`Engine.View` を読み直すか、通知の引数のものを
使ってください。

### ビューの期間と表示している範囲

| ビュー | ビューの期間（Current） | 表示している範囲（Active） |
|---|---|---|
| `dayGridMonth` | その月 | その月を含む週の全体 |
| 週のビュー | その週 | 同じ |
| 日のビュー | その日 | 同じ |
| `SlotMaxTime` が 24 時間を超える時間グリッドとタイムライン | その日・その週 | 最後の日の翌朝まで延びます |

`DatesSet` の `e.Start` と `e.End` は、表示している範囲です。イベントソースも、表示している範囲について呼ばれます。

### タイトルを自分で表示する

ツールバーを隠して自分で作るときは、タイトルをビューから取ります。

::: code-group

```csharp [Avalonia]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleText.Text = e.View.Title;   // titleText は自分の TextBlock
```

```csharp [WinForms]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleLabel.Text = e.View.Title;   // titleLabel は自分の Label
```

```csharp [WPF]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleText.Text = e.View.Title;   // titleText は自分の TextBlock
```

:::

`DatesSet` は、表示している範囲が変わったときだけ通知されます。同じ日付を表示する 2 つのビュー（`timeGridWeek` と
`listWeek` など）を切り替えても通知されません。既定の書式では、こうしたビューのタイトルは同じです。

## 組み込みのビュー

コントロールの `View` プロパティに名前を設定します。名前は大文字・小文字を区別します。`BuiltInViews` に同じ名前の定数が
あるので、`"dayGridMonth"` は `BuiltInViews.DayGridMonth` と書けます。何も設定しないときのビューは `dayGridMonth` です。

| 名前 | `BuiltInViews` の定数 | 表示 | 期間 | 対応バージョン |
|---|---|---|---|---|
| `dayGridMonth` | `DayGridMonth` | 月を、日のマスの表で表示（週単位） | 1 か月 | v1.0 |
| `dayGridWeek` | `DayGridWeek` | 1 週間を、日のマス 1 行で表示 | 1 週間 | v1.0 |
| `dayGridDay` | `DayGridDay` | 1 日を、マス 1 つで表示 | 1 日 | v1.0 |
| `timeGridWeek` | `TimeGridWeek` | 1 週間を、1 日 1 列・時刻が縦に進む時間割で表示 | 1 週間 | v1.0 |
| `timeGridDay` | `TimeGridDay` | 1 日を、時刻が縦に進む 1 列で表示 | 1 日 | v1.0 |
| `listDay` | `ListDay` | 1 日のイベントのリスト | 1 日 | v1.0 |
| `listWeek` | `ListWeek` | 1 週間のイベントを、日ごとの見出しの下に並べたリスト | 1 週間 | v1.0 |
| `listMonth` | `ListMonth` | 1 か月のイベントのリスト | 1 か月 | v1.0 |
| `listYear` | `ListYear` | 1 年のイベントのリスト | 1 年 | v1.0 |
| `timelineDay` | `TimelineDay` | 1 日の時間枠を、左から右へ並べたタイムライン | 1 日 | v1.4 |
| `timelineWeek` | `TimelineWeek` | 1 週間の時間枠を、左から右へ並べたタイムライン | 1 週間 | v1.4 |
| `timelineMonth` | `TimelineMonth` | 1 か月を、1 日 1 列で左から右へ並べたタイムライン | 1 か月 | v1.4 |
| `timelineYear` | `TimelineYear` | 1 年を、1 日 1 列で並べたタイムライン（月の段が付きます） | 1 年 | v1.4 |
| `resourceTimeGridDay` | `ResourceTimeGridDay` | `timeGridDay` を、リソースごとの列に分けたもの | 1 日 | v1.4 |
| `resourceTimeGridWeek` | `ResourceTimeGridWeek` | `timeGridWeek` を、リソースごとの列に分けたもの | 1 週間 | v1.4 |
| `resourceTimelineDay` | `ResourceTimelineDay` | `timelineDay` を、リソースごとの行に分けたもの | 1 日 | v1.4 |
| `resourceTimelineWeek` | `ResourceTimelineWeek` | `timelineWeek` を、リソースごとの行に分けたもの | 1 週間 | v1.4 |
| `resourceTimelineMonth` | `ResourceTimelineMonth` | `timelineMonth` を、リソースごとの行に分けたもの | 1 か月 | v1.4 |
| `resourceTimelineYear` | `ResourceTimelineYear` | `timelineYear` を、リソースごとの行に分けたもの | 1 年 | v1.4 |

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
```

Avalonia と WPF では、XAML でも設定できます。

```xml
<cal:EventCalendar View="timeGridWeek" />
```

- 組み込みでも自分で定義したものでもない名前を設定すると、`InvalidOperationException`（「Unknown view」）になります。
- `BuiltInViews.Names` で、組み込みのビューの名前をすべて取り出せます。
- ビューのボタンの既定の文字は、期間の名前（「日」「週」「月」「年」）です。期間が同じビューは同じ文字になるので、
  オプション `ButtonText` で名前を付けてください。

## 自分で定義するビュー

新しい名前で、自分のビューを定義できます。組み込みのビューを元にして、期間やオプションを変えたものです。このとき、
`CalendarView.Type` は自分で付けた名前になります。

```csharp
calendar.Engine.SetOptions(o =>
{
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;            // 元にする組み込みのビュー
    fourDays.Duration = CalendarDuration.FromDays(4);    // 4 日分を表示
    o.ButtonText = new Dictionary<string, string> { ["fourDays"] = "4 日" };
    o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays");
});
calendar.View = "fourDays";
```

`View` にその名前を設定するのは、ビューを定義した後にしてください。詳しくは [独自のビュー](../examples/custom-view.md) に
あります。

## 関連ページ

- [チュートリアル: ビューとツールバー](../tutorial/02-views.md)
- [オプション: ビューとツールバー](../options/view-toolbar.md)
- 例: [月ビュー](../examples/month-view.md)、[週ビュー](../examples/week-view.md)、[日ビュー](../examples/day-view.md)、
  [リスト ビュー](../examples/list-view.md)、[タイムライン](../examples/timeline.md)
- [通知](notifications.md): `DatesSet`
- [時間の長さ](duration-object.md) と [日付の書式](date-format-object.md)
