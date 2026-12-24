# デザイナー

カレンダーは、コードを書かずに置いて設定することもできます。Avalonia では XAML の属性とプレビューアー、WinForms では
Windows フォーム デザイナー、WPF では XAML デザイナーを使います。

最小の例です（Avalonia と WPF の XAML。WinForms では、同じ項目をプロパティ グリッドで設定します）。

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark" Culture="ja-JP"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00" Editable="True" Selectable="True" />
```

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| 対応したバージョン | v1.1 | v1.1 | v1.3（これを含む最初のパッケージは 1.4.0） |
| 設定する場所 | XAML の属性（プレビューアーに反映されます） | プロパティ グリッド、スマート タグ（コントロール右上の小さな矢印） | プロパティ ウィンドウ、XAML の属性、右クリックのメニュー |
| デザイン時にビューを切り替える | `View` 属性 | デザイン画面のツールバーをクリック、またはスマート タグ | `View` 属性、プロパティ ウィンドウ、右クリックのメニュー |

このページは .NET Framework のプロジェクトでの説明です。.NET 10 のプロジェクト（v1.5 から）では、WinForms と WPF の機能の
一部がありません。[.NET 10 のプロジェクト](#net-10-のプロジェクト) を見てください。

## デザイナーで設定できるプロパティ

3 つのコントロールは、同じ名前のプロパティを持っています。WinForms のプロパティ グリッドと WPF のプロパティ ウィンドウでは、
次の分類で表示されます。

| 分類 | プロパティ |
|---|---|
| Calendar | `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar` |
| Calendar Time Grid | `AllDaySlot`, `SlotDuration`, `SlotHeight`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime`, `NowIndicator`, `SlotEventOverlap`, `AllDayContent` |
| Calendar Timeline（v1.4 から） | `SlotWidth` |
| Calendar Interaction | `Editable`, `EventResizableFromStart`, `Selectable`, `UnselectAuto`, `DragScroll`, `Pointer` |
| Calendar Resources（v1.4 から） | `DatesAboveResources`, `FilterEventsWithResources`, `FilterResourcesWithEvents`, `ResourcesInitiallyExpanded` |
| Calendar Appearance | `CalendarTheme`, `EventColor`, `EventTextColor`, `SelectBackgroundColor`, `NoEventsContent` |

それぞれの意味と既定値は [オプション](../options/index.md) にあります。値は次のように書きます。

| プロパティ | 書き方 | 例 |
|---|---|---|
| `View` | ビュー名。候補から選べ、候補にない名前も入力できます | `timeGridWeek` |
| `HeaderToolbar` | 「左 \| 中央 \| 右」。空白で区切ると離れて並び、コンマで区切ると 1 組のボタンになります | `prev,next today \| title \| dayGridMonth,timeGridWeek` |
| `CalendarTheme` | `Light` か `Dark` | `Dark` |
| `Culture` | カルチャ名。空にすると PC の設定に従います | `ja-JP` |
| `FirstDay` | 曜日の名前 | `Monday` |
| 時間（`SlotDuration`、`SlotMinTime` など） | `時:分:秒` | `08:00:00` |
| 色（`EventColor` など） | Avalonia・WPF は `#RRGGBB` などの文字列、WinForms は色の選択 | `#3788D8` |

次のものはデザイナーでは設定できません。コードで設定します。

- イベント（Avalonia・WPF は `Events`、WinForms は `CalendarEvents`）とリソース（`CalendarResources`）。
  Avalonia と WPF では、XAML でバインドできます。
