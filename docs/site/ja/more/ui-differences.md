# UI による違い

CalendarUI には、Avalonia・WinForms・WPF の 3 つのコントロールがあります。オプション、イベント、通知の引数は
`CalendarUI.Core` の共通の型を使うので、ほとんどのコードは 3 つで同じです。違うのは、いくつかの名前と型だけです。
このページでは、その違いをまとめます。コードを別の UI へ移すときや、別の UI 向けに書かれた例を読むときに使ってください。

ここに出てこないメンバー（`View`、`Editable`、`GotoDate`、`AddEvent`、`DateClick`、`EventDrop` など）は、3 つの UI で
名前も型も同じです。

## 同じ設定を 3 つの UI で書く

違うのは 3 か所です。コントロールの型、イベントを渡すプロパティの名前、範囲を選択したときの通知の名前です。

::: code-group

```csharp [Avalonia]
using CalendarUI;
using CalendarUI.Avalonia;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "会議", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);
```

```csharp [WinForms]
using CalendarUI;
using CalendarUI.WinForms;

var calendar = new EventCalendarControl();          // 型の名前が違う
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.CalendarEvents = new[]                     // Events ではなく CalendarEvents
{
    new EventInput { Id = 1, Title = "会議", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.DatesSelected += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);   // Select ではなく DatesSelected
```

```csharp [WPF]
using CalendarUI;
using CalendarUI.Wpf;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "会議", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);
```

:::

## パッケージ・名前空間・型

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| パッケージ | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf`（v1.2 から） |
| 名前空間 | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf` |
| コントロールの型 | `EventCalendar` | `EventCalendarControl` | `EventCalendar` |
| 基底クラス | `Avalonia.Controls.Primitives.TemplatedControl` | `System.Windows.Forms.Control` | `System.Windows.Controls.Control` |
| 共通の型（`EventInput`、`CalendarTheme` など）の名前空間 | `CalendarUI` | `CalendarUI` | `CalendarUI` |
| XAML の名前空間 | `clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia` | （XAML なし） | `urn:calendarui-wpf`（`CalendarUI.Wpf` と共通の型の両方を含みます） |
| 独自描画の引数の型 | `CalendarUI.Avalonia.EventDrawingEventArgs` | `CalendarUI.WinForms.EventDrawingEventArgs` | `CalendarUI.Wpf.EventDrawingEventArgs` |

Avalonia と WPF のコントロールは、型の名前が同じ `EventCalendar` です。どの UI でも使えるコードを書くときは、コントロールでは
なく `calendar.Engine` を引数に取ってください。どの UI でも同じ `CalendarEngine` 型です。

## 名前が違うメンバー

| 内容 | Avalonia | WinForms | WPF | 理由 |
|---|---|---|---|---|
| イベントの一覧 | `Events` | `CalendarEvents` | `Events` | WinForms のコントロールには、イベント ハンドラー用の `Events` プロパティがすでにあるため |
| 範囲を選択したときの通知 | `Select` | `DatesSelected` | `Select` | WinForms のコントロールには、フォーカスを移す `Select()` メソッドがすでにあるため |
| リソースの一覧（v1.4 から） | `CalendarResources` | `CalendarResources` | `CalendarResources` | 3 つとも同じです。`Resources` でないのは、Avalonia と WPF のコントロールに同じ名前のリソース ディクショナリがあるためです |
| テーマ | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` | 3 つとも同じです（Avalonia の `Theme` は別のプロパティで、コントロール テーマです） |

`Engine` では、どの UI でも名前が同じです（通知 `Engine.Select`、オプション `Events` と `Resources`）。

## 型が違うプロパティ

| プロパティ | Avalonia | WinForms | WPF |
|---|---|---|---|
| `EventColor` / `EventTextColor` / `SelectBackgroundColor` | `string`（`"#RRGGBB"` や色の名前。空文字か `null` は「指定なし」） | `System.Drawing.Color`（`Color.Empty` は「指定なし」。透明度は使われません） | `string`（Avalonia と同じ） |
| `CalendarTheme` に `null` を設定 | `CalendarTheme.Light` として扱われます | `ArgumentNullException` | `CalendarTheme.Light` として扱われます |
| プロパティの種類 | スタイル付きプロパティ（`ViewProperty` などの `StyledProperty<T>`）。バインドできます | 普通のプロパティ。プロパティ ウィンドウに出ます | 依存関係プロパティ（`ViewProperty` などの `DependencyProperty`）。バインドできます |
| `View` のバインディング | 既定は一方向 | （バインディングなし） | 既定で双方向。ツールバーでビューを切り替えると、バインド元に書き戻されます |

コントロールのほかのプロパティは、3 つで型が同じです。`View` は `string`、`SlotDuration`・`ScrollTime` などの時間は
`TimeSpan`、`FirstDay` は `DayOfWeek`、`Culture` は `CultureInfo`、`HeaderToolbar` は `HeaderToolbar`、`SlotHeight` と
`SlotWidth` は `double` です。

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);
```

