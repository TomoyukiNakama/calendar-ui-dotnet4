# 05. Avalonia UI 実装仕様

前提: Avalonia **11.3.x**（net48 上で Win32 バックエンド）。Avalonia.Themes.Fluent と共存できること。

## 1. 公開コントロール

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday"
                   Events="{Binding Events}"
                   EventClick="OnEventClick">
  <cal:EventCalendar.EventTemplate>
    <DataTemplate x:DataType="cal:EventContentContext">
      <TextBlock Text="{Binding Event.Title}" />
    </DataTemplate>
  </cal:EventCalendar.EventTemplate>
</cal:EventCalendar>
```

- `EventCalendar : TemplatedControl`。主要オプションは `StyledProperty` として公開し、変更を `Engine.SetOption` に流す
  （XAML 属性で書けるオプションの一覧と文字列形式は 09 章）。
  - `Events` は `IEnumerable<EventInput>` を受け、`INotifyCollectionChanged` なら差分を追従する。
- 公開メソッドは 02 章 §4 に準拠（`Next()`, `Prev()`, `GotoDate()`, `AddEvent()` …）。
- 通知は `RoutedEvent`（バブリング）で提供（`EventClickEvent` 等）、引数は Core の EventArgs をラップ。

## 2. テンプレート構造（PART）

```
EventCalendar (ControlTheme)
└─ DockPanel
   ├─ PART_Toolbar    : CalendarToolbar         (headerToolbar の解析結果を描画)
   └─ PART_ViewHost   : ContentControl          (現在ビューのコントロールを差し替え)
        ├─ DayGridView    : Grid(ヘッダ) + DayGridPanel
        ├─ TimeGridView   : ヘッダ + 終日 DayGridPanel + ScrollViewer[TimeAxis + TimeGridPanel]
        └─ ListView       : ScrollViewer + ItemsControl
```

- `DayGridPanel` / `TimeGridPanel` は独自 `Panel`。子要素の添付プロパティ（`GridColumn`, `Top秒`, `Height秒`, `GroupColumn/Count`）
  を読んで Arrange する。配置値は Core が計算し、Panel は px 変換のみ行う。
- イベント要素は `CalendarEventPresenter : ContentControl`（`EventTemplate` を適用、既定テンプレートは時刻＋タイトル）。
- dayGrid の段積みは「Measure で各イベント高さを取得 → Core の reposition に高さ関数として渡す → Arrange」の 2 段階。
- 「+N more」ポップアップは `Popup` / `Flyout`。

### 2.1 P2 時点の実装
- `EventCalendar`: 公開プロパティ `Events`, `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar`, `CalendarTheme`、
  通知 `DatesSet` / `DateClick` / `EventClick` / `EventDrop` / `EventResize` / `Select`（CLR イベント。その他はエンジンの通知を使う。RoutedEvent 化は見送り）、`OpenPopup(date)` / `ClosePopup()` / `PopupDate`。
  `new EventCalendar(engine)` でテスト用クロック付きエンジンを渡せる。
- `CalendarToolbar : Grid`: `Engine.Toolbar`（`ToolbarModel`）から Button / TextBlock を生成。Button は `Name="ec-<name>"`、
  Classes `ec-button ec-<name> [first|middle|last] [active]`、タイトルは `TextBlock.ec-title`。
- `DayGridView`: 子要素を持たない自前描画（`Render`）。固定ヘッダ（`DayGridHeader`）+ `ScrollViewer` 内の本体（`DayGridBody`）+
  ポップアップ（`DayGridPopup`、`Popup` ではなくビュー内のオーバーレイ。セル中央に置きグリッド内に収める）。Escape で閉じる。
- `TimeGridView`（P3）: 固定部（`TimeGridHeader`: 曜日行 + 終日行）+ `ScrollViewer` 内の本体（`TimeGridBody`: ラベル・スロット線・列・
  イベント・現在時刻線）。`ScrollOffset` で縦位置を読み書きできる。`DispatcherTimer`（30 秒）で nowIndicator を更新。
- カスタム描画は `CustomDrawEvent` イベント（`DrawingContext`, `Bounds`, `Event`, `Title`, `TimeText`, 解決済みブラシ, `IsTimed`, `Handled`）。
  文字列だけなら Core の `EventContent` Func。イベント要素の `ContentControl` 化と `EventTemplate` 等のテンプレートは後続。

## 3. テンプレート（Content 系オプションの置き換え）

| 参照 | Avalonia |
|---|---|
| eventContent | `EventTemplate`（DataContext=`EventContentContext { Event, TimeText, View }`） |
| dayCellContent | `DayCellTemplate`（`DayCellContext { Date, IsToday, AllDay, Text }`） |
| allDayContent | `AllDayTemplate` |
| moreLinkContent | `MoreLinkTemplate`（`MoreLinkContext { Count, Text }`） |
| noEventsContent | `NoEventsTemplate` |
| weekNumberContent | `WeekNumberTemplate` |
| customButtons | `CustomButtons`（Text/Command/IsActive）または `CustomToolbarItems`（任意 Control） |

テンプレート未指定時は文字列オプション（`AllDayContent` 等）を TextBlock で表示。

## 4. スタイル

- ビュー本体は自前描画のため、参照の CSS クラス（`ec-today` 等）に対応する Classes / 疑似クラスは持たない。
  スタイルで変えられるのはツールバー（`Button.ec-button`, `.ec-<名前>`, `.active`, `TextBlock.ec-title`）と枠。
- 色は 07 章の `CalendarTheme`（`EventCalendar.CalendarTheme`、Light/Dark）。ツールバーと枠用に、テーマ色を
  `EcBackgroundBrush`, `EcTextBrush`, `EcBorderBrush`, `EcButtonBackgroundBrush`, `EcButtonBorderBrush`,
  `EcButtonActiveBackgroundBrush`, `EcButtonActiveBorderBrush` としてコントロールのリソースに置く（Generic.axaml は DynamicResource で参照）。
- イベントの `ClassNames` は使わない（装飾は `CustomDrawEvent`）。

## 5. 入力

- `PointerPressed/Moved/Released/CaptureLost` と `KeyDown(Escape)` を Core の `InteractionController` へ。ドラッグ中はポインタキャプチャ。
- `IHitTester` は各ビューコントロールが実装（Panel 座標 → 日付・スナップ時刻）。
- 自動スクロールは `DispatcherTimer`（16ms）で `ScrollViewer.Offset` を更新。

## 6. テスト

`Avalonia.Headless` の `HeadlessUnitTestSession`（テスト側ヘルパー `Headless.Run`）で、ビュー生成・ナビゲーション・要素配置（Bounds）・ポインタ操作のシミュレーションを検証（08 章）。
