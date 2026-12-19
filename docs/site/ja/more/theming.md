# テーマと見た目

カレンダーの見た目についてのリファレンスです。テーマとその色、独自のテーマ、ツールバーのブラシとスタイル、フォント、
スロットの大きさ、高 DPI、イベントを自分で描く方法を説明します。

関連する 3 つの話題は、別のページにあります。イベントごとの色（[イベントの色](../examples/event-colors.md)）、
言語と文言（[言語と地域](../examples/locale.md)）、日付の書き方（[日付の書式](../reference/date-format-object.md)）です。

## テーマ

カレンダー全体の配色は、`CalendarTheme`（名前空間 `CalendarUI`）で決まります。既定のライト（`CalendarTheme.Light`）と、
ダーク（`CalendarTheme.Dark`）が用意されています。テーマは、ツールバー、ビュー、「+N more」のポップアップに反映されます。

プロパティの名前は、3 つの UI とも `CalendarTheme` です。

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
```

Avalonia と WPF では、XAML で名前を書いて設定できます。

```xml
<cal:EventCalendar CalendarTheme="Dark" />
```

![ダーク テーマ](/images/ja/dark-theme.png)

テーマが塗るのは、カレンダーの中だけです。まわり（ウィンドウやフォーム）の色は、アプリの側で合わせます。

::: code-group

```csharp [Avalonia]
calendar.CalendarTheme = CalendarTheme.Dark;
// ウィンドウやほかのコントロールの明暗は、Avalonia 自身の設定です
Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
```

```csharp [WinForms]
calendar.CalendarTheme = CalendarTheme.Dark;
// カレンダーの外側（フォーム）の色は自分で合わせます
form.BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);
form.ForeColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Text);
```

```csharp [WPF]
calendar.CalendarTheme = CalendarTheme.Dark;
// カレンダーの外側（ウィンドウ）の色は自分で合わせます
window.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(calendar.CalendarTheme.Background));
```

:::

- Avalonia では、カレンダーのテーマと Avalonia のテーマ（`RequestedThemeVariant`）は連動しません。両方を設定してください。
- WinForms のスクロール バーは Windows 標準の部品なので、ダーク テーマでも Windows の配色のままです。
- `CalendarTheme` に `null` を設定すると、Avalonia と WPF ではライト テーマになり、WinForms では `ArgumentNullException` に
  なります。

## テーマの色

テーマには 16 個の値があります。14 個は `"#RRGGBB"` の形の文字列で書く色、2 個は 0 から 1 の不透明度です。

| プロパティ | 何の色か | Light | Dark |
|---|---|---|---|
| `Background` | カレンダーの背景 | `#FFFFFF` | `#171717` |
| `Text` | 文字 | `#171717` | `#F5F5F5` |
| `Border` | 枠線と格子の線 | `#D4D4D4` | `#404040` |
| `ButtonBackground` | ツールバーのボタンの背景 | `#FFFFFF` | `#171717` |
| `ButtonBorder` | ツールバーのボタンの枠 | `#D4D4D4` | `#404040` |
| `ButtonActiveBackground` | 選択中のボタン（表示中のビューのボタンなど）の背景 | `#E5E5E5` | `#262626` |
| `ButtonActiveBorder` | 選択中のボタンの枠 | `#A1A1A1` | `#525252` |
| `TodayBackground` | 今日の背景 | `#FEFCE8` | `#262626` |
| `HighlightBackground` | 強調する日（オプション `HighlightedDates`）の背景 | `#ECFEFF` | `#053345` |
| `EventBackground` | 色を指定していないイベントの背景 | `#51A2FF` | `#51A2FF` |
| `EventText` | 文字色を指定していないイベントの文字 | `#FFFFFF` | `#FFFFFF` |
| `BackgroundEvent` | 色を指定していない背景イベントの塗り | `#D4D4D4` | `#404040` |
| `BackgroundEventOpacity` | 背景イベントの不透明度（0～1 の数値） | `0.3` | `0.5` |
| `NowIndicator` | 現在時刻の線（オプション `NowIndicator`） | `#FB2C36` | `#FB2C36` |
| `PopupBackground` | 「+N more」のポップアップの背景 | `#FFFFFF` | `#171717` |
| `OtherMonthOpacity` | 月のビューで、ほかの月の日付の数字の不透明度（0～1 の数値） | `0.3` | `0.3` |

