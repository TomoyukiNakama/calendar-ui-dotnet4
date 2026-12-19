# イベント

カレンダーにイベントを渡すオプション（一覧で渡す方法と、表示する期間の分を読み込むイベントソース）と、どのイベントを、どの順で、どの色で、どんな文字で表示するかを決めるオプションです。

「イベント」は、常にカレンダーの予定のことです（渡すときは `EventInput`、受け取るときは `CalendarEvent`。[イベント](../reference/event-object.md)）。コントロールの .NET のイベントは、このドキュメントでは「通知」と呼びます。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`Events`](#events) | 空 | 表示するイベント |
| [`EventSources`](#eventsources) | 空 | 表示する期間のイベントを読み込むイベントソース |
| [`LazyFetching`](#lazyfetching) | `true` | 読み込み済みの範囲を読み込み直さない |
| [`EventFilter`](#eventfilter) | `null`（全部表示） | イベントを隠す関数 |
| [`EventOrder`](#eventorder) | `null`（始まりの早い順） | イベントの並び順 |
| [`EventColor`](#eventcolor) | `null`（テーマの色） | イベントの既定の色 |
| [`EventBackgroundColor`](#eventbackgroundcolor) | `null` | イベントの既定の背景色 |
| [`EventTextColor`](#eventtextcolor) | `null`（テーマの色） | イベントの既定の文字色 |
| [`EventContent`](#eventcontent) | `null` | イベントに表示する文字を返す関数 |
| [`DisplayEventEnd`](#displayeventend) | ビューによる | イベントの終わりの時刻を表示するかどうか |

## Events

カレンダーが表示するイベントです。

- **型**: `IReadOnlyList<EventInput>`
- **既定値**: 空
- **コントロールのプロパティ**: Avalonia `Events`、WinForms `CalendarEvents`、WPF `Events`（型は `IEnumerable<EventInput>`）
- **EventCalendar（JavaScript）での名前**: `events`

WinForms だけ名前が違うのは、WinForms のコントロールには `Events` というメンバーが元からあるためです。

::: code-group

```csharp [Avalonia]
calendar.Events = events;
```

```csharp [WinForms]
calendar.CalendarEvents = events;
```

```csharp [WPF]
calendar.Events = events;
```

:::

- 配列や `List<EventInput>` を渡すと、代入した時点の内容が表示されます。後から一覧に追加しても表示は変わりません。新しい一覧を代入し直してください。
- `ObservableCollection<EventInput>` を渡すと、コントロールはコレクションに追従します。追加・削除・置き換えが表示に反映されます。すでに入っている `EventInput` のプロパティを書き換えても反映されないので、要素を置き換えてください。
- `Start` のない `EventInput` は無視されます。
- [`EventSources`](#eventsources) が空でない間は、このオプションは使われません。
- `null` は空の一覧と同じです。

ふつうはコントロールのプロパティを使います。`Engine` しか持っていないコードからは、ほかのオプションと同じように、一覧を丸ごと設定します。

```csharp
engine.SetOption(CalendarOptionKeys.Events, new[]
{
    new EventInput
    {
        Id = "1", Title = "会議",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
});
```

イベントを 1 件ずつ追加・変更・削除するには、`AddEvent`、`UpdateEvent`、`RemoveEventById` を使います（[メソッド](../reference/methods.md)）。一覧とこれらのメソッドの関係は、チュートリアルの [データと同期する](../tutorial/05-data.md) で説明しています。

## EventSources

カレンダーが表示する期間のイベントを読み込む、イベントソースの一覧です。表示する期間が変わるたびに、カレンダーが呼び出します。

- **型**: `IReadOnlyList<IEventSource>`
- **既定値**: 空
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventSources`

イベントソースは、関数から作る `DelegateEventSource` か、`IEventSource` を実装した自分のクラスです（メソッドは `FetchAsync` の 1 つだけ）。関数は、読み込む範囲の入った `FetchInfo` を受け取ります。`Start` 以上、`End` 未満が範囲です。

```csharp
engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    new DelegateEventSource(info => new[]
    {
        // info.Start 以上、info.End 未満が読み込む範囲
        new EventInput { Id = "first", Title = "表示範囲の最初の日", Start = info.Start, AllDay = true },
    }),
});
```

- イベントソースが 1 つでもある間は、[`Events`](#events)（コントロールの `Events` / `CalendarEvents` プロパティ）は使われません。
- 最初の読み込みは、コントロールが画面に表示されたときに始まります。範囲は実際に表示している範囲で、月表示では前後の月の日も含みます。
- すべてのイベントソースの結果を合わせて表示します。1 つが例外を投げても、ほかの結果は表示されます。例外は `Engine.EventSourceFailed` で受け取れます。
- 読み込みの開始と終了は `Engine.Loading` で分かります。
- 関数は UI スレッドから呼ばれます。時間のかかる処理には、`DelegateEventSource` の非同期の形（`FetchInfo` と `CancellationToken` を受け取り `Task` を返す関数）を使ってください。
- 読み込むと、カレンダーが持っているイベントは読み込んだ結果に入れ替わります。`AddEvent` やドラッグで加えた変更は次の読み込みで消えるので、通知の中で自分のデータに保存してください。
- オプションを設定し直すと、読み込み直します。今の範囲を読み込み直すには `await engine.RefetchEventsAsync()` を呼びます。
- `null` は空の一覧と同じです。

非同期の読み込みを最初から最後まで扱った例は、チュートリアルの [必要な分だけ読み込む](../tutorial/06-loading.md) と、例の [イベントソース](../examples/event-sources.md) にあります。

## LazyFetching

新しく表示する範囲が、すでに読み込んだ範囲に収まっているときに、イベントソースの呼び出しを省くかどうかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `lazyFetching`

`true` のときは、月表示から、その月の中の週表示へ切り替えても読み込み直しません。`false` にすると、表示する範囲が変わるたびにイベントソースを呼びます（範囲が同じなら、ほかのオプションを変えても読み込み直しません）。

このオプションは、[`EventSources`](#eventsources) を使っているときだけ意味があります。

```csharp
engine.SetOption(CalendarOptionKeys.LazyFetching, false);
```

## EventFilter

イベントごとに呼ばれ、`false` を返したイベントを隠す関数です。

- **型**: `Func<EventFilterInfo, bool>`
- **既定値**: `null`（すべてのイベントを表示）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventFilter`

| `EventFilterInfo` のプロパティ | 内容 |
|---|---|
| `Event` | 残す（`true`）か隠す（`false`）かを決めるイベント |
| `Index` | `Events` の中での、そのイベントの位置 |
| `Events` | 絞り込む前の、カレンダーのすべてのイベント |
| `View` | 今のビュー |

- 隠したイベントも、カレンダーの中には残っています。`GetEvents()` は隠したイベントも返します。
- 関数の外の条件（検索語、チェック ボックスなど）が変わったときは、オプションを設定し直すと表示が更新されます。

```csharp
// タイトルが空のイベントを隠す
engine.SetOption(CalendarOptionKeys.EventFilter, info => info.Event.Title.Length > 0);
```

例の [イベントの絞り込みと並び順](../examples/event-filter.md) も見てください。

## EventOrder

イベントの並び順を決める比較です。

- **型**: `Comparison<CalendarEvent>`
- **既定値**: `null`（始まりの早い順。始まりが同じなら終日イベントが先）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventOrder`

```csharp
// タイトル順に並べる
engine.SetOption(CalendarOptionKeys.EventOrder,
    (a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCulture));
```

## EventColor

イベントの既定の色です。自分の色を持たないすべてのイベントの背景色になります。

- **型**: `string`（色の文字列。`"#RRGGBB"` か、`"red"` のような名前）
- **既定値**: `null`（テーマの `EventBackground`）
- **コントロールのプロパティ**: Avalonia `EventColor`（`string`）、WinForms `EventColor`（`System.Drawing.Color`）、WPF `EventColor`（`string`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `eventColor`

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";
calendar.EventTextColor = "white";
calendar.EventColor = null;              // テーマの色に戻す
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);
calendar.EventTextColor = Color.White;
calendar.EventColor = Color.Empty;       // テーマの色に戻す
```

```csharp [WPF]
calendar.EventColor = "#00897B";
calendar.EventTextColor = "white";
calendar.EventColor = null;              // テーマの色に戻す
```

:::

オプションそのものは、どの UI でも文字列です。

```csharp
engine.SetOption(CalendarOptionKeys.EventColor, "#00897B");
engine.SetOption(CalendarOptionKeys.EventTextColor, "white");
engine.SetOption(CalendarOptionKeys.EventColor, null);   // テーマの色に戻す
```

- Avalonia と WPF では、`null` か空文字で色の指定を取り消します。WinForms では `Color.Empty` です。`Color` の透明度（アルファ）は使われません。
- 色として読み取れない文字列は、「指定なし」として扱われます。

イベントの背景色は、次のうち最初に設定されているものになります。

1. イベントの `BackgroundColor`（または `Color`）
2. イベントが属するリソースの `EventBackgroundColor`（v1.4 から）
3. オプション [`EventBackgroundColor`](#eventbackgroundcolor)
4. オプション `EventColor`
5. テーマの `EventBackground`

例の [イベントの色](../examples/event-colors.md) と、[テーマと見た目](../more/theming.md) も見てください。

## EventBackgroundColor

イベントの既定の背景色です。[`EventColor`](#eventcolor) と同じ意味で、両方を設定したときはこちらが使われます。

- **型**: `string`（色の文字列）
- **既定値**: `null`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventBackgroundColor`

```csharp
engine.SetOption(CalendarOptionKeys.EventBackgroundColor, "#00897B");
```

## EventTextColor

イベントの既定の文字色です。自分の文字色を持たないすべてのイベントの文字色になります。

- **型**: `string`（色の文字列）
- **既定値**: `null`（テーマの `EventText`）
- **コントロールのプロパティ**: Avalonia `EventTextColor`（`string`）、WinForms `EventTextColor`（`System.Drawing.Color`）、WPF `EventTextColor`（`string`）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `eventTextColor`

イベントの文字色は、次のうち最初に設定されているものになります。イベントの `TextColor`、属するリソースの `EventTextColor`（v1.4 から）、このオプション、テーマの `EventText` の順です。

[`EventColor`](#eventcolor) の例で、このオプションも設定しています。

## EventContent

イベントに表示する文字を返す関数です。返した文字が、時刻とタイトルの代わりに表示されます。色や形はそのままです。

- **型**: `Func<EventContentInfo, string>`
- **既定値**: `null`（時刻とタイトル）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `eventContent`

| `EventContentInfo` のプロパティ | 内容 |
|---|---|
| `Event` | 表示するイベント |
| `TimeText` | [`EventTimeFormat`](locale-formats.md#eventtimeformat) で書式にかけた時刻。終日イベントでは空文字 |
| `View` | 今のビュー。`View.Type` を見れば、ビューごとに違う文字を返せます |

- `null` を返したイベントは、既定の表示のままです。
- すべてのビューで使われます。リストも含みます。
- 文字を返すと、時刻は別には表示されません。必要なら `info.TimeText` を自分の文字に入れてください。
- 返せるのは文字だけです。イベントの描き方そのものを変えるには、コントロールの `CustomDrawEvent` 通知を使います（[テーマと見た目](../more/theming.md)）。

```csharp
engine.SetOption(CalendarOptionKeys.EventContent, info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? $"{info.TimeText} {info.Event.Title} @{info.Event.ExtendedProps["room"]}"
        : null);   // null: 既定の表示（時刻とタイトル）
```

例の [イベントの表示を変える](../examples/custom-event-content.md) も見てください。

## DisplayEventEnd

イベントの時刻に、終わりの時刻も表示するかどうかです（「10:00」ではなく「10:00～11:30」）。

- **型**: `bool`
- **既定値**: ビューで決まります（下の表）。決めていないビューでは `true`
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `displayEventEnd`

| ビュー | 既定値 |
|---|---|
| 時間グリッド（`timeGridWeek`、`timeGridDay`、`resourceTimeGridWeek`、`resourceTimeGridDay`）とリスト | `true` |
| 日グリッド（`dayGridMonth`、`dayGridWeek`、`dayGridDay`）と、すべてのタイムライン（`timeline...`、`resourceTimeline...`） | `false` |

全体に設定すると、すべてのビューで変わります。1 つのビューだけ変えるには、ビュー別に設定します。

```csharp
// 月表示だけ、終わりの時刻も表示する
engine.SetOptions(o =>
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DisplayEventEnd, true));
```
