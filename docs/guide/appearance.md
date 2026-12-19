# 見た目のカスタマイズ

カレンダーの色（テーマ）、イベントの色、文言、言語、日付の書式、フォントを変える方法と、イベントを自分で描く方法を説明します。

## 最小の例

ダーク テーマにして、日本語で表示します。

**Avalonia・WPF**

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

```xml
<cal:EventCalendar CalendarTheme="Dark" Culture="ja-JP" />
```

**WinForms**

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

`CalendarTheme` は名前空間 `CalendarUI`、`CultureInfo` は `System.Globalization` にあります。

## テーマ

カレンダー全体の配色は `CalendarTheme` で決まります。ライト（`CalendarTheme.Light`、既定）とダーク（`CalendarTheme.Dark`）が
用意されています。ツールバー、ビュー、「+N more」のポップアップのすべてに反映されます。

テーマが塗るのはカレンダーの中だけです。まわり（ウィンドウやフォーム）の色は、アプリの側で合わせます。

**Avalonia**

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
```

Avalonia のウィンドウやほかのコントロールの明暗は、Avalonia 自身の設定（`RequestedThemeVariant`）で切り替えます。
カレンダーのテーマとは連動しないので、両方を設定してください。

**WinForms**

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
// カレンダーの外側（フォーム）の色は自分で合わせます
form.BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);
form.ForeColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Text);
```

WinForms 版のスクロール バーは Windows 標準の部品なので、ダーク テーマでも Windows の配色のままです。

**WPF**

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
// カレンダーの外側（ウィンドウ）の色は自分で合わせます
window.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(calendar.CalendarTheme.Background));
```

### 独自のテーマ

`Light` か `Dark` をもとに、変えたい色だけを `With...` メソッドで指定して新しいテーマを作ります。
メソッドは色ごとにあり（`WithBackground`、`WithEventBackground` など、プロパティ名の前に `With` が付いた名前）、続けて書けます。

```csharp
calendar.CalendarTheme = CalendarTheme.Light
    .WithEventBackground("#2E7D32")    // イベントの既定の色
    .WithTodayBackground("#E8F5E9");   // 今日の背景
```

- `With...` メソッドは C# のどの版でも使えます（.NET Framework のプロジェクトの既定である C# 7.3 を含みます）。
- C# 9 以降を使っているプロジェクトでは、`CalendarTheme.Light with { EventBackground = "#2E7D32" }` と書いても同じです。
- 独自のテーマはコードで設定します。XAML の属性やデザイナーで選べるのは `Light` と `Dark` だけです。
- テーマは作ったあとで書き換えられません。色を変えるときは、新しいテーマを作って `CalendarTheme` に入れ直します。

### テーマの色の一覧

色は `"#RRGGBB"` の形の文字列です。

| プロパティ | 何の色か | Light | Dark |
|---|---|---|---|
| `Background` | カレンダーの背景 | `#FFFFFF` | `#171717` |
| `Text` | 文字 | `#171717` | `#F5F5F5` |
| `Border` | 枠線と格子の線 | `#D4D4D4` | `#404040` |
| `ButtonBackground` | ツールバーのボタンの背景 | `#FFFFFF` | `#171717` |
| `ButtonBorder` | ツールバーのボタンの枠 | `#D4D4D4` | `#404040` |
| `ButtonActiveBackground` | 選択中のボタン（表示中のビューなど）の背景 | `#E5E5E5` | `#262626` |
| `ButtonActiveBorder` | 選択中のボタンの枠 | `#A1A1A1` | `#525252` |
| `TodayBackground` | 今日の背景 | `#FEFCE8` | `#262626` |
| `HighlightBackground` | 強調する日（`HighlightedDates`）の背景 | `#ECFEFF` | `#053345` |
| `EventBackground` | 色を指定していないイベントの背景 | `#51A2FF` | `#51A2FF` |
| `EventText` | 色を指定していないイベントの文字 | `#FFFFFF` | `#FFFFFF` |
| `BackgroundEvent` | 色を指定していない背景イベントの塗り | `#D4D4D4` | `#404040` |
| `BackgroundEventOpacity` | 背景イベントの不透明度（0～1 の数値） | `0.3` | `0.5` |
| `NowIndicator` | 現在時刻の線（`NowIndicator`） | `#FB2C36` | `#FB2C36` |
| `PopupBackground` | 「+N more」のポップアップの背景 | `#FFFFFF` | `#171717` |
| `OtherMonthOpacity` | 月表示で、ほかの月の日付の数字の不透明度（0～1 の数値） | `0.3` | `0.3` |

