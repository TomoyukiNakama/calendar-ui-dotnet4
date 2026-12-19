# リソース

リソースは、イベントが属する「もの」や「人」です（会議室、担当者、車両など）。ここにあるのは、カレンダーにリソースを渡すオプションと、リソースのビュー（リソースごとに列を分ける `resourceTimeGrid...` と、行を分ける `resourceTimeline...`）を調整するオプションです。どれも v1.4 から使えます。

リソースが持つ値は [リソース](../reference/resource-object.md) で説明しています。チュートリアルの [リソース](../tutorial/07-resources.md) では、リソースのビューを最初から作ります。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`Resources`](#resources) | 空 | リソースの一覧 |
| [`DatesAboveResources`](#datesaboveresources) | `false` | リソースの時間グリッドで、日付をリソースの上に並べる |
| [`FilterEventsWithResources`](#filtereventswithresources) | `false` | どのリソースにも属さないイベントを隠す |
| [`FilterResourcesWithEvents`](#filterresourceswithevents) | `false` | イベントのないリソースを隠す |
| [`ResourceLabelContent`](#resourcelabelcontent) | `null`（タイトル） | リソースの見出しの文字を返す関数 |
| [`ResourcesInitiallyExpanded`](#resourcesinitiallyexpanded) | `true` | 子を持つリソースを最初から開いておく |

4 つの切り替えをまとめて設定する例です。

```csharp
engine.SetOptions(o =>
{
    o.DatesAboveResources = true;           // 時間グリッドの週表示で、日付を上・リソースを下に
    o.FilterResourcesWithEvents = true;     // 表示期間にイベントのないリソースを隠す
    o.FilterEventsWithResources = true;     // どのリソースにも属さないイベントを隠す
    o.ResourcesInitiallyExpanded = false;   // リソース タイムラインで、子を閉じた状態から始める
});
```

## Resources

カレンダーのリソースの一覧です。

- **型**: `IReadOnlyList<ResourceInput>`
- **既定値**: 空
- **コントロールのプロパティ**: Avalonia `CalendarResources`、WinForms `CalendarResources`、WPF `CalendarResources`（型は `IEnumerable<ResourceInput>`）
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `resources`

コントロールのプロパティが `CalendarResources` という名前なのは、Avalonia と WPF のコントロールに `Resources` プロパティ（スタイルやブラシを入れるリソース ディクショナリ）が元からあるためです。WinForms も、ほかの 2 つに合わせて同じ名前です。

```csharp
calendar.CalendarResources = resources;
```

```csharp
engine.SetOption(CalendarOptionKeys.Resources, new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A" },
    new ResourceInput { Id = "b", Title = "会議室 B" },
});
```

- リソースは、一覧の順に表示されます。リソースは `Children`（子）を持てます。子は親のすぐ後に並びます。
- イベントは、`ResourceIds` に `Id` が入っているリソースに属します。
- `ObservableCollection<ResourceInput>` を渡すと、コントロールは追加・削除・置き換えに追従します。すでに渡した `ResourceInput` のプロパティを書き換えても、表示は変わりません。要素を置き換えるか、新しい一覧を代入してください。
- 新しい一覧を代入すると（コレクションの変更も含みます）、リソース タイムラインの開閉の状態は最初の状態に戻ります。
- リソースが 1 つもないとき、または絞り込みで 1 つも残らないとき、リソースのビューには名前のない列・行が 1 つだけ表示されます。
- `null` は空の一覧と同じです。

カレンダーが持っているリソース（`CalendarResource`）は、`engine.Resources` で読めます。

## DatesAboveResources

2 日以上を表示するリソースの時間グリッドで、見出しの上の段に日付を、その下にリソースを並べるかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `DatesAboveResources`、WinForms `DatesAboveResources`、WPF `DatesAboveResources`
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `datesAboveResources`

| 値 | 上の段 | 下の段 | `resourceTimeGridWeek` の列の並び |
|---|---|---|---|
| `false` | リソース | 日付 | 会議室 A の日～土、会議室 B の日～土、… |
| `true` | 日付 | リソース | 日曜の A・B・…、月曜の A・B・…、… |

`resourceTimeGridDay` は 1 日だけなので、見出しはリソース名の 1 段です。リソース タイムラインには影響しません。

```csharp
calendar.DatesAboveResources = true;
```

例の [リソースの列](../examples/resource-columns.md) も見てください。

## FilterEventsWithResources

どのリソースにも属さないイベントを隠すかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `FilterEventsWithResources`、WinForms `FilterEventsWithResources`、WPF `FilterEventsWithResources`
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `filterEventsWithResources`

「どのリソースにも属さない」のは、`ResourceIds` が空のイベントと、[`Resources`](#resources) にない `Id` だけを持つイベントです。

このオプションは、月表示やリストも含めて **すべてのビュー** に効きます。（リソースのビューには、そうしたイベントを置く列・行がないので、このオプションに関係なく表示されません。）

```csharp
calendar.FilterEventsWithResources = true;
```

## FilterResourcesWithEvents

リソースのビューで、表示している期間にイベントのないリソースを隠すかどうかです。

- **型**: `bool`
- **既定値**: `false`
- **コントロールのプロパティ**: Avalonia `FilterResourcesWithEvents`、WinForms `FilterResourcesWithEvents`、WPF `FilterResourcesWithEvents`
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `filterResourcesWithEvents`

- 利用者が前後の期間へ移動すると、その期間のイベントに合わせて列・行が変わります。
- 背景イベント（`Display = EventDisplay.Background`）は、ここではイベントとして数えません。
- リソース タイムラインでは、**イベントのあるリソースはすべて表示されます。閉じている親の子も表示されます**（開閉の状態よりも、この絞り込みが優先されます）。イベントのない親は隠れるので、子だけが並ぶこともあります。

```csharp
calendar.FilterResourcesWithEvents = true;
```

例の [リソースの絞り込み](../examples/filter-resources.md) も見てください。

## ResourceLabelContent

リソースの見出しの文字を返す関数です。

- **型**: `Func<ResourceLabelInfo, string>`
- **既定値**: `null`（リソースの `Title`）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `resourceLabelContent`

| `ResourceLabelInfo` のプロパティ | 内容 |
|---|---|
| `Resource` | 見出しを作るリソース（`CalendarResource`） |
| `Date` | 日付の下にリソースが並ぶ表示（週表示で [`DatesAboveResources`](#datesaboveresources) が `true`）では、その列の日。それ以外は `null` |
| `View` | 今のビュー |

`null` を返したリソースは、`Title` のままです。

```csharp
engine.SetOption(CalendarOptionKeys.ResourceLabelContent, info =>
    info.Resource.ExtendedProps.ContainsKey("capacity")
        ? $"{info.Resource.Title}（{info.Resource.ExtendedProps["capacity"]} 名）"
        : null);   // null: リソースの Title
```

## ResourcesInitiallyExpanded

リソース タイムラインで、子を持つリソースを、最初から子が見える状態にしておくかどうかです。

- **型**: `bool`
- **既定値**: `true`
- **コントロールのプロパティ**: Avalonia `ResourcesInitiallyExpanded`、WinForms `ResourcesInitiallyExpanded`、WPF `ResourcesInitiallyExpanded`
- **対応バージョン**: v1.4 から
- **EventCalendar（JavaScript）での名前**: `resourcesInitiallyExpanded`

- リソース自身の `Expanded` が設定されている（`true` か `false`）ときは、その値に従います。このオプションは、`Expanded` が `null` のリソースに使われます。
- 利用者は、行のボタンでリソースを開閉します。コードからは `engine.SetResourceExpanded` を使います（[メソッド](../reference/methods.md)）。開閉するたびに、`ResourceExpandChanged` が通知されます。
- リソースの時間グリッドには開閉はありません。親も子も、すべてのリソースが列になります。

```csharp
calendar.ResourcesInitiallyExpanded = false;
```

例の [入れ子のリソース](../examples/nested-resources.md) も見てください。
