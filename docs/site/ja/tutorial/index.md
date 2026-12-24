# チュートリアルについて

このチュートリアルでは、CalendarUI の使い方を 1 ステップずつ学びます。イベントを 3 件表示するだけのウィンドウから始めて、
最後には小さなチームの予定表ができあがります。複数のビュー、マウスでの予定の作成・移動・リサイズ、カレンダーの後ろにある
自分のデータ、必要な分だけの読み込み、メンバーごとの列、独自の色と文言までを扱います。

どのステップも、前のステップのコードに数行を足していきます。どのステップで止めても、動くアプリが手元に残ります。

## 作るもの

| ステップ | 足すもの | 学ぶこと |
|---|---|---|
| [1. イベントを表示する](01-events.md) | 月のビューにイベントを 3 件 | `EventInput`、時刻のあるイベントと終日イベント、色 |
| [2. ビューとツールバー](02-views.md) | 週のビューと、ビューを切り替えるボタン | `View`、`HeaderToolbar`、日付の移動、ビューのオプションをいくつか |
| [3. クリックに反応する](03-clicks.md) | クリックしたイベントの詳細表示、クリックした日時への追加 | 通知 `EventClick` と `DateClick`、`AddEvent` |
| [4. ドラッグ・リサイズ・選択](04-editing.md) | マウスでの移動とリサイズ、範囲選択からの作成 | `Editable`、`Selectable`、`EventDrop`、`EventResize`、`Revert()` |
| [5. データと同期する](05-data.md) | カレンダーの後ろに自分の `Appointment` クラス | `Id`、`ExtendedProps`、`ObservableCollection`、変更の書き戻し |
| [6. 必要な分だけ読み込む](06-loading.md) | 表示している期間だけの読み込み | イベントソース、`LazyFetching`、読み込み直し、`DatesSet` |
| [7. リソース](07-resources.md) | メンバーごとの列・行 | `ResourceInput`、`ResourceIds`、リソースのビュー、リソース間のドラッグ |
| [8. テーマと言語](08-appearance.md) | 独自の色、言語、文言 | `CalendarTheme`、`Culture`、`ButtonText`、日付の書式 |

ステップ 1 から 4 は、それぞれ 10 分ほどで終わります。ステップ 5 と 6 は、カレンダーと自分のデータの関係を説明する大事な
ステップです。ゆっくり読んでください。

## 必要なもの

使う UI のクイック スタート（[Avalonia](../guide/avalonia.md)、[WinForms](../guide/winforms.md)、[WPF](../guide/wpf.md)）で
作ったプロジェクトを使います。次の条件を満たすプロジェクトなら、ほかのものでもかまいません。

- 使う UI の CalendarUI パッケージが入っている（[インストール](../guide/installation.md)）
- ウィンドウ（フォーム）が 1 つあり、`calendar` という名前のカレンダー コントロールが 1 つ置いてある
- コンストラクターが `InitializeComponent()` を呼んでいる

チュートリアルは、次のウィンドウから始めます。クイック スタートのプロジェクトを使う場合は、クイック スタートで書いた
イベントやそのほかの設定を消して、この形にしてください。

::: code-group

```xml [Avalonia (.axaml)]
<!-- MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
        x:Class="CalendarSample.MainWindow"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="calendar" Margin="16" />
</Window>
```

```xml [WPF (.xaml)]
<!-- MainWindow.xaml -->
<Window x:Class="CalendarSample.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="urn:calendarui-wpf"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="calendar" Margin="16" />
</Window>
```

:::

WinForms では、デザイナーでフォームに `EventCalendarControl` を置き、名前を `calendar`、`Dock` を `Fill` にします。

ウィンドウのコード ファイルは、基底クラスを除いて 3 つの UI で同じです。

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // チュートリアルのコードはここに書きます
    }
}
```

```csharp [WinForms]
using System;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        // チュートリアルのコードはここに書きます
    }
}
```

```csharp [WPF]
using System;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // チュートリアルのコードはここに書きます
    }
}
```

:::

::: tip デザイナーを使わない WinForms
クイック スタートのようにフォームを手で書いた場合は、`InitializeComponent()` がありません。代わりにコンストラクターで
コントロールを作り、チュートリアルのコードはその下に書いてください。

```csharp
using System.Windows.Forms;
using CalendarUI;
using CalendarUI.WinForms;

public class MainForm : Form
{
    private readonly EventCalendarControl calendar;

    public MainForm()
    {
        calendar = new EventCalendarControl { Dock = DockStyle.Fill };
        Controls.Add(calendar);

        // チュートリアルのコードはここに書きます
    }
}
```
:::

## ステップの構成

どのステップも、同じ順序で進みます。

1. **足すもの**と、その理由。
2. **変更**。1 つずつ、短い説明を付けて示します。変更は、前のステップの最後のコードから始まります。
3. **試してみよう**。オプションの働きを確かめるための小さな変更です。アプリの一部ではないので、先へ進む前に元に戻してください。
4. **ここまでのコード全体**。自分のコードと見比べたり、うまくいかなくなったときに追いついたりするために使います。
5. **学んだこと**と、次のステップへのリンク。

## コードの読み方

**3 つの UI。** コードは、ほとんどの場所で Avalonia・WinForms・WPF に共通です。違うところでは、タブが 3 つ表示されます。
自分の UI のタブを選んでください。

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

タブのないコードは、3 つの UI で同じです。このチュートリアルに出てくる名前の違いは、次の 3 つだけです。

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| コントロール | `EventCalendar` | `EventCalendarControl` | `EventCalendar` |
| イベントの一覧 | `Events` | `CalendarEvents` | `Events` |
| 範囲選択の通知 | `Select` | `DatesSelected` | `Select` |

違いの一覧は [UI による違い](../more/ui-differences.md) にあります。

**名前空間。** ステップの最後の「ここまでのコード全体」には、`using` の行とクラスを載せています。クラスを囲む名前空間は
省いているので、自分のプロジェクトの名前空間をそのまま使ってください。UI に関係しない型（`EventInput`、`HeaderToolbar`、
`BuiltInViews` など）は、名前空間 `CalendarUI` にあります。

**C# のバージョン。** コードはすべて、.NET Framework のプロジェクトの既定である C# 7.3 でも、.NET 10 のプロジェクトの
新しい C# でもコンパイルできます。

**2 つの言葉。** 「イベント」は、いつもカレンダーの上の予定（会議、出張など）を指します。`EventClick` のような、.NET で
いうコントロールのイベントは、区別のために「通知」と呼びます。

## 始める

[1. イベントを表示する](01-events.md) へ進んでください。