### ブラシのリソース（Avalonia・WPF）

Avalonia 版と WPF 版では、テーマの色のうちツールバーと枠に使うものが、コントロールのリソースにブラシとして入っています。
テーマを変えるとブラシも入れ替わります。カレンダーの中の要素に付けるスタイルから、`DynamicResource` で参照できます。

| リソースのキー | もとのテーマの色 |
|---|---|
| `EcBackgroundBrush` | `Background` |
| `EcTextBrush` | `Text` |
| `EcBorderBrush` | `Border` |
| `EcButtonBackgroundBrush` | `ButtonBackground` |
| `EcButtonBorderBrush` | `ButtonBorder` |
| `EcButtonActiveBackgroundBrush` | `ButtonActiveBackground` |
| `EcButtonActiveBorderBrush` | `ButtonActiveBorder` |

ツールバーのタイトルの文字を小さくする例です。

**Avalonia**（`App.axaml`。カレンダーのスタイルの読み込みより後に書きます）

```xml
<!-- App.axaml -->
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

Avalonia 版のツールバーの要素には、次のクラスが付いています。

| 要素 | クラス |
|---|---|
| タイトル（`TextBlock`） | `ec-title` |
| ボタン（`Button`） | `ec-button` と `ec-<名前>`（`ec-today`、`ec-prev`、`ec-timeGridWeek` など） |
| ボタンのまとまりの中での位置 | `first` / `middle` / `last` |
| 選択中のボタン | `active` |

**WPF**（カレンダーを置いたウィンドウの `Window.Resources`）

```xml
<!-- MainWindow.xaml: xmlns:cal="urn:calendarui-wpf" -->
<Window.Resources>
  <Style x:Key="{x:Static cal:ToolbarStyles.TitleStyleKey}" TargetType="TextBlock">
    <Setter Property="FontSize" Value="18" />
    <Setter Property="Foreground" Value="{DynamicResource EcTextBrush}" />
  </Style>
</Window.Resources>
```

WPF 版のタイトルは `ToolbarStyles.TitleStyleKey` をキーとするスタイル、ボタンは `ToolbarButton` 型のスタイルで表示されます。

WinForms 版はすべて自前で描画しているので、スタイルはありません。色はテーマ、文字はコントロールの `Font` で決まります。

## イベントの色

### イベントごとの色

`EventInput` の `Color`（背景色）と `TextColor`（文字色）で指定します。`BackgroundColor` は `Color` と同じ意味で、
両方あれば `BackgroundColor` が使われます。

```csharp
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "設計レビュー",
    Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 30, 0),
    Color = "#6C5CE7",          // 背景色（BackgroundColor と同じ）
    TextColor = "#FFFFFF",      // 文字色
});
```

色は `"#RRGGBB"` の形か、`"red"` のような色の名前で書きます。読み取れない文字列のときは、テーマの色で表示されます。

### 既定の色（EventColor / EventTextColor）

色を指定していないイベントの色は、`EventColor`（背景）と `EventTextColor`（文字）で変えられます。
コントロールのプロパティの型が UI によって違います。

**Avalonia・WPF**（文字列）

```csharp
calendar.EventColor = "#00897B";       // CSS の色の文字列
calendar.EventTextColor = "white";
calendar.SelectBackgroundColor = "#FFB300";
```

```xml
<cal:EventCalendar EventColor="#00897B" EventTextColor="white" />
```

**WinForms**（`System.Drawing.Color`）

```csharp
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);   // System.Drawing.Color
calendar.EventTextColor = Color.White;
calendar.SelectBackgroundColor = Color.Orange;
calendar.EventColor = Color.Empty;                        // 指定を取り消す
```

- Avalonia と WPF では、空の文字列か `null` で指定を取り消します。WinForms では `Color.Empty` です。
- WinForms の `Color` の透明度（アルファ）は使われません。
- `SelectBackgroundColor` は範囲選択の色です（薄くして塗られます）。指定しなければ、テーマの `EventBackground` が使われます。
- どの UI でも、`calendar.Engine.SetOptions(o => o.EventColor = "#00897B")` のように文字列で設定することもできます。
  `EventBackgroundColor` オプション（`EventColor` より優先）は、この方法でだけ設定できます。

### 色が決まる順序

イベントの背景色は、次の順に探して最初に見つかったものになります。文字色も同じ順です（`EventColor` に当たるものはありません）。

1. イベントの `BackgroundColor`（または `Color`）
2. イベントが属するリソースの `EventBackgroundColor`（v1.4 から。[リソース](resources.md)）
3. オプション `EventBackgroundColor`
4. オプション `EventColor`
5. テーマの `EventBackground`

## 言語と地域（Culture）

`Culture` で、文言の言語と日付の書式を決めます。指定しなければ、アプリの現在のカルチャ（`CultureInfo.CurrentCulture`）です。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
calendar.FirstDay = DayOfWeek.Monday;
```

