# ダーク テーマと独自のテーマ

カレンダーをダーク テーマに切り替え、ウィンドウも同じ色にします。そのあと、ダーク テーマを元に自分のテーマを作ります。
アプリにダーク モードや独自の配色があるときに使います。

![ダーク テーマの週ビュー](/images/ja/dark-theme.png)

## コード

### ダーク テーマ

テーマが塗るのはカレンダーの中だけです。まわりのウィンドウやフォームの色は自分で合わせます。その書き方は UI によって違います。

::: code-group

```csharp [Avalonia]
// using Avalonia.Styling;
calendar.CalendarTheme = CalendarTheme.Dark;
RequestedThemeVariant = ThemeVariant.Dark;   // ウィンドウと、ほかの Avalonia のコントロール
```

```csharp [WinForms]
// using System.Drawing;
calendar.CalendarTheme = CalendarTheme.Dark;
BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);   // フォーム
ForeColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Text);
```

```csharp [WPF]
// using System.Windows.Media;
calendar.CalendarTheme = CalendarTheme.Dark;
Background = new SolidColorBrush(                                          // ウィンドウ
    (Color)ColorConverter.ConvertFromString(calendar.CalendarTheme.Background));
```

:::

Avalonia と WPF では、XAML でテーマを選べます（`<cal:EventCalendar CalendarTheme="Dark" />`）。
WinForms では、デザイナーのプロパティ グリッドに `CalendarTheme` があります。

### 独自のテーマ

`CalendarTheme.Light` か `CalendarTheme.Dark` を元に、変えたい色を `With...` メソッドで置き換えます。
このコードは 3 つの UI で同じです。

```csharp
calendar.CalendarTheme = CalendarTheme.Dark
    .WithBackground("#1E1E2E")
    .WithPopupBackground("#1E1E2E")
    .WithButtonBackground("#1E1E2E")
    .WithButtonActiveBackground("#313244")
    .WithBorder("#45475A")
    .WithTodayBackground("#313244")
    .WithEventBackground("#89B4FA")    // 色を指定していないイベント
    .WithEventText("#1E1E2E");
```

## しくみ

- `CalendarTheme` はコントロールのプロパティで、オプションではありません。`CalendarTheme.Light`（既定）と `CalendarTheme.Dark` が
  用意されています。テーマは、ツールバー、ビュー、「他 N 件」のポップアップに反映されます。
- テーマは、`"#RRGGBB"` の形の文字列で書いた色の集まりです（`Background`、`Text`、`Border`、`EventBackground` など）。
  上のウィンドウのコードで `calendar.CalendarTheme.Background` を読めるのは、そのためです。
- `With...` メソッドは色ごとにあります（`WithBackground`、`WithEventBackground` など）。どれも新しいテーマを返すので、続けて書けます。
  テーマは作ったあとで書き換えられません。色を後から変えるときは、新しいテーマを作って入れ直します。
- すべての色と、ライト・ダークでの値は、[テーマと見た目](../more/theming.md) にあります。

## 注意

- `With...` メソッドは v1.4 からあり、C# のどの版でも使えます（.NET Framework のプロジェクトの既定である C# 7.3 を含みます）。
  C# 9 以降では、`CalendarTheme.Dark with { EventBackground = "#89B4FA" }` と書くこともできます。
- 独自のテーマはコードで設定します。XAML とデザイナーで選べるのは `Light` と `Dark` だけです。
- **Avalonia**: カレンダーのテーマと、Avalonia 自身の明暗の設定（`RequestedThemeVariant`）は連動しません。両方を設定してください。
- **WinForms**: スクロール バーは Windows 標準の部品なので、ダーク テーマでも Windows の配色のままです。
- **実行中に切り替える**: `CalendarTheme` に入れ直し、同じ場所でウィンドウの色も直します。

## 関連ページ

- [イベントの色](event-colors.md): イベントごとの色（テーマより優先されます）
- [日付の強調](highlighted-dates.md)
- [テーマと見た目](../more/theming.md): テーマの色の一覧、ブラシのリソース、フォント
