# イベントの色

イベントに色を付ける 3 つの方法を示します。イベント自身に付ける方法、イベントが属するリソースから付ける方法、すべてのイベントの既定の色として付ける方法です。分類・会議室・担当者などを色で見分けたいときに使います。

![色の違うイベント](/images/ja/week-view.png)

## コード

イベントとリソースを 1 つ用意します。ここは 3 つの UI で同じです。

```csharp
// 自分のイベントに色を付けるリソース（v1.4 から）
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
};

var events = new[]
{
    // 1. イベントが自分の色を持っている
    new EventInput
    {
        Id = "1", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 8, 10, 0, 0), End = new DateTime(2026, 12, 8, 11, 30, 0),
        Color = "#6C5CE7", TextColor = "#FFFFFF",
    },
    // 2. 自分の色がない: リソースの色になる
    new EventInput
    {
        Id = "2", Title = "面接",
        Start = new DateTime(2026, 12, 9, 13, 0, 0), End = new DateTime(2026, 12, 9, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    // 3. 色もリソースもない: 既定の色になる
    new EventInput
    {
        Id = "3", Title = "昼食",
        Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

イベントを渡して、既定の色を設定します。イベントのプロパティの名前と、色のプロパティの型が UI によって違います。

::: code-group

```csharp [Avalonia]
calendar.Events = events;
calendar.EventColor = "#00897B";       // 既定の背景色（色の文字列）
calendar.EventTextColor = "white";     // 既定の文字色
```

```csharp [WinForms]
calendar.CalendarEvents = events;
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);   // System.Drawing.Color
calendar.EventTextColor = Color.White;
```

```csharp [WPF]
calendar.Events = events;
calendar.EventColor = "#00897B";       // 既定の背景色（色の文字列）
calendar.EventTextColor = "white";     // 既定の文字色
```

:::

「設計レビュー」は紫、「面接」は青、「昼食」は青緑で表示されます。

## しくみ

- [`EventInput`](../reference/event-object.md) の `Color` と `TextColor` は、そのイベントだけの色です。`BackgroundColor` は `Color` と同じ意味で、両方あるときは `BackgroundColor` が使われます。
- [`ResourceInput`](../reference/resource-object.md) の `EventBackgroundColor` と `EventTextColor` は、そのリソースのイベントのうち、自分の色を持たないものの色です。
- [`EventColor`](../options/events.md#eventcolor) と [`EventTextColor`](../options/events.md#eventtextcolor) は、残りのすべてのイベントの色です。
- 色は `"#RRGGBB"` の形か、`"red"` のような色の名前で書きます。読み取れない文字列は無視され、テーマの色で表示されます。

### 色が決まる順序

イベントの背景色は、次のうち最初に設定されているものになります。文字色も同じ順です（`EventColor` に当たる文字色のオプションはありません）。

1. イベントの `BackgroundColor`（または `Color`）
2. イベントが属するリソースの `EventBackgroundColor`
3. オプション [`EventBackgroundColor`](../options/events.md#eventbackgroundcolor)
4. オプション `EventColor`
5. テーマの `EventBackground`

## 補足

- 既定の色を取り消すには、Avalonia と WPF では `EventColor` に `null` か空の文字列を、WinForms では `Color.Empty` を設定します。WinForms の `Color` の透明度（アルファ）は使われません。
- オプション `EventBackgroundColor` は、コントロールのプロパティにはありません。どの UI でも、エンジンから文字列で設定します: `calendar.Engine.SetOptions(o => o.EventBackgroundColor = "#00897B");`
- リソースのビューでは、複数のリソースに属するイベントは、表示している列・行のリソースの色になります。それ以外のビューでは、属するリソースのうち、リソースの一覧で最初にあるものの色になります。子のリソースは、親の色を引き継ぎません。
- 何も設定していないときの色を変えるには、テーマを変えます: `calendar.CalendarTheme = CalendarTheme.Light.WithEventBackground("#2E7D32").WithEventText("#FFFFFF");`（`With...` メソッドは 1.4.0 より後の版にあります）。

## 関連ページ

- [背景イベント](./background-events.md)
- [ダーク テーマと独自のテーマ](./dark-theme.md)
- [リソースの列](./resource-columns.md)
- [テーマと見た目](../more/theming.md)