- 文言は英語と日本語を内蔵しています。カルチャの言語が日本語（`ja`）なら日本語、それ以外は英語になります。
  ほかの言語にしたいときは、次の節の方法で文言を置き換えます。
- 日付と時刻の書式は、どのカルチャでもそのカルチャの書式から作られます（曜日名、月名、12 時間制か 24 時間制かなど）。
- 週の始まりの曜日はカルチャからは決まりません。既定は日曜で、`FirstDay` で変えます。

## 文言

ボタンや見出しの文字は、次のオプションで置き換えます。`AllDayContent` と `NoEventsContent` はコントロールのプロパティにも
あります。それ以外は `calendar.Engine.SetOptions(o => ...)` で設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    // ボタンの文字。キーは today / ビュー名 など
    o.ButtonText = new Dictionary<string, string>
    {
        ["today"] = "本日",
        [BuiltInViews.DayGridMonth] = "月",
        [BuiltInViews.TimeGridWeek] = "週",
        [BuiltInViews.ListWeek] = "一覧",
    };
    o.Icons = new Dictionary<string, string> { ["prev"] = "◀", ["next"] = "▶" };
    o.AllDayContent = "終日";
    o.NoEventsContent = "この期間に予定はありません";
    o.MoreLinkContent = count => $"ほか {count} 件";
});
```

| オプション | 型 | 内容 | 内蔵の文言（英語 / 日本語） |
|---|---|---|---|
| `ButtonText` | `IReadOnlyDictionary<string, string>` | ツールバーのボタンの文字。キーは下の表 | 下の表 |
| `Icons` | `IReadOnlyDictionary<string, string>` | 前後ボタンなどに表示する記号。キーは下の表 | 下の表 |
| `AllDayContent` | `string` | 時間グリッドの終日の段の見出し | All-day / 終日 |
| `NoEventsContent` | `string` | リスト表示で予定がないときの文字 | No events / 予定はありません |
| `MoreLinkContent` | `Func<int, string>` | 「+N more」のリンクの文字（引数は隠れている件数） | +N more / 他 N 件 |

`ButtonText` と `Icons` は、指定したキーだけが置き換わります。指定しなかったものは内蔵の文言のままです。

**`ButtonText` のキー**

| キー | 何の文字か | 内蔵の文言（英語 / 日本語） |
|---|---|---|
| `today` | 「今日」ボタン | Today / 今日 |
| ビュー名（`dayGridMonth`、`timeGridWeek` など） | そのビューへ切り替えるボタン | ビューの期間の名前: Day・Week・Month・Year / 日・週・月・年 |
| `prev` / `next` | 前後ボタンのツールチップ | Previous week・Next week など / 前の週・次の週 など（表示中のビューの期間による） |
| `expand` / `collapse` | リソース タイムラインの開閉ボタンのツールチップ（v1.4 から） | Expand・Collapse / 展開・折りたたむ |

ビューのボタンの内蔵の文言は期間の名前なので、`timeGridWeek` と `listWeek` のように期間が同じビューを並べると、
どちらも「Week」（「週」）になります。その場合は `ButtonText` で名前を付けてください。

**`Icons` のキー**

| キー | 何の記号か | 既定 |
|---|---|---|
| `prev` / `next` | 前後ボタン | `‹` / `›` |
| `expand` / `collapse` | リソース タイムラインの開閉ボタン（v1.4 から） | `+` / `−` |

ツールバーに自分のボタンを足す方法（`CustomButtons`）は、[ビューとナビゲーション](views.md) にあります。

## 日付の書式

タイトルや見出しの日付・時刻の書き方は、`DateFormat` 型のオプションで変えます。どれもコントロールのプロパティにはないので、
`calendar.Engine.SetOptions(o => ...)` で設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    // .NET の書式文字列（文字列から DateFormat へ暗黙に変換されます）
    o.DayHeaderFormat = "M/d (ddd)";
    o.EventTimeFormat = "H:mm";
    o.SlotLabelFormat = "H:mm";

    // 関数で作る
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day.ToString());
    o.ListDayFormat = DateFormat.FromFunc((date, culture) => date.ToString("M月d日 (ddd)", culture));

    // 期間（開始と終了）から作る。タイトルの終了日は期間の最後の日です
    o.TitleFormat = DateFormat.FromRangeFunc((start, end, culture) =>
        start == end ? start.ToString("yyyy/M/d", culture) : $"{start:yyyy/M/d} - {end:M/d}");
});
```

