# CalendarUI for .NET Framework 4.8

**.NET Framework 4.8** で動くイベントカレンダーのコントロールです。**Avalonia UI 11.3** 版、**WinForms** 版、**WPF** 版があります。
API と見た目は [EventCalendar](https://github.com/vkurko/calendar)（vkurko/calendar v5.23, MIT）を参考にしています。

| パッケージ | 対象 | 内容 |
|---|---|---|
| `CalendarUI.Core` | netstandard2.0 | UI に依存しない部分: 日付計算、オプション、イベントの配置、操作（ドラッグ等）の状態機械 |
| `CalendarUI.Avalonia` | net48 / Avalonia 11.3.x | `EventCalendar` コントロール |
| `CalendarUI.WinForms` | net48 | `EventCalendarControl` コントロール（オーナードロー） |
| `CalendarUI.Wpf` | net48 | `EventCalendar` コントロール（v1.2 から） |

ビュー: `dayGridMonth` / `dayGridWeek` / `dayGridDay`、`timeGridWeek` / `timeGridDay`、`listDay` / `listWeek` / `listMonth` / `listYear`、
時間を横に並べる `timelineDay` / `timelineWeek` / `timelineMonth` / `timelineYear`、
リソース（会議室・担当者など）ごとの `resourceTimeGridDay` / `resourceTimeGridWeek` と
`resourceTimelineDay` / `resourceTimelineWeek` / `resourceTimelineMonth` / `resourceTimelineYear`。

## ドキュメント

導入から順に学べるドキュメントが、日本語と英語（English）であります。

| | 日本語 | English |
|---|---|---|
| はじめに | [CalendarUI とは](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/guide/index.md)、[インストール](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/guide/installation.md)、クイック スタート（[Avalonia](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/guide/avalonia.md) / [WinForms](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/guide/winforms.md) / [WPF](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/guide/wpf.md)） | [What is CalendarUI](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/guide/index.md), [Installation](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/guide/installation.md), quick start ([Avalonia](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/guide/avalonia.md) / [WinForms](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/guide/winforms.md) / [WPF](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/guide/wpf.md)) |
| 学ぶ | [チュートリアル](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/tutorial/index.md)（小さな例から 8 ステップ）、[例の一覧](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/examples/index.md) | [Tutorial](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/tutorial/index.md) (eight steps from a small example), [Examples](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/examples/index.md) |
| 調べる | [オプション](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/options/index.md)、[メソッド](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/reference/methods.md)、[通知](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/reference/notifications.md)、[テーマと見た目](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/more/theming.md)、[デザイナー](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/more/designer.md)、[UI による違い](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/more/ui-differences.md)、[困ったときは](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/more/troubleshooting.md)、[変更履歴](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/more/changelog.md) | [Options](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/options/index.md), [Methods](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/reference/methods.md), [Notifications](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/reference/notifications.md), [Theming](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/more/theming.md), [Designer](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/more/designer.md), [Differences between the UIs](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/more/ui-differences.md), [Troubleshooting](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/more/troubleshooting.md), [Changelog](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/more/changelog.md) |

以下はその要約です。

## インストール

パッケージは nuget.org には公開していません。
[GitHub の Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) から入手してください。

1. 最新リリースの Assets から、使う UI 用のパッケージと `CalendarUI.Core` の `.nupkg` をダウンロードし、同じフォルダーに置きます
   （例 `C:\packages\CalendarUI`）。Avalonia 版・WinForms 版・WPF 版は Core を必要とします。`.snupkg` はデバッグ用のシンボルで、なくても動きます。
2. そのフォルダーをパッケージ ソースとして登録し、パッケージを追加します。

   **dotnet CLI（SDK スタイルの csproj）**

   ```
   dotnet nuget add source C:\packages\CalendarUI --name CalendarUI
   dotnet add package CalendarUI.WinForms     # または CalendarUI.Avalonia / CalendarUI.Wpf。フォルダーにある最新版が入ります
   ```

   **Visual Studio（packages.config を含む従来の .NET Framework プロジェクト）**

   「ツール」→「オプション」→「NuGet パッケージ マネージャー」→「パッケージ ソース」でフォルダーを追加します。
   次に「NuGet パッケージの管理」でそのソースを選び、`CalendarUI.WinForms`・`CalendarUI.Avalonia`・`CalendarUI.Wpf` のいずれかをインストールします。

   リポジトリで共有する場合は、ソリューションの横に `nuget.config` を置く方法もあります。

   ```xml
   <configuration>
     <packageSources>
       <add key="CalendarUI" value="local-packages" />
     </packageSources>
   </configuration>
   ```

- 対象は .NET Framework 4.8 のプロジェクトです（Core は netstandard2.0）。
- Avalonia 版は Avalonia **11.3.x** が必要です（12 以降は .NET Framework に対応していないため、依存範囲を 12 未満にしています）。
- WinForms 版はインストール後にビルドすると、ツールボックスに `EventCalendarControl` が出ます（「UI デザイナー」節）。
  出ない場合はツールボックスの「アイテムの選択」から `CalendarUI.WinForms.dll` を追加してください。

ソースからビルドする場合は、リポジトリを clone して `./build.ps1 -Configuration Release -Pack` を実行します。
`artifacts/` に同じパッケージができます（「ビルド」節）。

## はじめかた

### Avalonia

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>

<!-- MainWindow.axaml (xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia") -->
<cal:EventCalendar x:Name="Calendar" View="timeGridWeek" />
```

```csharp
Calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
Calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "Meeting", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
    new EventInput { Id = "2", Title = "Holiday", Start = new DateTime(2026, 12, 24), AllDay = true },
};
Calendar.EventClick += (_, e) => Debug.WriteLine(e.Event.Title);
```

`Events` に `ObservableCollection<EventInput>` を渡すと、コレクションの変更がそのまま表示に反映されます。

### WinForms

```csharp
var calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
calendar.CalendarEvents = events;          // Control.Events と衝突するため CalendarEvents
calendar.DateClick += (_, e) => MessageBox.Show(e.Date.ToString());
form.Controls.Add(calendar);
```

### WPF

スタイルはライブラリに入っているので、アプリ側で読み込む必要はありません。

```xml
<!-- MainWindow.xaml -->
<Window xmlns:cal="urn:calendarui-wpf" ...>
  <cal:EventCalendar x:Name="Calendar" View="timeGridWeek"
                     HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
</Window>
```

```csharp
Calendar.Events = events;                  // ObservableCollection<EventInput> なら変更を追従
Calendar.EventClick += (_, e) => MessageBox.Show(e.Event.Title);
```

## オプション

よく使うものはコントロールのプロパティです（`View`, `FirstDay`, `Culture`, `HeaderToolbar`, `CalendarTheme`,
`SlotMinTime`, `Editable`, `Selectable`, `EventColor` など）。全オプションの型・既定値・説明は [オプション](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/site/ja/options/index.md) にあります。
それ以外はすべて `Engine` から型付きキーで設定します。

```csharp
var engine = calendar.Engine;
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
});
```

### UI デザイナー

- **WinForms**: ツールボックスから `EventCalendarControl` をフォームに置くと、プロパティ グリッドの「Calendar …」カテゴリで
  オプションを設定できます。スマートタグ（右上の ▸）からはビュー・テーマなどの設定と前後移動ができます。デザイン画面上の
  ツールバーのビュー ボタンを押すと `View` が変わり、その値が保存されます。
- **Avalonia**: オプションを XAML 属性で書けます。プレビューアにもその設定で表示されます。
- **WPF**: 同じオプションを XAML 属性で書け、Visual Studio の XAML デザイナーとプロパティ ウィンドウ（分類と説明付き）でも設定できます。
  デザイン画面でカレンダーを右クリックすると「Calendar」メニューが出て、ビュー・テーマの切り替え（XAML に保存）と、
  前後の日付の確認（保存しない）ができます。ツールボックスにはカレンダーのアイコンで出ます。

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark" Culture="ja-JP"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00" Editable="True" Selectable="True" />
```

