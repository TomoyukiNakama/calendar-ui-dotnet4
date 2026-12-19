# UI による違い（Avalonia・WinForms・WPF）

CalendarUI のコントロールは Avalonia 版・WinForms 版・WPF 版の 3 つがあり、オプション・イベント（予定）・通知の引数などは
共通の `CalendarUI.Core` の型を使います。ほとんどのコードは 3 つの UI でそのまま同じですが、名前や型が違うところが少しあります。
このページは、その違いだけを表にまとめたものです。別の UI へ移すときや、ほかのページの例を自分の UI に読み替えるときに使ってください。

ここに書いていないメンバー（`View`、`Editable`、`GotoDate`、`AddEvent`、`DateClick`、`EventDrop` など）は、3 つの UI で
名前も型も同じです。

## 最小の例

同じ設定を 3 つの UI で書くと、次のようになります。違うのは、コントロールの型名、イベントを渡すプロパティの名前、
範囲選択の通知の名前の 3 か所です。

**Avalonia**

```csharp
using CalendarUI;
using CalendarUI.Avalonia;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "打ち合わせ", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine($"{e.Start} ～ {e.End}");
```

**WinForms**

```csharp
using CalendarUI;
using CalendarUI.WinForms;

var calendar = new EventCalendarControl();          // 型名が違う
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.CalendarEvents = new[]                     // Events ではなく CalendarEvents
{
    new EventInput { Id = 1, Title = "打ち合わせ", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.DatesSelected += (sender, e) => Console.WriteLine($"{e.Start} ～ {e.End}");   // Select ではなく DatesSelected
```

**WPF**

```csharp
using CalendarUI;
using CalendarUI.Wpf;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "打ち合わせ", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine($"{e.Start} ～ {e.End}");
```

## パッケージ・名前空間・型

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| パッケージ | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf`（v1.2 から） |
| 名前空間 | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf` |
| コントロールの型 | `EventCalendar` | `EventCalendarControl` | `EventCalendar` |
| 基底クラス | `Avalonia.Controls.Primitives.TemplatedControl` | `System.Windows.Forms.Control` | `System.Windows.Controls.Control` |
| 共通の型（`EventInput`、`CalendarTheme` など）の名前空間 | `CalendarUI` | `CalendarUI` | `CalendarUI` |
| XAML の名前空間 | `clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia` | （XAML なし） | `urn:calendarui-wpf`（`CalendarUI.Wpf` と共通の型の両方を含みます） |
| カスタム描画の引数の型 | `CalendarUI.Avalonia.EventDrawingEventArgs` | `CalendarUI.WinForms.EventDrawingEventArgs` | `CalendarUI.Wpf.EventDrawingEventArgs` |

Avalonia 版と WPF 版はコントロールの型名が同じ `EventCalendar` です。1 つのファイルで両方を使うことは普通ありませんが、
共通のコードを書くときは、コントロールではなく `calendar.Engine`（3 つの UI で同じ `CalendarEngine` 型）を受け取るようにすると、
UI に依存しません。

## 名前が違うメンバー