### DateFormat の作り方

| 作り方 | 内容 |
|---|---|
| 文字列をそのまま代入 / `DateFormat.FromPattern("M/d (ddd)")` | .NET の日付の書式文字列。曜日名などは `Culture` の言語で出ます |
| `DateFormat.FromFunc(date => ...)` | 日付から文字列を作る関数（`Func<DateTime, string>`） |
| `DateFormat.FromFunc((date, culture) => ...)` | 日付とカレンダーの `Culture` から作る関数 |
| `DateFormat.FromRangeFunc((start, end, culture) => ...)` | 開始と終了の 2 つから作る関数（タイトル、イベントの時刻） |
| `DateFormat.MediumDateRange` などの静的プロパティ | 内蔵の書式（既定値に使われているもの） |

タイトル（`TitleFormat`）とイベントの時刻（`EventTimeFormat`）は、開始と終了の 2 つを書式にかけます。
`FromRangeFunc` 以外で作った書式では、開始と終了をそれぞれ書式にかけて「 – 」（日本語では「～」）でつなぎます。
2 つが同じ文字列になるときは 1 つだけ出ます。たとえば月表示のタイトルに `"yyyy年M月"` を指定すると、「2026年12月」になります。

### 書式のオプション

既定の表示は、カルチャが `en-US` のときと `ja-JP` のときの例です。

| オプション | どこの文字か | 既定の表示（en-US / ja-JP） |
|---|---|---|
| `TitleFormat` | ツールバーのタイトル | 週: `Dec 6 – 12, 2026` / `2026年12月6日～12日`、月: `December 2026` / `2026年12月`、日: `December 10, 2026` / `2026年12月10日`、年: `2026` / `2026年` |
| `DayHeaderFormat` | 日の列の見出し | 週: `Thu, 12/10` / `12/10(木)`、月: `Thu` / `木`、日: `Thursday` / `木曜日`、タイムラインの月・年: `10 Thu` / `10日(木)` |
| `DayCellFormat` | 月表示などの日のマスの日付 | `10` / `10日` |
| `DayPopoverFormat` | 「+N more」のポップアップのタイトル | `December 10, 2026` / `2026年12月10日` |
| `EventTimeFormat` | イベントの時刻 | `10:00 AM`、終了付きは `10:00 – 11:30 AM` / `10:00`、終了付きは `10:00～11:30` |
| `SlotLabelFormat` | 時間グリッドとタイムラインの時刻の目盛り | `10:00 AM` / `10:00` |
| `ListDayFormat` | リスト表示の日の見出しの左側 | `Thursday` / `木曜日` |
| `ListDaySideFormat` | リスト表示の日の見出しの右側 | `December 10, 2026` / `2026年12月10日` |
| `MonthHeaderFormat` | タイムラインの月・年表示の月の段（v1.4 から） | `December` / `12月` |

- `TitleFormat` と `DayHeaderFormat` の既定はビューによって違います（上の表の「週」「月」「日」）。オプションを設定すると、
  すべてのビューがその書式になります。ビューごとに変えたいときは、次の節の方法を使います。