```csharp [WPF]
calendar.EventColor = "#00897B";
```

:::

## 一部の UI にだけあるメンバー

| メンバー | Avalonia | WinForms | WPF | 内容 |
|---|---|---|---|---|
| `ClickToolbarItem(name)` | — | あり | あり | ツールバーのボタンを名前で押します（`"next"`、`"today"`、ビュー名など）。押せたら `true` |
| `Redraw()` | — | —（`Invalidate()` を使います） | あり | ビューを描き直します（独自描画の内容を変えたときなど） |
| `CurrentView` | — | — | あり | 表示中のビューの要素（`FrameworkElement`） |
| `ScrollOffset` / `ScrollOffsetX` | —（ビューの要素にあります） | あり（`int`、ピクセル） | —（ビューの要素にあります） | スクロール位置。`ScrollOffsetX` はタイムラインの横方向（v1.4 から） |
| `BodyBounds` | — | あり | — | ビューのうち、スクロールする領域 |
| `DayGridLayout` / `TimeGridLayout` / `ListLayout` / `TimelineLayout` | —（ビューの要素の `Layout`） | あり | —（ビューの要素の `Layout`） | 表示中のビューの配置を計算した結果（別の種類のビューを表示しているときは `null`） |
| `PerformCalendarLayout()` | — | あり | — | 配置をその場で計算します |
| `ToolbarItemAt(point)` | — | あり | — | 指定した位置にあるツールバーの項目 |
| `XxxProperty`（`ViewProperty` など） | あり | — | あり | プロパティの識別子。バインディングやスタイルで使います |
| `CalendarToolbar` クラス | あり | —（ツールバーはコントロールが自分で描きます） | あり | ツールバーの要素。スタイルの対象になります |
| `ToolbarButton` / `ToolbarStyles` クラス | — | — | あり | ツールバーのボタンの型と、タイトルのスタイルのキー |
| `Views` 名前空間のビュー（`DayGridView`、`TimeGridView`、`ListView`、`TimelineView`） | あり | — | あり | ビューを描く要素。`Layout` と `ScrollOffset` を持ちます |

::: code-group

```csharp [Avalonia]
// ClickToolbarItem と Redraw はありません。ツールバーと同じことをコードでするには:
calendar.Next();
calendar.Prev();
calendar.GotoToday();
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp [WinForms]
bool clicked = calendar.ClickToolbarItem("next");    // ツールバーの「次へ」を押したのと同じ
int y = calendar.ScrollOffset;                       // 縦のスクロール位置（ピクセル）
int x = calendar.ScrollOffsetX;                      // タイムラインの横のスクロール位置（ピクセル、v1.4 から）
Rectangle body = calendar.BodyBounds;                // スクロールする領域
```

```csharp [WPF]
bool clicked = calendar.ClickToolbarItem("next");    // ツールバーの「次へ」を押したのと同じ
FrameworkElement view = calendar.CurrentView;        // 表示中のビューの要素
calendar.Redraw();                                   // ビューを描き直す
```

:::

メソッドの説明は [メソッド](../reference/methods.md) にあります。

## 通知

コントロールには、次の 8 つの通知があります。名前が違うのは、範囲を選択したときの通知だけです。引数の型は、独自描画を除いて
共通です。

| 通知 | Avalonia | WinForms | WPF | 引数 |
|---|---|---|---|---|
| 表示する日付が変わった | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSetEventArgs` |
| 日付をクリックした | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` |
| イベントをクリックした | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` |
| イベントを動かした | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` |
| イベントの長さを変えた | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` |
| 範囲を選択した | `Select` | `DatesSelected` | `Select` | `SelectEventArgs` |
| リソースを開いた・閉じた（v1.4 から） | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandEventArgs` |
| 独自描画 | `CustomDrawEvent` | `CustomDrawEvent` | `CustomDrawEvent` | UI ごとの `EventDrawingEventArgs` |

これ以外の通知（`EventDragStart`、`EventPointerEnter`、`Unselected`、`Loading` など）は、どの UI でも `calendar.Engine` から
受け取ります。Avalonia と WPF でも、通知はルーティング イベントではなく、普通の .NET のイベントです。全部の一覧は
[通知](../reference/notifications.md) にあります。