## 独自のテーマ

`Light` か `Dark` をもとに、変えたい色だけを `With...` メソッドで指定します。メソッドは表のプロパティごとにあり
（`WithBackground`、`WithEventBackground`、`WithTodayBackground` など）、どれも新しいテーマを返すので、続けて書けます。

```csharp
calendar.CalendarTheme = CalendarTheme.Light
    .WithEventBackground("#2E7D32")    // イベントの既定の色
    .WithTodayBackground("#E8F5E9");   // 今日の背景
```

![イベントを緑にした独自のテーマ](/images/ja/custom-theme.png)

- `With...` メソッドは v1.4 から使えます。C# のどの版でも使えます（.NET Framework のプロジェクトの既定である C# 7.3 を
  含みます）。
- C# 9 以降を使っているプロジェクトでは、`CalendarTheme.Light with { EventBackground = "#2E7D32" }` と書いても同じです。
- テーマは、作った後は書き換えられません。後から色を変えるときは、新しいテーマを作って `CalendarTheme` に入れ直します。
- 色の `With...` メソッドに `null` を渡すと、`ArgumentNullException` になります。
- 独自のテーマは、コードで設定します。XAML とデザイナーで選べるのは `Light` と `Dark` だけです。

ダークをもとに、色合いを変えたテーマを作る例です。

```csharp
CalendarTheme midnight = CalendarTheme.Dark
    .WithBackground("#0B1220")
    .WithPopupBackground("#0B1220")
    .WithButtonBackground("#0B1220")
    .WithBorder("#24304A")
    .WithButtonBorder("#24304A")
    .WithTodayBackground("#16213A")
    .WithEventBackground("#7C4DFF")
    .WithBackgroundEventOpacity(0.4);

calendar.CalendarTheme = midnight;
```

## イベントの色

テーマの色は、自分の色を持たないイベントに使われます。イベントとテーマの間には、色を決める場所がほかにもあります。
次の順に探して、最初に見つかったものが使われます。

1. イベントの `BackgroundColor`（または `Color`）
2. イベントが属するリソースの `EventBackgroundColor`（v1.4 から）
3. オプション `EventBackgroundColor`
4. オプション `EventColor`
5. テーマの `EventBackground`

文字色も同じ順です（`TextColor`、リソースの `EventTextColor`、オプション `EventTextColor`、テーマの `EventText`）。

`EventColor`・`EventTextColor`・`SelectBackgroundColor` は、コントロールのプロパティです。型が UI によって違います。

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";          // CSS の色の文字列
calendar.EventTextColor = "white";
calendar.SelectBackgroundColor = "#FFB300";
calendar.EventColor = null;               // テーマの色に戻す
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);   // System.Drawing.Color
calendar.EventTextColor = Color.White;
calendar.SelectBackgroundColor = Color.Orange;
calendar.EventColor = Color.Empty;                        // テーマの色に戻す
```

```csharp [WPF]
calendar.EventColor = "#00897B";          // CSS の色の文字列
calendar.EventTextColor = "white";
calendar.SelectBackgroundColor = "#FFB300";
calendar.EventColor = null;               // テーマの色に戻す
```

:::

- WinForms の `Color` の透明度（アルファ）は使われません。
- `SelectBackgroundColor` は、選択した範囲の色です（薄くして塗られます）。指定しなければ、テーマの `EventBackground` が
  使われます。
- どの UI でも、`calendar.Engine.SetOptions(o => o.EventColor = "#00897B")` のように文字列で設定することもできます。
  オプション `EventBackgroundColor` は、この方法でだけ設定できます。

## ブラシのリソース

Avalonia と WPF では、テーマの色のうちツールバーと枠に使うものが、コントロールのリソースにブラシとしても入っています。
テーマを変えると、ブラシも入れ替わります。カレンダーの中の要素に付けるスタイルから、`DynamicResource` で参照できます。
WinForms には、こうしたリソースはありません。

| リソースのキー | テーマの色 |
|---|---|
| `EcBackgroundBrush` | `Background` |
| `EcTextBrush` | `Text` |
| `EcBorderBrush` | `Border` |
| `EcButtonBackgroundBrush` | `ButtonBackground` |
| `EcButtonBorderBrush` | `ButtonBorder` |
| `EcButtonActiveBackgroundBrush` | `ButtonActiveBackground` |
| `EcButtonActiveBorderBrush` | `ButtonActiveBorder` |

## ツールバーのスタイル

ツールバーのタイトルの文字を小さくする例です。

::: code-group

```xml [Avalonia (.axaml)]
<!-- App.axaml: カレンダーの StyleInclude より後に書きます -->
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
    <Style Selector="cal|CalendarToolbar TextBlock.ec-title">
      <Setter Property="FontSize" Value="18" />
      <Setter Property="Foreground" Value="{DynamicResource EcTextBrush}" />
    </Style>
  </Application.Styles>