- イベントの時刻に終了を出すかどうかは、`DisplayEventEnd` オプションで決まります（時間グリッドとリストでは出し、
  日のマスとタイムラインでは出しません）。

### ビューごとに書式を変える

`Views[ビュー名]` に設定すると、そのビューだけに効きます（書式に限らず、どのオプションでも同じです。[オプション](options.md)）。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("yyyy年M月"));
    o.Views[BuiltInViews.TimeGridDay].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("M月d日 (dddd)"));
});
```

## イベントの文字を変える（EventContent）

イベントに表示する文字（時刻とタイトル）を、自分で作った 1 つの文字列に置き換えます。色や形はそのままで、文字だけを変えたいときに使います。

```csharp
calendar.Engine.SetOptions(o => o.EventContent = info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? $"{info.TimeText} {info.Event.Title} @{info.Event.ExtendedProps["room"]}"
        : null);   // null を返したイベントは既定の表示（時刻とタイトル）
```

| 引数（`EventContentInfo`） | 内容 |
|---|---|
| `Event` | 表示するイベント（`CalendarEvent`） |
| `TimeText` | `EventTimeFormat` で書式にかけた時刻。終日のイベントでは空の文字列 |
| `View` | 表示中のビュー。`View.Type` でビューごとに文字を変えられます |

すべてのビュー（リスト表示を含む）に効きます。文字列を返すと時刻は別には表示されないので、必要なら上の例のように
`info.TimeText` を自分で入れます。

## イベントを自分で描く（CustomDrawEvent）

文字だけでなく、イベントの見た目そのものを変えたいときは、`CustomDrawEvent` で自分で描きます。イベントが描かれる直前に
通知されるので、渡された領域（`Bounds`）の中に描いて `e.Handled = true` にします。`Handled` を `true` にしなかった
イベントは、いつもどおりに描かれます。

次の例は、`ExtendedProps` に `important` というキーを持つイベントだけを、金色の地に「★」付きで描きます。
引数の型と描き方が UI によって違います。

### Avalonia

`e.Context` は Avalonia の `DrawingContext`、`e.Bounds` は `Rect` です。

```csharp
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

### WinForms

`e.Graphics` は `System.Drawing.Graphics`、`e.Bounds` は `Rectangle` です。

```csharp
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

### WPF

`e.Context` は WPF の `DrawingContext`、`e.Bounds` は `Rect` です。

```csharp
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

### 引数（EventDrawingEventArgs）

引数の型の名前は 3 つの UI で同じ `EventDrawingEventArgs` ですが、それぞれの UI の名前空間にある別の型です。

