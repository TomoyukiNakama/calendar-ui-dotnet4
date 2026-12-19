# リソース

リソースは、イベントが属する「もの」や「人」です（会議室、担当者、設備、車両など）。リソースのビューでは、リソースごとに
1 つの列または 1 つの行が表示されます。リソースは v1.4 から使えます。

イベントと同じく、型は 2 つあります。どちらも名前空間 `CalendarUI` にあります。

- **`ResourceInput`** は、カレンダーに渡すものです。
- **`CalendarResource`** は、通知や `Engine` から受け取るものです。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "会議室 B" },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

プロパティの名前は、3 つの UI とも `CalendarResources` です（Avalonia と WPF のコントロールには、スタイルやブラシを入れる
`Resources` プロパティが元からあるためです）。`Engine` の側のオプションの名前は `Resources` です。

イベントをリソースに割り当てるには、`EventInput.ResourceIds` にリソースの id を書きます。

```csharp
var review = new EventInput
{
    Id = "review", Title = "設計レビュー",
    Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
    ResourceIds = new object[] { "a" },
};
```

## ResourceInput

| プロパティ | 型 | 内容 |
|---|---|---|
| `Id` | `object` | リソースを見分ける値です。文字列か数値を渡します（文字列に変換されます。`2` と `"2"` は同じです）。イベントの `ResourceIds` にこの値を書きます。必ず指定してください |
| `Title` | `string` | 見出しと、タイムラインの左の欄に表示する名前です |
| `EventBackgroundColor` | `string` | このリソースのイベントのうち、自分の色を持たないものの背景色です（`"#RRGGBB"` か色の名前） |
| `EventTextColor` | `string` | 同じく文字色です |
| `Children` | `IEnumerable<ResourceInput>` | 入れ子のリソースです。何段でも入れられます |
| `Expanded` | `bool?` | リソース タイムラインで、子を最初から表示しておくかどうかです。`null`（既定）なら、オプション `ResourcesInitiallyExpanded` に従います |
| `ExtendedProps` | `IDictionary<string, object>` | 自分のデータ（定員など）です。カレンダーは中身を見ません |

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput
    {
        Id = "main", Title = "本館", EventBackgroundColor = "#636E72",
        Children = new[]
        {
            new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "b", Title = "会議室 B", EventBackgroundColor = "#00B894", EventTextColor = "#000000" },
        },
    },
    new ResourceInput
    {
        Id = "c", Title = "会議室 C",
        ExtendedProps = new Dictionary<string, object> { ["capacity"] = 12 },
    },
};
```

- リソースは、渡した順に表示されます。子は親のすぐ後に並びます。
- `ObservableCollection<ResourceInput>` を渡すと、要素の追加・削除が表示に反映されます。すでに渡した `ResourceInput` の
  プロパティを書き換えるだけでは反映されません。新しい一覧を代入するか、コレクションの要素を入れ替えてください。
- 新しい一覧を渡すと、リソースの開閉の状態はすべて最初の状態に戻ります。
- 子は親の色を引き継ぎません。子にも `EventBackgroundColor` を指定してください。

### ビューでの入れ子の扱い

- リソースの時間グリッド（`resourceTimeGridDay`、`resourceTimeGridWeek`）では、親も子も区別なく、すべてのリソースが
  列になります。
- リソース タイムライン（`resourceTimelineDay` など）では、子は親の下に字下げして表示され、親の行に開閉のボタンが付きます。
- 親に割り当てたイベントは、親の列・行にだけ表示されます。子には表示されません。

## CalendarResource

`CalendarResource` は、通知の引数（`DateClick` と `Select` の `e.Resource`、`EventDrop` の `e.OldResource` /
`e.NewResource`、`ResourceExpandChanged` の `e.Resource`）、オプション `ResourceLabelContent` の引数、
`Engine.Resources` と `Engine.GetResourceById` で受け取ります。読み取り専用です。

| プロパティ | 型 | 内容 |
|---|---|---|
| `Id` | `string` | 文字列にした id。渡したときに指定していなければ空文字 |
| `Title` | `string` | 名前。`null` にはなりません |
| `EventBackgroundColor` | `string` | 渡したときの値。なければ `null` |
| `EventTextColor` | `string` | 渡したときの値。なければ `null` |
| `Expanded` | `bool?` | 渡したときの値。今の状態は `Engine.IsResourceExpanded` で調べます |
| `ExtendedProps` | `IReadOnlyDictionary<string, object>` | 自分のデータのコピー |
| `Level` | `int` | 入れ子の深さ。一番上のリソースは 0 |
| `Parent` | `CalendarResource` | 親。一番上のリソースは `null` |
| `Children` | `IReadOnlyList<CalendarResource>` | 直接の子 |

`ToString()` はタイトルを返します（タイトルが空なら id）。

```csharp
CalendarEngine engine = calendar.Engine;

// すべてのリソース（親のすぐ後にその子が並ぶ）
foreach (CalendarResource resource in engine.Resources)
{
    Debug.WriteLine(new string(' ', resource.Level * 2) + resource.Title + " (" + resource.Id + ")");
}

// 1 つのリソースと、その独自のデータ
CalendarResource roomC = engine.GetResourceById("c");
if (roomC != null && roomC.ExtendedProps.ContainsKey("capacity"))
{
    Debug.WriteLine(roomC.Title + ": 定員 " + roomC.ExtendedProps["capacity"] + " 名");
}
```

## 通知で受け取るリソース

リソースのビューでは、クリックと選択の通知で、その列・行のリソースが分かります。ほかのビューでは `Resource` は `null` です。

```csharp
CalendarEngine engine = calendar.Engine;
engine.DateClick += (sender, e) =>
    Debug.WriteLine(e.Date + " " + (e.Resource != null ? e.Resource.Title : ""));
engine.EventDrop += (sender, e) =>
{
    if (e.NewResource != null)
    {
        Debug.WriteLine(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        Debug.WriteLine("新しい ResourceIds: " + string.Join(", ", e.Event.ResourceIds));
    }
};
```

イベントを別のリソースへドラッグすると、イベントの `ResourceIds` から移動元のリソースが外れ、移動先のリソースが加わります。
イベントが属するほかのリソースはそのまま残ります。`a` と `b` に属するイベントを `a` の列から `c` へ移すと、`b` と `c` に
なります。

## 関連ページ

- [チュートリアル: リソース](../tutorial/07-resources.md)
- [オプション: リソース](../options/resources.md)
- 例: [リソースの列](../examples/resource-columns.md)、[リソース タイムライン](../examples/resource-timeline.md)、
  [入れ子のリソース](../examples/nested-resources.md)、[リソース間のドラッグ](../examples/drag-between-resources.md)
- [メソッド](methods.md): `GetResourceById`、`SetResourceExpanded`、`IsResourceExpanded`
- [イベント](event-object.md): `ResourceIds`
