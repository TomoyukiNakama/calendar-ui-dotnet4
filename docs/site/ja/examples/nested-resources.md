# 入れ子のリソース

v1.4 から使えます。リソースは、子のリソースを持てます（建物と会議室、チームと担当者など）。リソース タイムラインでは、子は親の下に字下げして表示され、利用者は親ごとに開閉できます。この例では、コードからの開閉と、開閉されたときの通知も示します。

![入れ子のリソースのタイムライン](/images/ja/resource-timeline.png)

## コード

木の形を見るだけならイベントは要らないので、リソースだけを用意します。コードは 3 つの UI で同じです（`Debug` には `using System.Diagnostics;` が必要です）。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput
    {
        Id = "main", Title = "本館",
        Children = new[]
        {
            new ResourceInput { Id = "a", Title = "会議室 A" },
            new ResourceInput { Id = "b", Title = "会議室 B" },
        },
    },
    new ResourceInput
    {
        Id = "annex", Title = "別館",
        Expanded = false,                // これは閉じた状態から始める
        Children = new[]
        {
            new ResourceInput { Id = "c", Title = "会議室 C" },
        },
    },
};

calendar.View = BuiltInViews.ResourceTimelineDay;
calendar.ResourcesInitiallyExpanded = true;   // 既定値: Expanded を指定していない親は開いた状態から始まる

// 利用者が親のボタンを押したときと、コードから状態を変えたときに通知される
calendar.ResourceExpandChanged += (sender, e) =>
    Debug.WriteLine(e.Resource.Title + (e.Expanded ? " を開いた" : " を閉じた"));
```

コードから開閉するには（「すべて閉じる」ボタンなどから）、エンジンを使います。

```csharp
CalendarEngine engine = calendar.Engine;
foreach (CalendarResource resource in engine.Resources)
{
    if (resource.Children.Count > 0) engine.SetResourceExpanded(resource, false);
}

CalendarResource main = engine.GetResourceById("main");
if (main != null)
{
    bool expanded = engine.IsResourceExpanded(main);   // false
    Debug.WriteLine(expanded);
}
```

## しくみ

- [`ResourceInput`](../reference/resource-object.md) の `Children` に、子のリソースを入れます。何段でも入れ子にできます。子は親のすぐ後に並びます。
- リソース タイムラインのビューでは、親の行にボタンが付きます。開いているときは「−」、閉じているときは「+」です。
- 親が最初に開いているかどうかは、その `Expanded` で決まります。`null` のときは [`ResourcesInitiallyExpanded`](../options/resources.md#resourcesinitiallyexpanded)（既定 `true`）に従います。
- [`ResourceExpandChanged`](../reference/notifications.md) は、3 つの UI のコントロールに同じ名前であります。引数には `Resource`、`Expanded`、`View` があります。
- `GetResourceById`、`SetResourceExpanded`、`IsResourceExpanded` は、`calendar.Engine` の[メソッド](../reference/methods.md)です。`Engine.Resources` は、子も含めたすべてのリソースを、親のすぐ後に子が続く順で返します。
- 受け取るリソースは [`CalendarResource`](../reference/resource-object.md) です。渡した値のほかに、`Level`（一番上が 0）、`Parent`、`Children` を持っています。

## 補足

- リソースの時間グリッドのビュー（`resourceTimeGridDay`、`resourceTimeGridWeek`）は、木の形では表示しません。親も子もすべてが列になり、開閉はできません。
- リソースの一覧を入れ直すと（`ObservableCollection<ResourceInput>` の変更も含みます）、すべての親が最初の状態に戻ります。
- 親に割り当てたイベントは、親の行にだけ表示されます。子の行には表示されません。子は、親のイベントの色を引き継ぎません。
- ボタンの記号は [`Icons`](../options/view-toolbar.md#icons) の `expand` / `collapse`、ツールチップは [`ButtonText`](../options/view-toolbar.md#buttontext) の同じキーで変えられます。
- [`FilterResourcesWithEvents`](../options/resources.md#filterresourceswithevents) を有効にすると、イベントのある子は、親が閉じていても表示されます（[リソースの絞り込み](./filter-resources.md)）。

## 関連ページ

- [リソース タイムライン](./resource-timeline.md)
- [リソースの絞り込み](./filter-resources.md)
- [リソース](../reference/resource-object.md)
- [リソースのオプション](../options/resources.md)
