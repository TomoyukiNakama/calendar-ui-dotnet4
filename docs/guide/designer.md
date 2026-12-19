# デザイナー

カレンダーは、コードを書かずにデザイナーで置いて設定することもできます。
Avalonia では XAML の属性とプレビューア、WinForms では Windows フォーム デザイナー、WPF では XAML デザイナーを使います。

最小の例（Avalonia と WPF の XAML。WinForms は同じ項目をプロパティ グリッドで設定します）:

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark" Culture="ja-JP"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00" Editable="True" Selectable="True" />
```

## デザイナーで設定できるプロパティ

3 つの UI で同じ名前のプロパティを持っています。WinForms のプロパティ グリッドと WPF のプロパティ ウィンドウでは、次の分類で表示されます。

| 分類 | プロパティ |
|---|---|
| Calendar | `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar` |
| Calendar Time Grid | `AllDaySlot`, `SlotDuration`, `SlotHeight`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime`, `NowIndicator`, `SlotEventOverlap`, `AllDayContent` |
| Calendar Timeline（v1.4 から） | `SlotWidth` |
| Calendar Interaction | `Editable`, `EventResizableFromStart`, `Selectable`, `UnselectAuto`, `DragScroll`, `Pointer` |
| Calendar Resources（v1.4 から） | `DatesAboveResources`, `FilterEventsWithResources`, `FilterResourcesWithEvents`, `ResourcesInitiallyExpanded` |
| Calendar Appearance | `CalendarTheme`, `EventColor`, `EventTextColor`, `SelectBackgroundColor`, `NoEventsContent` |

それぞれの意味と既定値は [オプション](options.md) にあります。値の書き方は次のとおりです。

| プロパティ | 書き方 | 例 |
|---|---|---|
| `View` | ビュー名。候補から選べ、候補にない名前も入力できます | `timeGridWeek` |
| `HeaderToolbar` | 「左 \| 中央 \| 右」。空白で区切ると離れて並び、コンマで区切ると 1 組のボタンになります | `prev,next today \| title \| dayGridMonth,timeGridWeek` |
| `CalendarTheme` | `Light` か `Dark` | `Dark` |
| `Culture` | カルチャ名。空にすると PC の設定に従います | `ja-JP` |
| `FirstDay` | 曜日の名前 | `Monday` |
| 時間（`SlotDuration`、`SlotMinTime` など） | `時:分:秒` | `08:00:00` |
| 色（`EventColor` など） | Avalonia・WPF は `#RRGGBB` などの文字列、WinForms は色の選択 | `#3788D8` |

デザイナーで設定できないものは、コードで設定します。

- イベント（Avalonia・WPF は `Events`、WinForms は `CalendarEvents`）とリソース（`CalendarResources`）
- `Light` / `Dark` 以外の独自のテーマ
- コントロールのプロパティになっていないオプション（`ButtonText`、`EventContent` など）。`Engine.SetOption` を使います（[オプション](options.md)）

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

### プレビューア

Avalonia のプレビューア（Visual Studio や Rider の Avalonia 拡張機能）には、XAML に書いた設定でカレンダーが表示されます。

- プレビューアに出すには、プロジェクトを一度ビルドしておきます。
- `App.axaml` に `StyleInclude`（[はじめかた（Avalonia）](getting-started-avalonia.md) の手順 3）がないと、プレビューアでも実行時でも何も表示されません。
- プレビューアは表示だけです。プレビューア上でツールバーのボタンを押したり、イベントをドラッグしたりはできません。

## WinForms

### フォームに置く

1. [インストール](install.md) の手順で `CalendarUI.WinForms` をプロジェクトに入れ、プロジェクトをビルドします。
2. フォームをデザイナーで開きます。
3. ツールボックスの `EventCalendarControl` をフォームにドラッグします。アイコンは標準の `MonthCalendar` と同じ絵です。
4. 置くと、コントロールの右上にスマートタグ（後述）が開きます。

ツールボックスに `EventCalendarControl` がないときは、次の手順で追加します。

1. ツールボックスの中を右クリックし、「アイテムの選択」を選びます。
2. 「.NET Framework コンポーネント」タブで「参照」を押します。
3. プロジェクトが参照している `CalendarUI.WinForms.dll` を選びます（ビルド後はプロジェクトの出力フォルダー `bin\Debug` にあります）。
4. 一覧の `EventCalendarControl` にチェックが付いていることを確かめて「OK」を押します。

### プロパティ グリッド

フォーム上のカレンダーを選ぶと、プロパティ グリッドの「Calendar」で始まる分類に、上の表のプロパティが出ます。