| 内容 | Avalonia | WinForms | WPF | 理由 |
|---|---|---|---|---|
| イベント（予定）の一覧 | `Events` | `CalendarEvents` | `Events` | WinForms のコントロールには、通知のハンドラーを入れる `Events` プロパティが元からあるため |
| 範囲選択の通知 | `Select` | `DatesSelected` | `Select` | WinForms のコントロールには、フォーカスを移す `Select()` メソッドが元からあるため |
| リソースの一覧（v1.4 から） | `CalendarResources` | `CalendarResources` | `CalendarResources` | 3 つとも同じ名前です。Avalonia と WPF にはリソース ディクショナリの `Resources` があるので、`Resources` ではありません |
| テーマ | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` | 3 つとも同じ名前です（Avalonia の `Theme` はコントロール テーマを指す別のプロパティです） |

`Engine` の側のメンバーは UI によらず同じ名前です（通知の `Engine.Select`、オプションの `Events`・`Resources`）。

## 型が違うプロパティ

| プロパティ | Avalonia | WinForms | WPF |
|---|---|---|---|
| `EventColor` / `EventTextColor` / `SelectBackgroundColor` | `string`（`"#RRGGBB"` や色の名前。空か `null` で未指定） | `System.Drawing.Color`（`Color.Empty` で未指定。透明度は使われません） | `string`（Avalonia と同じ） |
| `CalendarTheme` に `null` を入れたとき | `CalendarTheme.Light` として扱う | `ArgumentNullException` | `CalendarTheme.Light` として扱う |
| プロパティの種類 | スタイル付きプロパティ（`ViewProperty` などの `StyledProperty<T>`）。バインドできます | 普通のプロパティ。プロパティ ウィンドウに表示されます | 依存関係プロパティ（`ViewProperty` などの `DependencyProperty`）。バインドできます |
| `View` のバインド | 既定は一方向 | （バインドなし） | 既定で双方向（ツールバーでビューを切り替えると、バインド元にも書き戻されます） |

そのほかのコントロールのプロパティ（`View` は `string`、`SlotDuration`・`ScrollTime` などは `TimeSpan`、`FirstDay` は `DayOfWeek`、
`Culture` は `CultureInfo`、`HeaderToolbar` は `HeaderToolbar`、`SlotHeight`・`SlotWidth` は `double`）は、3 つの UI で同じ型です。

## 一部の UI だけにあるメンバー

○ はあるもの、— はないものです。

| メンバー | Avalonia | WinForms | WPF | 内容 |
|---|---|---|---|---|
| `ClickToolbarItem(name)` | — | ○ | ○ | ツールバーのボタンを、名前（`"next"`、`"today"`、ビュー名など）で押したことにする。押せたら `true` |
| `Redraw()` | — | —（`Invalidate()` を使う） | ○ | ビューを描き直す（カスタム描画の内容を変えたあとなど） |
| `CurrentView` | — | — | ○ | 表示中のビューの要素（`FrameworkElement`） |
| `ScrollOffset` / `ScrollOffsetX` | —（ビューの要素にある） | ○（`int`、ピクセル） | —（ビューの要素にある） | スクロール位置。`ScrollOffsetX` はタイムラインの横方向（v1.4 から） |
| `BodyBounds` | — | ○ | — | ビューのうち、スクロールする本体の領域 |
| `DayGridLayout` / `TimeGridLayout` / `ListLayout` / `TimelineLayout` | —（ビューの要素の `Layout`） | ○ | —（ビューの要素の `Layout`） | 表示中のビューの配置の計算結果（そのビューでないときは `null`） |
| `PerformCalendarLayout()` | — | ○ | — | 配置をすぐに計算し直す |
| `ToolbarItemAt(point)` | — | ○ | — | その位置にあるツールバーの項目 |
| `XxxProperty`（`ViewProperty` など） | ○ | — | ○ | バインドやスタイルで使うプロパティの識別子 |
| `CalendarToolbar` クラス | ○ | —（コントロールが自分で描く） | ○ | ツールバーの要素。スタイルを付ける対象になります |
| `ToolbarButton` / `ToolbarStyles` クラス | — | — | ○ | ツールバーのボタンの型と、タイトルのスタイルのキー |
| `Views` 名前空間のビュー（`DayGridView`、`TimeGridView`、`ListView`、`TimelineView`） | ○ | — | ○ | ビューを描く要素。`Layout` と `ScrollOffset` を持ちます |

**WinForms だけにあるメンバー**

```csharp
bool clicked = calendar.ClickToolbarItem("next");    // ツールバーの「次へ」を押したのと同じ
int y = calendar.ScrollOffset;                       // 縦スクロール位置（ピクセル）
int x = calendar.ScrollOffsetX;                      // タイムラインの横スクロール位置（ピクセル、v1.4 から）
Rectangle body = calendar.BodyBounds;                // スクロールする本体の領域
```

**WPF だけにあるメンバー**

```csharp
bool clicked = calendar.ClickToolbarItem("next");    // ツールバーの「次へ」を押したのと同じ（WinForms にもあります）
FrameworkElement view = calendar.CurrentView;        // 表示中のビューの要素
calendar.Redraw();                                   // ビューを描き直す
```

Avalonia 版でツールバーの操作をコードから行うときは、`calendar.Next()`、`calendar.Prev()`、`calendar.GotoToday()`、
`calendar.View = ...` を使います（これらは 3 つの UI で共通です）。

## 通知

コントロールにある通知は次の 8 つで、範囲選択だけ名前が違います。引数の型は、カスタム描画を除いて共通です。

| 通知 | Avalonia | WinForms | WPF | 引数 |
|---|---|---|---|---|
| 表示期間が変わった | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSetEventArgs` |
| 日付のクリック | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` |
| イベントのクリック | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` |
| 移動の確定 | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` |
| リサイズの確定 | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` |
| 範囲選択の確定 | `Select` | `DatesSelected` | `Select` | `SelectEventArgs` |
| リソースの開閉（v1.4 から） | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandEventArgs` |
| カスタム描画 | `CustomDrawEvent` | `CustomDrawEvent` | `CustomDrawEvent` | UI ごとの `EventDrawingEventArgs` |

これ以外の通知（`EventDragStart`、`EventPointerEnter`、`Unselected`、`Loading` など）は、どの UI でも `calendar.Engine` から
受け取ります（[操作](interaction.md)）。Avalonia 版と WPF 版の通知も、ルーティング イベントではなく普通の .NET のイベントです。

最初の `DatesSet` が通知されるタイミングは、UI によって次のとおりです。ハンドラーはそれより前（コンストラクターの中など）で登録してください。

| UI | 最初の `DatesSet` |
|---|---|
| Avalonia | コントロールが画面のツリーに加わったとき |
| WinForms | コントロールのハンドルが作られたとき |
| WPF | コントロールが読み込まれたとき（`Loaded`） |

## カスタム描画の引数

`CustomDrawEvent` の引数 `EventDrawingEventArgs` は、UI ごとの描画の型を使います。`Event`・`Title`・`TimeText`・`IsTimed`・`Handled` は共通です。

| プロパティ | Avalonia | WinForms | WPF |
|---|---|---|---|
| 描画先 | `Context`（`Avalonia.Media.DrawingContext`） | `Graphics`（`System.Drawing.Graphics`） | `Context`（`System.Windows.Media.DrawingContext`） |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` |
| `Background` / `Foreground` | `Avalonia.Media.IBrush` | `System.Drawing.Color` | `System.Windows.Media.Brush` |
| 描き直す方法 | 専用のメソッドなし（イベントを `UpdateEvent` で更新する） | `Invalidate()` | `Redraw()` |

