# 選択して予定を作る

空いている日や時間枠をドラッグして範囲を選択し、その範囲にイベントを作る例です。「新しい予定」を登録する流れの出発点として使えます。

![週ビューで選択した時間の範囲](/images/ja/select.png)

## コード

範囲選択が終わったことを知らせる通知は、Avalonia と WPF では `Select`、WinForms では `DatesSelected` という名前です（WinForms のコントロールには `Select()` メソッドが元からあるためです）。

::: code-group

```csharp [Avalonia]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.Select += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // 選択範囲の色を消す
};
```

```csharp [WinForms]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.DatesSelected += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // 選択範囲の色を消す
};
```

```csharp [WPF]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.Select += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "新しい予定",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // 選択範囲の色を消す
};
```

:::

選択が解除されたことを知るには、次のように書きます（3 つの UI で同じです）。

```csharp
calendar.Engine.Unselected += (sender, e) => System.Diagnostics.Debug.WriteLine("選択が解除された");
```

## しくみ

- [`Selectable`](../options/interaction.md#selectable) で、範囲選択ができるようになります。日のマスと終日の段では日単位、時間枠では [`SnapDuration`](../options/interaction.md#snapduration) の刻みで選択が広がります。
- [`Select` / `DatesSelected`](../reference/notifications.md) は、利用者がボタンを離したときに通知されます。引数（`SelectEventArgs`）には、`Start`、`End`（この時刻は含みません。日の選択なら、最後の日の翌日の 0:00）、`StartStr` / `EndStr`、`AllDay`、`View` と、リソースのビューでは `Resource`（v1.4 から）があります。
- [`AddEvent`](../reference/methods.md) でイベントを追加します。どちらの `End` も「含まない終わり」なので、`e.Start` と `e.End` はそのまま渡せます。
- `Engine.Unselect()` は、コードから選択を解除します。呼ばなければ、通知のあとも選択範囲は色が付いたまま残ります。

日時は壁時計時刻（`DateTime`、`Kind=Unspecified`）です。

## 補足

- 選択が解除されて `Engine.Unselected` が通知されるのは、カレンダーの中のほかの場所をクリックしたとき（[`UnselectAuto`](../options/interaction.md#unselectauto)、既定 `true`）、新しいドラッグ・リサイズ・範囲選択を始めたとき、`Unselect()` を呼んだときです。クリックで解除したくないときは `calendar.UnselectAuto = false;` にします。
- [`SelectMinDistance`](../options/interaction.md#selectmindistance) より小さい動きで離すと、クリックとして扱われ、`DateClick` が通知されます。
- リスト ビューでは選択できません。リソースのビューでは、選択は始めたリソースの中だけで広がります。
- `Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）に `ObservableCollection<EventInput>` を渡している場合は、`AddEvent` ではなく、そのコレクションに追加してください。`AddEvent` で加えたイベントは、次にコレクションが変わったときに消えます。
- 選択範囲の色は [`SelectBackgroundColor`](../options/interaction.md#selectbackgroundcolor) です。特定の範囲を選択させたくないときは、`SelectConstraint` を使います（[ドラッグの制約](./drag-constraints.md)）。

## 関連ページ

- [チュートリアル 4: ドラッグ・リサイズ・選択](../tutorial/04-editing.md)
- [クリック](./click-events.md)
- [ドラッグの制約](./drag-constraints.md)
- [操作のオプション](../options/interaction.md)