- `HeaderToolbar` は 1 行の文字列（「左 | 中央 | 右」）で書けます。左の ▸ で開くと `Start`・`Center`・`End` を別々に編集できます。
- `View` と `CalendarTheme` はドロップダウンから選べます。`View` は候補にないビュー名も入力できます。
- 色のプロパティは色の選択で設定します。右クリックの「リセット」で既定の色に戻ります。
- 既定値のままのプロパティは、デザイナーが生成するコード（`*.Designer.cs`）に書かれません。
- カレンダーをダブルクリックすると、`DatesSet`（表示する期間が変わったときの通知）のハンドラーが作られます。
  `EventClick` などは、プロパティ グリッドのイベント一覧（稲妻のボタン）から作ります。

### スマートタグ

カレンダーを選ぶと右上に小さな ▸ が出ます。押すと、よく使う設定がまとまったパネルが開きます。

| 項目 | 内容 |
|---|---|
| View | 表示するビュー |
| First day | 週の最初の曜日 |
| Theme | `Light` / `Dark` |
| Editable | イベントをドラッグで動かしたり、長さを変えたりできるようにする |
| Selectable | 日や時間帯をドラッグして選択できるようにする |
| Previous / Next / Today（「Preview (not saved)」の下） | デザイン画面に表示する期間を動かす |

上の 5 つはプロパティを変更するので保存され、「元に戻す」も使えます。
Previous / Next / Today はデザイン画面での確認用で、保存されません。カレンダーを右クリックしたメニューにも同じ 3 つがあります。

### デザイン画面でツールバーのボタンを押す

デザイン画面に表示されているカレンダーのツールバーは、そのままクリックできます。

- **ビューのボタン**（「月」「週」など）を押すと `View` プロパティが変わります。この変更は保存され、「元に戻す」も使えます。
- **前へ・次へ・「今日」** を押すと、デザイン画面に表示する期間が動きます。確認用で、保存されません。
- ボタン以外の場所をクリックすると、通常どおりコントロールの選択や移動になります。

イベントはデザイン画面には出ません。コードで `CalendarEvents` を設定して、実行して確かめます。

## WPF

### XAML の属性で設定する

上の表のプロパティは、すべて XAML の属性として書けます。書き方は Avalonia 版と同じです。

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

`View` はツールバーのビュー ボタンでも変わります。`View="{Binding SelectedView}"` のようにバインドすると、既定で双方向になります。

### プロパティ ウィンドウ

Visual Studio の XAML デザイナーでカレンダーを選ぶと、プロパティ ウィンドウに上の表の分類でプロパティが出ます。
`View` はビュー名の候補から、`CalendarTheme` は `Light` / `Dark` から選べます。プロパティには説明（英語）が付いています。

### 右クリックの「Calendar」メニュー（v1.3 から）

デザイン画面でカレンダーを右クリックすると、メニューに「Calendar」が出ます。WinForms のスマートタグに当たるものです。

| メニュー | 内容 |
|---|---|
| Calendar ▸ View | ビューを選びます。XAML の `View` 属性に書き込まれます。今の値にチェックが付きます |
| Calendar ▸ Theme | `Light` / `Dark` を選びます。XAML の `CalendarTheme` 属性に書き込まれます |
| Calendar ▸ Preview (not saved) | Previous / Next / Today。デザイン画面に表示する期間を動かすだけで、XAML は変わりません |

View と Theme の変更は「元に戻す」が使えます。

WinForms 版と違い、デザイン画面のツールバーのボタンを直接押すことはできません（クリックは要素の選択になります）。
代わりにこのメニューを使います。

### ツールボックス（v1.3 から）

ツールボックスには `EventCalendar` がカレンダーのアイコンで出ます。カレンダーが内部で使う部品（ツールバーなど）は出ません。
ツールボックスにないときは、ツールボックスの「アイテムの選択」の「WPF コンポーネント」タブで `CalendarUI.Wpf.dll` を追加するか、
[はじめかた（WPF）](getting-started-wpf.md) のように XAML を直接書いてください。

### 注意

- 「Calendar」メニューとツールボックスのアイコンは、パッケージに入っているデザイン用の部品が提供します。
  v1.3 以降の `CalendarUI.Wpf` パッケージを入れていれば、追加の作業は要りません。
- Visual Studio のオプションで「新しい WPF XAML デザイナー (.NET Framework 用)」を有効にしていると、「Calendar」メニューは出ません。
  プロパティ ウィンドウの分類・説明・候補の選択は、その場合も使えます。

## 関連ページ

- [オプション](options.md) — プロパティの意味と既定値、`Engine.SetOption`
- [ビュー](views.md) — ビュー名とツールバーの書き方
- [見た目](appearance.md) — テーマと色
- [UI ごとの違い](ui-differences.md)
- [困ったときは](troubleshooting.md)
