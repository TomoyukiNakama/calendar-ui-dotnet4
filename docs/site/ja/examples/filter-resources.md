# リソースの絞り込み

v1.4 から使えます。リソースを使うカレンダーを見やすくする 2 つのオプションの例です。1 つは、表示中の期間にイベントのないリソースを隠します。もう 1 つは、どのリソースにも属さないイベントを隠します。前者はリソースが多くて予約のあるものが一部だけのときに、後者は割り当てのないイベントを表示したくないときに使います。

## コード

リソースを 3 つ、そのうち 2 つのイベントと、リソースのないイベントを 1 つ用意します。ここは 3 つの UI で同じです。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A" },
    new ResourceInput { Id = "b", Title = "会議室 B" },   // 12 月 10 日にはイベントがない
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
        Id = "training", Title = "研修",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 12, 0, 0),
        ResourceIds = new object[] { "c" },
    },
    // どのリソースにも属さない
    new EventInput
    {
        Id = "note", Title = "仕入先に電話",
        Start = new DateTime(2026, 12, 10, 16, 0, 0), End = new DateTime(2026, 12, 10, 16, 30, 0),
    },
};

calendar.View = BuiltInViews.ResourceTimeGridDay;
calendar.GotoDate(new DateTime(2026, 12, 10));

calendar.FilterResourcesWithEvents = true;   // 会議室 B を隠す: 表示中の期間にイベントがない
calendar.FilterEventsWithResources = true;   // 「仕入先に電話」をすべてのビューで隠す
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

Avalonia（`.axaml`）と WPF（`.xaml`）では、2 つのオプションを XAML の属性でも書けます。書き方はどちらも同じです。

```xml
<cal:EventCalendar View="resourceTimeGridDay"
                   FilterResourcesWithEvents="True" FilterEventsWithResources="True" />
```

## しくみ

- [`FilterResourcesWithEvents`](../options/resources.md#filterresourceswithevents) は、リソースのビューに効きます。表示中の期間にイベントが 1 つ以上あるリソースだけが、列・行になります。利用者が前後の期間へ移動すると、その期間のイベントに合わせて列・行が変わります。
- [`FilterEventsWithResources`](../options/resources.md#filtereventswithresources) は、登録されているリソースのどれにも属さないイベントを隠します。`ResourceIds` のないイベントと、登録されていない `Id` だけを持つイベントです。月ビューやリスト ビューを含む、**すべての**ビューに効きます。
- どちらも既定値は `false` です。3 つの UI のコントロールに、同じ名前のプロパティがあります。

## 補足

- 背景イベント（`Display = EventDisplay.Background`）は、リソースのイベントとして数えません。
- [`EventFilter`](../options/events.md#eventfilter) で隠したイベントも数えません。イベントがすべて隠されたリソースは、表示されなくなります。
- リソース タイムラインでは、開閉の状態よりも `FilterResourcesWithEvents` が優先されます。イベントのある子は、親が閉じていても表示されます。自分のイベントを持たない親は表示されないので、子だけが並ぶこともあります。
- リソースが 1 つも残らないとき（または 1 つも登録していないとき）は、リソースのビューに名前のない列・行が 1 つだけ表示されます。
- `FilterEventsWithResources` を設定しなくても、リソースのビューには、どのリソースにも属さないイベントは表示されません。このオプションが意味を持つのは、それ以外のビューです。

## 関連ページ

- [リソースの列](./resource-columns.md)
- [入れ子のリソース](./nested-resources.md)
- [イベントの絞り込みと並び順](./event-filter.md)
- [リソースのオプション](../options/resources.md)