</Application>
```

```csharp [WinForms]
// スタイルはありません。コントロールがすべて自分で描きます。
// 色はテーマ、文字はコントロールの Font で決まります。
calendar.Font = new Font("Yu Gothic UI", 9f);
```

```xml [WPF (.xaml)]
<!-- MainWindow.xaml（xmlns:cal="urn:calendarui-wpf"）: カレンダーを置いたウィンドウの Window.Resources に書きます -->
<Window.Resources>
  <Style x:Key="{x:Static cal:ToolbarStyles.TitleStyleKey}" TargetType="TextBlock">
    <Setter Property="FontSize" Value="18" />
    <Setter Property="Foreground" Value="{DynamicResource EcTextBrush}" />
  </Style>
</Window.Resources>
```

:::

**Avalonia。** ツールバーは `CalendarToolbar` で、中のボタンは普通の Avalonia のボタンです。要素には次のクラスが付いています。

| 要素 | クラス |
|---|---|
| タイトル（`TextBlock`） | `ec-title` |
| ボタン（`Button`） | `ec-button` と `ec-<名前>`（`ec-today`、`ec-prev`、`ec-timeGridWeek` など） |
| ボタンのまとまりの中での位置 | `first` / `middle` / `last` |
| 選択中のボタン | `active` |

**WPF。** タイトルは `ToolbarStyles.TitleStyleKey` をキーとするスタイルで表示されます。ボタンは `ToolbarButton` 型なので、
この型を対象にスタイルを書けます。

**WinForms。** スタイルを付けるものはありません。ツールバーの大きさは、コントロールの `Font` に合わせて決まります。

ツールバーに並べるものを変える方法と、ツールバーを隠す方法は、[ツールバーのボタン](../examples/toolbar-buttons.md) に
あります。

## フォント

フォントは、それぞれの UI の普通のやり方で指定します。行やマスの高さは、フォントの大きさから決まります。

::: code-group

```csharp [Avalonia]
calendar.FontFamily = new FontFamily("Yu Gothic UI");
calendar.FontSize = 13;
```

```csharp [WinForms]
calendar.Font = new Font("Yu Gothic UI", 10f);
```

```csharp [WPF]
calendar.FontFamily = new FontFamily("Yu Gothic UI");
calendar.FontSize = 13;
```

:::

- Avalonia: 指定しなければ、親（ウィンドウ）のフォントを引き継ぎます。XAML では
  `<cal:EventCalendar FontFamily="Yu Gothic UI" FontSize="13" />` です。
- WinForms: 指定しなければ、親（フォーム）の `Font` を引き継ぎます。
- WPF: コントロールの `FontSize` の既定は 14 です。`FontFamily` は親から引き継ぎます。

| 文字 | Avalonia・WPF | WinForms |
|---|---|---|
| 見出し、日付、時刻の目盛り | コントロールの `FontSize` | コントロールの `Font` |
| イベントの文字、週番号 | `FontSize` の 0.85 倍 | `Font` の 0.85 倍 |
| ツールバーのタイトル | 22（スタイルで変更します。上の例） | `Font` の 1.57 倍の太字 |

## スロットの大きさ

`SlotHeight` は時間グリッドの 1 スロット（既定 30 分）の高さ、`SlotWidth` はタイムラインの日・週のビューの 1 スロットの幅
（v1.4 から）です。どちらも、3 つの UI でコントロールのプロパティです。

```csharp
calendar.SlotHeight = 32;   // 時間グリッドの 1 スロットの高さ（既定 24）
calendar.SlotWidth = 48;    // タイムラインの 1 スロットの幅（既定 32、v1.4 から）
```

単位は、Avalonia と WPF では DIP（96 DPI での 1 ピクセル。画面の拡大率に合わせて大きくなります）です。WinForms では
ピクセル数そのもので、自動では大きくなりません。高 DPI の画面では、`calendar.DeviceDpi / 96.0` を掛けた値を設定してください。

## 高 DPI

- **Avalonia・WPF**: 配置はすべて DIP で行います。設定は要りません。
- **WinForms**: フォントと、フォントから決まる行の高さ・余白は、コントロールの DPI（`DeviceDpi`）に合わせて大きくなります。
  DPI が変わったとき（ウィンドウを別のモニターへ移したときなど）は、配置し直します。ただし、アプリ自体が高 DPI 対応を
  宣言している必要があります。サンプル アプリ（`samples/CalendarUI.Samples.WinForms`）は、`App.config` に次の設定を書き、
  `app.manifest` で Windows 10 対応を宣言しています。

  ```xml
  <!-- App.config の <configuration> の中 -->
  <System.Windows.Forms.ApplicationConfigurationSection>
    <add key="DpiAwareness" value="PerMonitorV2" />
  </System.Windows.Forms.ApplicationConfigurationSection>
  ```

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 座標と大きさ（`Bounds`、スクロール位置） | DIP、`double` | ピクセル、`int` | DIP、`double` |
| `SlotHeight` / `SlotWidth` | DIP | ピクセル | DIP |
| `EventDragMinDistance` / `SelectMinDistance` | DIP | ピクセル | DIP |

## イベントの文字を変える

形や色はそのままで、イベントの文字だけを変えたいときは、オプション `EventContent` を使います。関数が返した 1 つの文字列が、
時刻とタイトルの代わりに表示されます。`null` を返したイベントは、既定の表示のままです。

```csharp
calendar.Engine.SetOptions(o => o.EventContent = info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? info.TimeText + " " + info.Event.Title + " @" + info.Event.ExtendedProps["room"]
        : null);