3 つの UI の例は [見た目のカスタマイズ](appearance.md) にあります。

## スタイルと見た目

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| スタイルの読み込み | **必要**。`App.axaml` の `Application.Styles` に `<StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />` を書きます。ないと何も表示されません | 不要 | 不要（自動で読み込まれます） |
| 描画の方法 | テンプレート（ツールバーは Avalonia のボタン）+ 独自描画のビュー | すべて独自描画（子コントロールなし。スクロール バーだけ Windows 標準） | テンプレート（ツールバーは WPF のボタン）+ 独自描画のビュー |
| 配色 | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` |
| テーマの色のブラシ（`EcBorderBrush` など） | コントロールのリソースにあります | — | コントロールのリソースにあります |
| ツールバーのスタイル変更 | セレクター（`Button.ec-button`、`TextBlock.ec-title` など） | —（色はテーマ、文字は `Font`） | `ToolbarButton` のスタイル、`ToolbarStyles.TitleStyleKey` のスタイル |
| フォント | `FontFamily`・`FontSize`（親から継承） | `Font`（親から継承） | `FontFamily`・`FontSize`（`FontSize` の既定は 14） |
| ツールバーを XAML の属性で書く | ○ | — | ○ |

XAML の属性では、ツールバーの左・中央・右を縦線で区切った 1 つの文字列で書きます。

```xml
<cal:EventCalendar HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek" />
```

コードでは、どの UI でも `new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek")` です
（[ビューとナビゲーション](views.md)）。

## 単位

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 座標と大きさ（`Bounds`、スクロール位置、ビューの配置） | DIP（96 DPI での 1 ピクセル）、`double` | ピクセル、`int` | DIP、`double` |
| `SlotHeight` / `SlotWidth` | DIP（画面の拡大率に合わせて大きくなる） | ピクセル（画面の拡大率では変わらない） | DIP |
| `EventDragMinDistance` / `SelectMinDistance` | DIP | ピクセル | DIP |
| 高 DPI | 設定不要 | アプリが高 DPI 対応を宣言していれば、フォントから決まる大きさは追従します | 設定不要 |

高 DPI の詳しい説明は [見た目のカスタマイズ](appearance.md) にあります。

## 入力

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| クリック・ドラッグ・リサイズ・範囲選択 | ○ | ○ | ○ |
| Esc で操作を取り消す | ○ | ○ | ○ |
| ドラッグ中の自動スクロール（`DragScroll`） | ○ | ○ | ○ |
| タイムラインの横スクロール（v1.4 から） | 横スクロール バー | 横スクロール バー、Shift + ホイール | 横スクロール バー |

## デザイナー

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 対応したバージョン | v1.1 から | v1.1 から | v1.3 から |
| 設定する場所 | XAML の属性（プレビューに反映されます） | プロパティ ウィンドウ、スマート タグ（コントロール右上の ▸） | プロパティ ウィンドウ、XAML の属性、右クリック メニュー |
| デザイナー上でビューを切り替える | XAML の `View` 属性 | デザイナー上のツールバーをクリック、スマート タグ | XAML の `View` 属性、プロパティ ウィンドウ |

手順は [デザイナー](designer.md) にあります。

## 関連ページ

- [はじめに（Avalonia）](getting-started-avalonia.md)
- [はじめに（WinForms）](getting-started-winforms.md)
- [はじめに（WPF）](getting-started-wpf.md)
- [操作](interaction.md): 通知の一覧、`Engine` だけにある通知
- [見た目のカスタマイズ](appearance.md): テーマ、色、カスタム描画、フォント、高 DPI
- [リソース](resources.md): `CalendarResources`
- [デザイナー](designer.md)
- [困ったときは](troubleshooting.md)
