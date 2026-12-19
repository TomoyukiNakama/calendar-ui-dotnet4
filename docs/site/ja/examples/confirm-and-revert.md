# 確認して取り消す

利用者がイベントをドロップ・リサイズした時点で、カレンダーの中のイベントはすでに変わっています。この例では、移動してよいかを利用者に確認し、「いいえ」なら `Revert()` で元に戻します。変更を自分のデータに保存する場所も示します。

## 利用者に確認する

WinForms と WPF にはメッセージ ボックスがあります。Avalonia にはないので、この例では小さなダイアログのウィンドウを作ります。`this` は、カレンダーを置いているウィンドウです。

::: code-group

```csharp [Avalonia]
// ウィンドウのコンストラクターの中に書きます。
// using System.Threading.Tasks; using Avalonia; using Avalonia.Controls; using Avalonia.Layout;
calendar.Editable = true;
calendar.EventDrop += async (sender, e) =>
{
    bool ok = await ConfirmAsync(this, $"「{e.Event.Title}」を {e.Event.Start:g} に移動しますか?");
    if (!ok) e.Revert();
};
```

```csharp [WinForms]
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    DialogResult answer = MessageBox.Show(
        $"「{e.Event.Title}」を {e.Event.Start:g} に移動しますか?",
        "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    if (answer != DialogResult.Yes) e.Revert();
};
```

```csharp [WPF]
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    MessageBoxResult answer = MessageBox.Show(
        $"「{e.Event.Title}」を {e.Event.Start:g} に移動しますか?",
        "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
    if (answer != MessageBoxResult.Yes) e.Revert();
};
```

:::

Avalonia の例は、ウィンドウに次のメソッドを用意して使っています。

```csharp
private static Task<bool> ConfirmAsync(Window owner, string message)
{
    var dialog = new Window
    {
        Title = "確認",
        SizeToContent = SizeToContent.WidthAndHeight,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        CanResize = false,
    };
    var yes = new Button { Content = "はい", MinWidth = 80 };
    var no = new Button { Content = "いいえ", MinWidth = 80 };
    yes.Click += (s, a) => dialog.Close(true);
    no.Click += (s, a) => dialog.Close(false);

    var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    buttons.Children.Add(yes);
    buttons.Children.Add(no);
    var panel = new StackPanel { Margin = new Thickness(16), Spacing = 12 };
    panel.Children.Add(new TextBlock { Text = message });
    panel.Children.Add(buttons);
    dialog.Content = panel;

    return dialog.ShowDialog<bool>(owner);   // タイトル バーのボタンで閉じたときは false
}
```

リサイズも同じ書き方で、`EventResize` の中で `e.Revert()` を呼びます。

## 変更を保存する

ドラッグで変わるのは、カレンダーの中のイベントです。渡した `EventInput` やデータベースは変わらないので、新しい値は `EventDrop` と `EventResize` の中で保存します。このコードは 3 つの UI で同じです。`SaveToDatabase` は、自分で用意する保存の処理です。

```csharp
void SaveOrRevert(EventChangeEventArgs e)
{
    try
    {
        SaveToDatabase(e.Event);   // e.Event.Id、Start、End（と ResourceIds）を書き込む
    }
    catch (Exception)
    {
        e.Revert();                // 保存できなかったので、カレンダーも元に戻す
    }
}

calendar.EventDrop += (sender, e) => SaveOrRevert(e);
calendar.EventResize += (sender, e) => SaveOrRevert(e);
```

## しくみ

- [`EventDrop` と `EventResize`](../reference/notifications.md) は、変更のあとに通知されます。引数（`EventChangeEventArgs`）の内容は次のとおりです。

  | メンバー | 内容 |
  |---|---|
  | `Event` | 変更後のイベント |
  | `OldEvent` | 変更前のイベント |
  | `Delta` | 移動した量（`EventDrop`）。リサイズでは 0 |
  | `StartDelta` / `EndDelta` | リサイズで始まり / 終わりが動いた量。それ以外は 0 |
  | `OldResource` / `NewResource` | 別のリソースへ移したときの、移動前・移動後のリソース（v1.4 から）。それ以外は `null` |
  | `View` | 表示中のビュー |
  | `Revert()` | 変更を取り消して、イベントを元の日時（とリソース）に戻す |

- `Revert()` は、通知の処理が終わったあとに呼んでもかまいません。Avalonia の例では、`await` のあとで呼んでいます。
- 動いた量は [`CalendarDuration`](../reference/duration-object.md) で、値は `Seconds` に入ります（1 日後へ移すと `Seconds` が 86400 で、`Days` は 0 です）。前へ動かしたときは負の値です。`TimeSpan.FromSeconds(e.Delta.Seconds)` で `TimeSpan` にできます。

## 補足

- `e.Event.Id` は、`EventInput.Id` を文字列にしたものです。更新する行を見つけられるように、イベントの `Id` には必ず自分のデータのキーを入れておいてください。
- `End` は含まない終わりです。終日イベントでは、最後の日の翌日の 0:00 になります。日時は壁時計時刻（`Kind=Unspecified`）です。
- イベントをドラッグして元と同じ位置に離したときも、`EventDrop` は通知されます。この場合を除きたいときは、`e.Delta.IsZero`（と `e.NewResource`）を調べます。
- `ObservableCollection<EventInput>` を渡している場合は、コレクションの中の対応する `EventInput` も書き換えてください。そうしないと、次にコレクションが変わったときにイベントが元の位置へ戻ります。[チュートリアル 5](../tutorial/05-data.md) に例があります。
- ドラッグの途中で位置を断りたいときは、制約を使います（[ドラッグの制約](./drag-constraints.md)）。

## 関連ページ

- [ドラッグとリサイズ](./drag-and-resize.md)
- [ドラッグの制約](./drag-constraints.md)
- [チュートリアル 5: データと同期する](../tutorial/05-data.md)
- [通知](../reference/notifications.md)