```

引数（`EventContentInfo`）には、`Event`、`TimeText`（書式にかけた時刻。終日のイベントでは空）、`View` があります。
このオプションは、リストのビューを含むすべてのビューに効きます。

## イベントを自分で描く

文字を変えるだけでは足りないときは、通知 `CustomDrawEvent` の中でイベントを自分で描きます。イベントが描かれる直前に
通知されるので、`e.Bounds` の中に描いて `e.Handled = true` にします。`Handled` を `true` にしなかったイベントは、
いつもどおりに描かれます。

引数は UI ごとの `EventDrawingEventArgs` なので、描くコードは UI によって違います。Avalonia では `DrawingContext` とブラシ、
WinForms では `Graphics` と色、WPF では `DrawingContext` とブラシを使います。メンバーの一覧と UI ごとの例は、
[通知](../reference/notifications.md#customdrawevent) にあります。

- 通知されるのは、日のマス、時間グリッド（終日の段と時間枠）、「+N more」のポップアップ、タイムラインのイベントです。
  リストのビューの行と背景イベントは対象外です。
- 1 つのイベントが週をまたぐなどして複数の部分に分かれるときは、部分ごとに通知されます。
- ドラッグ中のプレビューと、元の位置に薄く残るイベントでも通知されます。Avalonia と WPF では、描いたものが自動で薄くなります。
  WinForms では、薄くした色が `Background` と `Foreground` に入っています。
- ハンドラーは描画のたびに呼ばれます。中で重い処理をしないでください。

ハンドラーが使っているデータを変えたときは、カレンダーを描き直す必要があります。

| UI | 描き直す方法 |
|---|---|
| Avalonia | 専用のメソッドはありません。値をイベント（`ExtendedProps`）に持たせ、`UpdateEvent` でイベントを更新します |
| WinForms | `calendar.Invalidate();` |
| WPF | `calendar.Redraw();` |

## 関連ページ

- [チュートリアル: テーマと言語](../tutorial/08-appearance.md)
- [ダーク テーマと独自のテーマ](../examples/dark-theme.md)、[イベントの色](../examples/event-colors.md)、
  [イベントの表示を変える](../examples/custom-event-content.md)
- [オプション: ロケールと書式](../options/locale-formats.md)
- [デザイナー](designer.md): デザイナーでテーマや色を設定する
- [UI による違い](ui-differences.md)
