# ドラッグの制約

制約は、ドラッグ・リサイズ・範囲選択の途中で「その位置を許可するか」を返す関数です。ポインターの位置で決まる決まりごとに使います。週末には置かせない、長さに上限を付ける、過去は選択させない、ほかのイベントと重ねさせない、などです。

## コード

3 つの制約は、コントロールのプロパティにないオプションです。エンジンから設定するので、コードは 3 つの UI で同じです。

```csharp
calendar.Editable = true;
calendar.Selectable = true;

calendar.Engine.SetOptions(o =>
{
    // 土曜・日曜には移動させない
    o.DragConstraint = info =>
        info.Event.Start.DayOfWeek != DayOfWeek.Saturday && info.Event.Start.DayOfWeek != DayOfWeek.Sunday;

    // 4 時間より長くさせない
    o.ResizeConstraint = info => info.Event.End - info.Event.Start <= TimeSpan.FromHours(4);

    // 今日より前は選択させない
    o.SelectConstraint = info => info.Start >= DateTime.Today;
});
```

制約の中で、ほかのイベントを調べることもできます。次の例は、ほかのイベントと重なる位置を断ります（`using System.Linq;` が必要です）。上の `DragConstraint` の代わりに使います。

```csharp
CalendarEngine engine = calendar.Engine;
engine.SetOptions(o => o.DragConstraint = info =>
    !engine.GetEvents().Any(other =>
        other.Id != info.Event.Id &&
        other.Start < info.Event.End && other.End > info.Event.Start));
```

## しくみ

どの関数も、操作の途中でポインターが動くたびに呼ばれます。`false` を返すと、プレビューはその位置へ進みません。最後に許可された位置に留まり、カーソルが禁止のマークになります。断られた位置でボタンを離すと、移動とリサイズは取り消され、選択は破棄されます。

| オプション | 引数 | 引数の中身 |
|---|---|---|
| [`DragConstraint`](../options/interaction.md#dragconstraint) | `EventChangeEventArgs` | `Event` が移動したあとの姿のイベント、`OldEvent` が元のイベント。リソースのビューでは、`Event.ResourceIds` も移動先のもの |
| [`ResizeConstraint`](../options/interaction.md#resizeconstraint) | `EventChangeEventArgs` | `Event` がリサイズしたあとの姿のイベント、`OldEvent` が元のイベント |
| [`SelectConstraint`](../options/interaction.md#selectconstraint) | `SelectEventArgs` | `Start`・`End` が選択範囲の候補、`Resource` が選択を始めたリソース |

日時はすべて壁時計時刻（`DateTime`、`Kind=Unspecified`）で、`End` は含まない終わりです。

## 補足

- 関数は軽くしてください。ポインターが動くたびに呼ばれます。データベースへの問い合わせは入れないでください。
- 制約の中では、引数の `Revert()` は何もしません。
- 制約は、ドラッグの途中で位置を判定するものです。離したあとで利用者に確認したいときや、サーバーで確かめたいときは、`EventDrop` / `EventResize` と `Revert()` を使います（[確認して取り消す](./confirm-and-revert.md)）。
- カレンダー全体を決まった期間の中に収めたいだけなら、制約より [`ValidRange`](../options/date-navigation.md#validrange) が簡単です（[移動できる範囲](./valid-range.md)）。あるイベントの移動やリサイズをまるごと禁止するには、イベントの `Editable` などを使います（[ドラッグとリサイズ](./drag-and-resize.md)）。
- 制約をやめるには、オプションに `null` を設定します。

## 関連ページ

- [ドラッグとリサイズ](./drag-and-resize.md)
- [選択して予定を作る](./select-to-create.md)
- [リソース間のドラッグ](./drag-between-resources.md)
- [操作のオプション](../options/interaction.md)