最初の `DatesSet` が通知される時点は、UI によって違います。それより前（コンストラクターなど）に購読してください。

| UI | 最初の `DatesSet` |
|---|---|
| Avalonia | コントロールがビジュアル ツリーに入ったとき |
| WinForms | コントロールのハンドルが作られたとき |
| WPF | コントロールが読み込まれたとき（`Loaded`） |

## 独自描画の引数

`CustomDrawEvent` の引数 `EventDrawingEventArgs` は、それぞれの UI の描画の型を使います。`Event`、`Title`、`TimeText`、
`IsTimed`、`Handled` は共通です。

| メンバー | Avalonia | WinForms | WPF |
|---|---|---|---|
| 描く先 | `Context`（`Avalonia.Media.DrawingContext`） | `Graphics`（`System.Drawing.Graphics`） | `Context`（`System.Windows.Media.DrawingContext`） |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` |
| `Background` / `Foreground` | `Avalonia.Media.IBrush` | `System.Drawing.Color` | `System.Windows.Media.Brush` |
| 描き直し | メソッドなし（`UpdateEvent` でイベントを更新します） | `Invalidate()` | `Redraw()` |

3 つの UI の例は [通知](../reference/notifications.md#customdrawevent) にあります。

## スタイルと見た目

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| スタイルの読み込み | **必要です。** `App.axaml` の `Application.Styles` に `<StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />` を書きます。ないと何も表示されません | 不要 | 不要（自動で読み込まれます） |
| 描き方 | テンプレート（ツールバーは Avalonia のボタン）と、自分で描くビュー | すべてコントロールが描きます（子コントロールなし。スクロール バーだけ Windows 標準） | テンプレート（ツールバーは WPF のボタン）と、自分で描くビュー |
| 配色 | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` |
| テーマの色のブラシ（`EcBorderBrush` など） | コントロールのリソースにあります | — | コントロールのリソースにあります |
| ツールバーのスタイル | セレクター（`Button.ec-button`、`TextBlock.ec-title` など） | —（色はテーマ、文字は `Font`） | `ToolbarButton` のスタイルと、`ToolbarStyles.TitleStyleKey` をキーとするスタイル |
| フォント | `FontFamily`、`FontSize`（親から引き継ぎます） | `Font`（親から引き継ぎます） | `FontFamily`、`FontSize`（`FontSize` の既定は 14） |
| ツールバーを XAML の属性で書く | できます | — | できます |

XAML の属性では、ツールバーは 1 つの文字列で、左・中央・右を縦線で区切ります。

```xml
<cal:EventCalendar HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek" />
```

コードでは、どの UI でも `new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek")` です。詳しくは
[テーマと見た目](theming.md) にあります。

## 単位

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 座標と大きさ（`Bounds`、スクロール位置、配置） | DIP（96 DPI での 1 ピクセル）、`double` | ピクセル、`int` | DIP、`double` |
| `SlotHeight` / `SlotWidth` | DIP（画面の拡大率に合わせて大きくなります） | ピクセル（拡大率では変わりません） | DIP |
| `EventDragMinDistance` / `SelectMinDistance` | DIP | ピクセル | DIP |
| 高 DPI | 設定は要りません | アプリが高 DPI 対応を宣言していれば、フォントから決まる寸法が大きくなります | 設定は要りません |

## 入力

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| クリック、ドラッグ、長さの変更、選択 | できます | できます | できます |
| Esc で操作を取り消す | できます | できます | できます |
| ドラッグ中の自動スクロール（`DragScroll`） | できます | できます | できます |
| タイムラインの横スクロール（v1.4 から） | 横スクロール バー | 横スクロール バー、Shift + ホイール | 横スクロール バー |

## デザイナー

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 対応したバージョン | v1.1 | v1.1 | v1.3 |
| 設定する場所 | XAML の属性（プレビューアーに反映されます） | プロパティ ウィンドウ、スマート タグ | プロパティ ウィンドウ、XAML の属性、右クリックのメニュー |
| デザイン時にビューを切り替える | `View` 属性 | デザイン画面のツールバーをクリック、スマート タグ | `View` 属性、プロパティ ウィンドウ |

手順は [デザイナー](designer.md) にあります。

## 関連ページ

- [クイック スタート: Avalonia](../guide/avalonia.md)、[クイック スタート: WinForms](../guide/winforms.md)、
  [クイック スタート: WPF](../guide/wpf.md)
- [メソッド](../reference/methods.md) と [通知](../reference/notifications.md)
- [テーマと見た目](theming.md)
- [デザイナー](designer.md)
- [困ったときは](troubleshooting.md)