- `Light` / `Dark` 以外の独自のテーマ（[テーマと見た目](theming.md)）。
- コントロールのプロパティになっていないオプション（`ButtonText`、`EventContent` など）。`Engine.SetOption` を使います
  （[メソッド](../reference/methods.md#setoption)）。

## Avalonia

### XAML の属性で設定する

上の表のプロパティは、すべて XAML の属性として書けます。スタイルやバインディングでも設定できます。

```xml
<!-- MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
        x:Class="CalendarSample.MainWindow"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="Calendar"
                     View="timeGridWeek"
                     FirstDay="Monday"
                     HeaderToolbar="title | dayGridMonth,timeGridWeek | today prev,next"
                     CalendarTheme="Dark"
                     Culture="ja-JP"
                     SlotDuration="00:15:00"
                     SlotMinTime="08:00:00"
                     SlotMaxTime="20:00:00"
                     SlotHeight="30"
                     AllDaySlot="False"
                     NowIndicator="True"
                     Editable="True"
                     Selectable="True"
                     EventColor="#FF0000"
                     NoEventsContent="予定はありません" />
</Window>
```

### プレビューアー

Avalonia のプレビューアー（Visual Studio や Rider の Avalonia 拡張機能）には、XAML に書いた設定でカレンダーが表示されます。

- プレビューアーを開く前に、プロジェクトを一度ビルドしておきます。
- `App.axaml` に `StyleInclude`（[クイック スタート: Avalonia](../guide/avalonia.md)）がないと、プレビューアーでも実行時でも
  何も表示されません。
- プレビューアーは表示だけです。ツールバーのボタンを押したり、イベントをドラッグしたりはできません。

## WinForms

### フォームに置く

1. [インストール](../guide/installation.md) の手順で `CalendarUI.WinForms` をプロジェクトに入れ、プロジェクトを
   ビルドします。
2. フォームをデザイナーで開きます。
3. ツールボックスの `EventCalendarControl` をフォームにドラッグします。アイコンは、標準の `MonthCalendar` と同じ絵です。
4. 置くと、コントロールの右上にスマート タグ（後述）が開きます。

ツールボックスに `EventCalendarControl` がないときは、次の手順で追加します。

1. ツールボックスの中を右クリックし、「アイテムの選択」を選びます。
2. 「.NET Framework コンポーネント」タブで「参照」を押します。
3. プロジェクトが参照している `CalendarUI.WinForms.dll` を選びます（ビルド後は、出力フォルダー `bin\Debug` にあります）。
4. 一覧の `EventCalendarControl` にチェックが付いていることを確かめて「OK」を押します。

### プロパティ グリッド

フォーム上のカレンダーを選ぶと、プロパティ グリッドの「Calendar」で始まる分類に、上の表のプロパティが出ます。

- `HeaderToolbar` は、1 行の文字列（「左 | 中央 | 右」）で書けます。左の矢印で開くと、`Start`・`Center`・`End` を別々に
  編集できます。
- `View` と `CalendarTheme` は、ドロップダウンから選べます。`View` には、候補にないビュー名も入力できます。
- 色のプロパティは、色の選択で設定します。プロパティを右クリックして「リセット」を選ぶと、既定の色に戻ります。
- 既定値のままのプロパティは、デザイナーが生成するコード（`*.Designer.cs`）に書かれません。
- カレンダーをダブルクリックすると、`DatesSet`（表示する日付が変わったときの通知）のハンドラーが作られます。
  `EventClick` などのハンドラーは、プロパティ グリッドのイベント一覧（稲妻のボタン）から作ります。

### スマート タグ

カレンダーを選ぶと、右上に小さな矢印が出ます。押すと、よく使う設定をまとめたパネルが開きます。

| 項目 | 内容 |
|---|---|
| View | 表示するビュー |
| First day | 週の最初の曜日 |
| Theme | `Light` / `Dark` |
| Editable | イベントをドラッグで動かしたり、長さを変えたりできるようにする |
| Selectable | 日や時間帯をドラッグして選択できるようにする |
| Previous / Next / Today（「Preview (not saved)」の下） | デザイン画面に表示する日付を動かす |

上の 5 つはプロパティを変更するので、保存され、「元に戻す」も使えます。Previous / Next / Today はデザイン時の確認用で、
保存されません。同じ 3 つは、カレンダーを右クリックしたメニューにもあります。

### デザイン時にツールバーをクリックする

デザイン画面に表示されているカレンダーのツールバーは、そのままクリックできます。

- **ビューのボタン**（「月」「週」など）を押すと、`View` プロパティが変わります。この変更は保存され、「元に戻す」も使えます。
- **前へ・次へ・「今日」** を押すと、デザイン画面に表示する日付が動きます。確認用で、保存されません。
- それ以外の場所をクリックすると、いつもどおりコントロールの選択や移動になります。

イベントは、デザイン画面には表示されません。コードで `CalendarEvents` を設定し、アプリを実行して確かめます。

## WPF

### XAML の属性で設定する

上の表のプロパティは、すべて XAML の属性として書けます。書き方は Avalonia と同じです。

```xml
<!-- MainWindow.xaml -->
<Window x:Class="CalendarSample.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="urn:calendarui-wpf"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="Calendar"
                     View="timeGridWeek" FirstDay="Monday"
                     HeaderToolbar="title | dayGridMonth,timeGridWeek | today prev,next"
                     CalendarTheme="Dark" Culture="ja-JP"
                     SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" SlotHeight="30"
                     AllDaySlot="False" NowIndicator="True" Editable="True" Selectable="True"
                     EventColor="#FF0000" NoEventsContent="予定はありません" />
</Window>
```

`View` は、利用者がツールバーのビューのボタンを押したときにも変わります。`View="{Binding SelectedView}"` のような
バインディングは、既定で双方向になります。

### プロパティ ウィンドウ

Visual Studio の XAML デザイナーでカレンダーを選ぶと、プロパティ ウィンドウに、上の表の分類でプロパティが出ます。
`View` はビュー名の候補から、`CalendarTheme` は `Light` / `Dark` から選べます。プロパティには説明（英語）が付いています。

### 右クリックの「Calendar」メニュー

v1.3 から使えます。デザイン画面でカレンダーを右クリックすると、メニューに「Calendar」が出ます。WinForms のスマート タグに
当たるものです。

| メニュー | 内容 |
|---|---|
| Calendar ▸ View | ビューを選びます。XAML の `View` 属性に書き込まれます。今の値にチェックが付きます |
| Calendar ▸ Theme | `Light` / `Dark` を選びます。XAML の `CalendarTheme` 属性に書き込まれます |
| Calendar ▸ Preview (not saved) | Previous / Next / Today。デザイン画面に表示する日付を動かすだけで、XAML は変わりません |

View と Theme の変更は、「元に戻す」が使えます。

WinForms と違い、デザイン画面のツールバーのボタンを押すことはできません（クリックは要素の選択になります）。代わりに
このメニューを使います。

### ツールボックス

v1.3 から使えます。ツールボックスには、`EventCalendar` がカレンダーのアイコンで出ます。カレンダーが内部で使う部品
（ツールバーなど）は出ません。ツールボックスにないときは、「アイテムの選択」の「WPF コンポーネント」タブで
`CalendarUI.Wpf.dll` を追加するか、[クイック スタート: WPF](../guide/wpf.md) のように XAML を直接書いてください。

### 注意

- 「Calendar」メニューとツールボックスのアイコンは、パッケージに入っているデザイン時用の部品が提供します。
  `CalendarUI.Wpf` パッケージの 1.4.0 以降を入れていれば、追加の作業は要りません。
- Visual Studio のオプションで「新しい WPF XAML デザイナー (.NET Framework 用)」を有効にしていると、「Calendar」メニューは
  出ません。プロパティ ウィンドウの分類・説明・候補の選択は、その場合も使えます。
- デザイン時用の部品は、.NET Framework のプロジェクトでだけ使われます。[.NET 10 のプロジェクト](#net-10-のプロジェクト) を見てください。

## .NET 10 のプロジェクト

v1.5 から、コントロールは .NET 10 のプロジェクトでも使えます。プロパティとその分類・説明は同じですが、Visual Studio の
デザイナーでできることは少なくなります。

- **WinForms**: コントロールをフォームに置き、プロパティ グリッドでプロパティを設定できます。スマート タグと
  「前へ」「次へ」「今日」のコマンドは .NET Framework のプロジェクトで確認したもので、.NET 10 のプロジェクトでは出ないことが
  あります。その場合はプロパティ グリッドで設定してください。
- **WPF**: コントロールは XAML デザイナーに表示され、プロパティ ウィンドウや XAML の属性でプロパティを設定できます。
  デザイン時用の部品（`CalendarUI.Wpf.Design.dll`）は .NET Framework 向けにだけ入っているため、右クリックの「Calendar」メニューと、
  ツールボックスのカレンダーのアイコンはありません。`View` と `CalendarTheme` は、プロパティ ウィンドウか XAML で設定してください。

実行時のコントロールの動作は、どちらのフレームワークでも同じです。

## 関連ページ

- [オプション](../options/index.md): プロパティの意味と既定値
- [ビュー](../reference/view-object.md): ビュー名
- [ツールバーのボタン](../examples/toolbar-buttons.md): `HeaderToolbar` の書き方
- [テーマと見た目](theming.md)
- [UI による違い](ui-differences.md)
- [困ったときは](troubleshooting.md)