`HeaderToolbar` の文字列は「左 | 中央 | 右」の形で書きます。

参照実装のオプションとの対応は [docs/spec/02-api.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/spec/02-api.md) の対応表にあります。

日時は **壁時計時刻**（`DateTime`, `Kind=Unspecified`）として扱い、渡した年月日・時分秒をそのまま表示します。
例外として、`Kind=Utc` の `DateTime` と、`Z` やオフセットの付いた ISO 文字列（`EventInput.FromIso`）は PC のローカル時刻に変換します。

## タイムライン

v1.4 から、時間を横軸に並べるタイムライン表示（`timelineDay` / `timelineWeek` / `timelineMonth` / `timelineYear`）を使えます。

```csharp
calendar.View = BuiltInViews.TimelineWeek;
calendar.SlotWidth = 40;   // 時間の枠 1 つの幅（既定 32）
```

- 日・週表示はスロット（`SlotDuration`、既定 30 分）ごとに `SlotWidth` の幅で並び、横にスクロールします。最初は `ScrollTime`
  （既定 6:00）の位置まで横にスクロールします。表示する時間帯は `SlotMinTime` / `SlotMaxTime` で絞れます。
- 月・年表示は 1 日が 1 列で、表示幅に合わせて広がります（狭いときは横にスクロール）。年表示には月の段が付きます。
- 重なったイベントは下に積まれ、行が伸びます。ドラッグで時間を動かし、右端で長さを変えられます。
- WinForms では Shift キーを押しながらホイールを回すと横にスクロールします。

## リソース（会議室・担当者など）

v1.4 から、時間グリッドをリソースごとの列に（`resourceTimeGridDay` / `resourceTimeGridWeek`）、タイムラインを
リソースごとの行に（`resourceTimelineDay` / `Week` / `Month` / `Year`）分けて表示できます。
リソースをコントロールの `CalendarResources` に渡し、イベントの `ResourceIds` に属するリソースの `Id` を書きます。

