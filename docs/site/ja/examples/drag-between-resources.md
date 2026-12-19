# リソース間のドラッグ

v1.4 から使えます。リソースのビューでは、イベントを別のリソースの列・行へドラッグできます。会議を別の会議室へ移す、といった操作です。この例では、移動を受け取る方法と、特定のリソースへは移させない方法を示します。

## コード

リソースとイベントを用意します。ここは 3 つの UI で同じです。

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A" },
    new ResourceInput { Id = "b", Title = "会議室 B" },
    new ResourceInput { Id = "lobby", Title = "ロビー" },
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
        Id = "all-hands", Title = "全体会議",
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ResourceIds = new object[] { "a", "b" },
    },
};

calendar.View = BuiltInViews.ResourceTimeGridDay;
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

編集を有効にして、ドロップを受け取り、1 つのリソースへの移動を断ります。ここも 3 つの UI で同じです。`using System.Diagnostics;` と `using System.Linq;` が必要です。

```csharp
calendar.Editable = true;

calendar.EventDrop += (sender, e) =>
{
    if (e.NewResource != null)
    {
        Debug.WriteLine(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        Debug.WriteLine("新しい ResourceIds: " + string.Join(", ", e.Event.ResourceIds));
    }
};

// ロビーへは移させない
calendar.Engine.SetOptions(o => o.DragConstraint = info => !info.Event.ResourceIds.Contains("lobby"));
```

## しくみ

- 必要な設定は [`Editable`](../options/interaction.md#editable) だけです。リソースのビューでは、1 回のドラッグでリソースと時刻の両方を変えられます。
- イベントを別のリソースにドロップすると、`ResourceIds` から移動元のリソースが外れ、移動先のリソースが加わります。ほかのリソースはそのまま残ります。リソース `a` と `b` に属するイベントを `a` の列からリソース `c` へ移すと、`b` と `c` になります。
- [`EventDrop`](../reference/notifications.md) の `OldResource` が移動元、`NewResource` が移動先のリソースです。同じリソースの中で時刻だけを変えたときと、リソースのないビューでは、両方とも `null` です。
- `e.Revert()` を呼ぶと、日時もリソースも元に戻ります。
- [`DragConstraint`](../options/interaction.md#dragconstraint) には、移動したあとの姿のイベントが渡されます。`info.Event.ResourceIds` には、すでに移動先のリソースが入っています。

## 補足

- リサイズと範囲選択は、始めたリソースの中だけで動きます。ポインターをほかのリソースの上へ動かしても、そちらへは広がりません。
- `DateClick` と `Select`（WinForms は `DatesSelected`）の引数には `Resource` があり、クリック・選択した列・行のリソースが入ります。正しいリソースにイベントを作るときに使います（[選択して予定を作る](./select-to-create.md)）。
- 変更を保存するときは、`Start` と `End` と一緒に `e.Event.ResourceIds` も保存してください（[確認して取り消す](./confirm-and-revert.md)）。
- リソース タイムラインのビューでも同じです。イベントを別の行へドラッグします。

## 関連ページ

- [ドラッグとリサイズ](./drag-and-resize.md)
- [ドラッグの制約](./drag-constraints.md)
- [リソースの列](./resource-columns.md)
- [リソース タイムライン](./resource-timeline.md)
