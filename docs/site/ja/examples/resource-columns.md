# リソースの列

v1.4 から使えます。時間グリッドを、リソース（会議室、担当者、設備など）ごとの列に分けて表示する例です。「この時間帯に、誰が・何がふさがっているか」を見たいときに使います。

![リソースごとに 1 列の表示](/images/ja/resource-columns.png)

## コード

リソースとイベントを用意します。イベントは、属するリソースを `ResourceIds` に書きます。ここは 3 つの UI で同じです。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "会議室 B", EventBackgroundColor = "#00B894" },
    new ResourceInput { Id = "c", Title = "会議室 C" },
};

var events = new[]
{
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    new EventInput
    {
        Id = "all-hands", Title = "全体会議",       // 2 つの会議室に表示される
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ResourceIds = new object[] { "a", "b" },
    },
};

calendar.View = BuiltInViews.ResourceTimeGridWeek;
calendar.DatesAboveResources = true;     // 日付を上、リソースを下に
calendar.GotoDate(new DateTime(2026, 12, 10));
```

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

## しくみ

- [`CalendarResources`](../options/resources.md#resources) がリソースの一覧です（オプションの名前は `Resources` です。Avalonia と WPF のコントロールには `Resources` プロパティが元からあるので、コントロールのプロパティは別の名前になっています）。[`ResourceInput`](../reference/resource-object.md) には `Id` が必要です。`Title` が見出しに表示されます。
- [`EventInput`](../reference/event-object.md) の `ResourceIds` に、イベントが属するリソースを並べます。複数書いたイベントは、それぞれの列に表示されます。
- ビュー `resourceTimeGridDay` と `resourceTimeGridWeek`（[`View`](../options/view-toolbar.md#view)）は、リソースごとに 1 列を表示します。日ビューの見出しは、リソース名の 1 段です。
- [`DatesAboveResources`](../options/resources.md#datesaboveresources) で、週ビューの列の並びが決まります。

  | 値 | 見出しの上の段 | 見出しの下の段 | 列の並び |
  |---|---|---|---|
  | `false`（既定） | リソース | 日付 | 会議室 A の日～土、会議室 B の日～土、… |
  | `true` | 日付 | リソース | 日曜の A・B・C、月曜の A・B・C、… |

## 補足

- `ResourceIds` のないイベントと、登録されていない `Id` だけを持つイベントは、リソースのビューには表示されません。ほかのビューには表示されます。
- 入れ子のリソース（`Children`）は、このビューでは親も子も区別なく、すべてが列になります。
- 時間グリッドの時間に関するオプション（[`SlotDuration`](../options/time-grid.md#slotduration)、[`SlotMinTime`](../options/time-grid.md#slotmintime) など）は、ここでも同じように効きます。
- ツールバーのビューのボタンの文字は、内蔵の文言ではビューの期間の名前（「日」「週」）なので、普通のビューと見分けが付きません。[`ButtonText`](../options/view-toolbar.md#buttontext) で名前を付けます（`using System.Collections.Generic;` が必要です）。

  ```csharp
  calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title",
      "timeGridWeek resourceTimeGridDay,resourceTimeGridWeek");
  calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
  {
      [BuiltInViews.ResourceTimeGridDay] = "会議室",
      [BuiltInViews.ResourceTimeGridWeek] = "会議室（週）",
  });
  ```

## 関連ページ

- [チュートリアル 7: リソース](../tutorial/07-resources.md)
- [リソース タイムライン](./resource-timeline.md)
- [リソース間のドラッグ](./drag-between-resources.md)
- [リソースのオプション](../options/resources.md)