```csharp
using CalendarUI;
...
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "Room B" },
};
calendar.Events = new[]   // WinForms は CalendarEvents
{
    new EventInput { Title = "Review", Start = new DateTime(2026, 12, 10, 13, 0, 0),
                     End = new DateTime(2026, 12, 10, 14, 0, 0), ResourceIds = new object[] { "a" } },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

- 色を指定していないイベントは、属するリソースの `EventBackgroundColor` / `EventTextColor` で表示されます。
- 週表示では、リソースの下に日付が並びます。`DatesAboveResources = true` で日付の下にリソースを並べます。
- `ResourceIds` が空のイベントはリソースのビューには出ません。`FilterEventsWithResources = true` にすると、
  どのリソースにも属さないイベントを全ビューで隠します。`FilterResourcesWithEvents = true` にすると、表示期間にイベントのない
  リソースを隠します。
- ドラッグでイベントを別のリソースの列へ移すと `ResourceIds` が変わり、`EventDrop` の `OldResource` / `NewResource` に
  移動前後のリソースが入ります。範囲選択とリサイズは始めたリソースの中だけで動き、`Select` と `DateClick` の `Resource` に
  リソースが入ります。
- リソース名の表示は `Engine.SetOption(CalendarOptionKeys.ResourceLabelContent, info => ...)` で変えられます。
- `Children` でリソースを入れ子にできます（例: 建物の下に会議室）。リソース タイムラインでは子が字下げされ、親の行の「−」「+」
  ボタンで子の行を閉じたり開いたりできます。最初に閉じておくには `ResourcesInitiallyExpanded = false`、リソースごとには
  `ResourceInput.Expanded` を指定します。開閉すると `ResourceExpandChanged` が通知されます。時間グリッドでは入れ子でも全リソースが列になります。
- ツールバーのボタン名は既定で期間名（「Day」「Week」）なので、普通のビューと並べるときは `ButtonText` で名前を付けてください
  （サンプルでは「Rooms」「Room timeline」）。

## 操作（ドラッグ・リサイズ・選択）

| 設定 | 動作 |
|---|---|
| `Editable = true` | イベントのドラッグ移動と、終端（timeGrid は下端、dayGrid は右端）のリサイズ。`EventResizableFromStart` で始端も |
| `Selectable = true` | 日・時間帯をドラッグして範囲選択。確定時に `Select`（WinForms は `DatesSelected`） |
| `DragConstraint` / `ResizeConstraint` / `SelectConstraint` | 移動中の各位置を許可するか判定する `Func`。false の位置にはプレビューが進まない |

通知: `DateClick`, `EventClick`, `EventDrop`, `EventResize`, `Select` はコントロールに、
`EventDragStart/Stop`, `EventResizeStart/Stop`, `EventPointerEnter/Leave`, `Unselected` は `Engine` にあります。
`EventDrop` / `EventResize` の `Revert()` で変更を取り消せます。Esc キーで操作中のドラッグを取り消します。

## 見た目のカスタマイズ

- **テーマ**: `CalendarTheme = CalendarTheme.Dark`。色は `CalendarTheme` のプロパティ（`#RRGGBB`）を
  `CalendarTheme.Light.WithEventBackground("#2E7D32")` のように `With...` メソッドで変えられます（C# 9 以降なら `with` 式でも同じです）。
  Avalonia と WPF ではツールバーと枠の色が `EcBackgroundBrush` などのリソースとしても使えます。
- **文言**: `ButtonText`、`AllDayContent`、`NoEventsContent`、`MoreLinkContent`、`Icons`（前後ボタンの文字）。en と ja を内蔵しています。
- **書式**: `TitleFormat`、`DayHeaderFormat`、`EventTimeFormat`、`SlotLabelFormat` ほか。`DateFormat` は .NET の書式文字列か `Func<DateTime, string>` です。
- **ボタンの追加**: `CustomButtons` に登録した名前を `HeaderToolbar` に書きます。
- **イベントの文字**: `EventContent = info => $"{info.Event.Title} ({info.TimeText})"`。
- **イベントの描画**: `CustomDrawEvent` で自分で描いて `e.Handled = true`。

```csharp
calendar.CustomDrawEvent += (_, e) =>
{
    if (e.Event.ExtendedProps.ContainsKey("important"))
    {
        e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);   // WinForms（Avalonia・WPF は e.Context）
        TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black);
        e.Handled = true;
    }
};
```

## ビルド

```
./build.ps1                              # ビルド + 全テスト
./build.ps1 -Configuration Release -Pack # NuGet パッケージを artifacts/ に作る
```

サンプル: `samples/CalendarUI.Samples.Avalonia`、`samples/CalendarUI.Samples.WinForms`、`samples/CalendarUI.Samples.Wpf`（同じデモデータで見比べられます）。
仕様書は [docs/spec/README.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/spec/README.md) から辿れます。

## ライセンス

本プロジェクトは [MIT License](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/LICENSE) です。

移植元 EventCalendar の MIT ライセンス表示は [THIRD-PARTY-NOTICES.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/THIRD-PARTY-NOTICES.md) にあり、各パッケージにも同梱しています。