| プロパティ | Avalonia | WinForms | WPF | 内容 |
|---|---|---|---|---|
| 描画先 | `Context`（`Avalonia.Media.DrawingContext`） | `Graphics`（`System.Drawing.Graphics`） | `Context`（`System.Windows.Media.DrawingContext`） | ここに描きます |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` | イベントの領域（描画先の座標） |
| `Event` | `CalendarEvent` | `CalendarEvent` | `CalendarEvent` | 描くイベント |
| `Title` | `string` | `string` | `string` | タイトル（`EventContent` を設定していればその文字列） |
| `TimeText` | `string` | `string` | `string` | 書式にかけた時刻（終日のイベントと、`EventContent` が文字列を返したときは空） |
| `Background` | `IBrush` | `Color` | `Brush` | 既定の描画が使う背景色（「色が決まる順序」で決まった色） |
| `Foreground` | `IBrush` | `Color` | `Brush` | 既定の描画が使う文字色 |
| `IsTimed` | `bool` | `bool` | `bool` | 時間グリッドの時間枠に置かれる縦長の箱なら `true`。日のマス・終日の段・ポップアップ・タイムラインの横長の帯なら `false` |
| `Handled` | `bool` | `bool` | `bool` | `true` にすると既定の描画をしません |

- 通知されるのは、日のマス、時間グリッド（終日の段と時間枠）、「+N more」のポップアップ、タイムラインのイベントです。
  リスト表示の行と背景イベントは対象外です。
- 1 つのイベントが週をまたぐなどして複数の部分に分かれるときは、部分ごとに通知されます。
- ドラッグ中のプレビューと、元の位置に薄く残るイベントでも通知されます。Avalonia と WPF では、描いたものが自動で薄くなります。
  WinForms では、薄くした色が `Background` と `Foreground` に入っています。
- 描画のたびに呼ばれるので、中で重い処理をしないでください。

### 描く内容を変えたら描き直す

`CustomDrawEvent` の中で使っている自分のデータ（選択中の項目など）を変えたときは、カレンダーを描き直します。

| UI | 描き直す方法 |
|---|---|
| Avalonia | 専用のメソッドはありません。描画に使う値はイベントの `ExtendedProps` などに持たせ、`UpdateEvent` でイベントを更新すると描き直されます |
| WinForms | `calendar.Invalidate();` |
| WPF | `calendar.Redraw();` |

## フォントと大きさ

### フォント

文字のフォントは、それぞれの UI の普通のやり方で指定します。行やマスの高さは、フォントの大きさから決まります。

**Avalonia**

```csharp
calendar.FontFamily = new FontFamily("Yu Gothic UI");
calendar.FontSize = 13;
```

指定しなければ、親（ウィンドウ）のフォントを引き継ぎます。XAML では `<cal:EventCalendar FontFamily="Yu Gothic UI" FontSize="13" />` です。

**WinForms**

```csharp
calendar.Font = new Font("Yu Gothic UI", 10f);
```

指定しなければ、親（フォーム）の `Font` を引き継ぎます。

**WPF**

```csharp
calendar.FontFamily = new FontFamily("Yu Gothic UI");
calendar.FontSize = 13;
```

WPF 版の `FontSize` の既定は 14 です。`FontFamily` は、指定しなければ親（ウィンドウ）のものを引き継ぎます。

| 文字 | Avalonia・WPF | WinForms |
|---|---|---|
| 見出し、日付、時刻の目盛り | コントロールの `FontSize` | コントロールの `Font` |
| イベントの文字、週番号 | `FontSize` の 0.85 倍 | `Font` の 0.85 倍 |
| ツールバーのタイトル | 22（スタイルで変更。「ブラシのリソース」の例） | `Font` の 1.57 倍の太字 |

### スロットの大きさ

時間グリッドの 1 スロット（既定 30 分）の高さは `SlotHeight`、タイムラインの 1 スロットの幅は `SlotWidth`（v1.4 から）で変えます。
どちらも 3 つの UI でコントロールのプロパティです。

```csharp
calendar.SlotHeight = 32;   // 時間グリッドの 1 スロットの高さ（既定 24）
calendar.SlotWidth = 48;    // タイムラインの 1 スロットの幅（既定 32、v1.4 から）
```

単位は、Avalonia と WPF では DIP（96 DPI での 1 ピクセル。画面の拡大率に合わせて大きくなります）です。
WinForms ではピクセル数そのもので、画面の拡大率が高くても自動では大きくなりません。高 DPI の画面で使うときは、
`calendar.DeviceDpi / 96.0` を掛けた値を設定してください。

スロットの長さ（`SlotDuration`）や表示する時間帯（`SlotMinTime` / `SlotMaxTime`）は、[ビューとナビゲーション](views.md) を見てください。

### 高 DPI

- **Avalonia・WPF**: 配置は DIP で行うので、特別な設定は要りません。
- **WinForms**: フォントと、フォントから決まる行の高さ・余白は、コントロールの DPI（`DeviceDpi`）に合わせて大きくなります。
  DPI が変わったとき（別のモニターへ移したときなど）は配置し直します。ただし、アプリ自体が高 DPI 対応を宣言している必要があります。
  サンプル アプリ（`samples/CalendarUI.Samples.WinForms`）は、`App.config` に次の設定を書き、`app.manifest` で Windows 10 対応を
  宣言しています。

  ```xml
  <!-- App.config の <configuration> の中 -->
  <System.Windows.Forms.ApplicationConfigurationSection>
    <add key="DpiAwareness" value="PerMonitorV2" />
  </System.Windows.Forms.ApplicationConfigurationSection>
  ```

## 関連ページ

- [オプション](options.md): 設定方法と、全オプションの型・既定値
- [ビューとナビゲーション](views.md): ツールバー、`CustomButtons`、スロットの設定
- [リソース](resources.md): リソースごとの色
- [デザイナー](designer.md): デザイナーや XAML でテーマや色を設定する
- [UI による違い](ui-differences.md): 色の型やカスタム描画の引数など、UI による違いの一覧
