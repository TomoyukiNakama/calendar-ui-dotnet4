# イベントの表示を変える

イベントに表示する内容を変える例です。`EventContent` は、枠と色はそのままで、イベントの文字を置き換えます。`CustomDrawEvent` は、イベント全体を自分で描けるようにします。会議室名のような情報を足したいときは前者、形そのものを変えたいときは後者を使います。

## 文字を変える（EventContent）

`EventContent` はエンジンから設定するので、コードは 3 つの UI で同じです。

```csharp
calendar.Engine.SetOptions(o => o.EventContent = info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? $"{info.TimeText} {info.Event.Title} @{info.Event.ExtendedProps["room"]}"
        : null);   // null: このイベントは既定の文字（時刻とタイトル）のまま
```

この例は `ExtendedProps` の `room` というキーを使っています。次のようなイベントは「… 設計レビュー @会議室 A」と表示されます（`using System.Collections.Generic;` が必要です）。

```csharp
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "設計レビュー",
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 30, 0),
    ExtendedProps = new Dictionary<string, object> { ["room"] = "会議室 A" },
});
```

## イベントを自分で描く（CustomDrawEvent）

コントロールは、イベントを描く直前に `CustomDrawEvent` を通知します（通知は .NET のイベントのことです）。`e.Bounds` の中に描いて、`e.Handled = true` にします。この例は、`ExtendedProps` に `important` というキーを持つイベントだけを、金色の地に星印を付けて描きます。描画には、それぞれの UI の API を使います。

::: code-group

```csharp [Avalonia]
// using System.Globalization; using Avalonia; using Avalonia.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Context.FillRectangle(Brushes.Gold, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, FontStyle.Normal, FontWeight.Normal, FontStretch.Normal),
        calendar.FontSize * 0.85, Brushes.Black);
    using (e.Context.PushClip(e.Bounds))
    {
        e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    }
    e.Handled = true;   // 既定の描画をしない
};
```

```csharp [WinForms]
// using System.Drawing; using System.Windows.Forms;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);
    TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black,
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    e.Handled = true;   // 既定の描画をしない
};
```

```csharp [WPF]
// using System; using System.Globalization; using System.Windows; using System.Windows.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // ほかのイベントは既定の描画

    e.Context.DrawRectangle(Brushes.Gold, null, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, calendar.FontStyle, calendar.FontWeight, calendar.FontStretch),
        calendar.FontSize * 0.85, Brushes.Black, VisualTreeHelper.GetDpi(calendar).PixelsPerDip)
    {
        MaxTextWidth = Math.Max(1, e.Bounds.Width - 8),
        MaxLineCount = 1,
        Trimming = TextTrimming.CharacterEllipsis,
    };
    e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    e.Handled = true;   // 既定の描画をしない
};
```

:::

## しくみ

- [`EventContent`](../options/events.md#eventcontent) は、イベントの文字を返す関数です。引数（`EventContentInfo`）には、`Event`、`TimeText`（[`EventTimeFormat`](../options/locale-formats.md#eventtimeformat) で書式にかけた時刻。終日イベントでは空）、`View` があります。返した文字列は時刻とタイトルの両方を置き換えるので、時刻も出したいときは `info.TimeText` を自分で入れます。リスト ビューを含む、すべてのビューに効きます。
- [`CustomDrawEvent`](../reference/notifications.md) の引数は `EventDrawingEventArgs` です。同じ名前の型が、UI ごとに別にあります。

  | メンバー | Avalonia | WinForms | WPF |
  |---|---|---|---|
  | 描画先 | `Context`（`Avalonia.Media.DrawingContext`） | `Graphics`（`System.Drawing.Graphics`） | `Context`（`System.Windows.Media.DrawingContext`） |
  | `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` |
  | `Background` / `Foreground` | `IBrush` | `Color` | `Brush` |

  どの UI でも、`Event` は描くイベント、`Title` はタイトル（`EventContent` を設定していればその文字列）、`TimeText` は書式にかけた時刻、`IsTimed` は時間グリッドの時間枠に置かれる縦長の箱なら `true`、`Handled` は既定の描画をしないことをコントロールに伝える値です。

## 補足

- `CustomDrawEvent` は、日グリッド、時間グリッド、タイムライン、「+N more」のポップアップのイベントで通知されます。リスト ビューの行と背景イベントでは通知されません。
- 複数の部分に分かれるイベント（2 つの週にまたがるものなど）は、部分ごとに通知されます。ドラッグ中のプレビューでも通知されます。Avalonia と WPF では描いたものが自動で薄くなり、WinForms では薄くした色が `Background` と `Foreground` に入っています。
- 描画のたびに呼ばれるので、処理は軽くしてください。
- 描画に使っている自分のデータが変わったら、カレンダーを描き直します。WinForms は `calendar.Invalidate();`、WPF は `calendar.Redraw();` です。Avalonia には専用のメソッドがないので、データを `ExtendedProps` に持たせて `UpdateEvent` を呼ぶと描き直されます。

## 関連ページ

- [イベントの色](./event-colors.md)
- [日付の書式](./date-formats.md)
- [UI による違い](../more/ui-differences.md)
- [テーマと見た目](../more/theming.md)
