# 10. WPF 実装仕様

前提: .NET Framework 4.8 の WPF（`UseWPF`）。追加のパッケージ依存はない。Avalonia 版（05 章）と同じ構成を
WPF の API に置き換えたもので、配置はすべて Core のレイアウト（03 章）、操作は `InteractionController`（04 章）を使う。

## 1. 公開コントロール

```xml
<Window xmlns:cal="urn:calendarui-wpf">
  <cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark"
                     HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek"
                     Events="{Binding Events}" Editable="True" />
</Window>
```

- `CalendarUI.Wpf.EventCalendar : Control`。既定スタイルはこのアセンブリの `Themes/Generic.xaml`（`ThemeInfo` 属性）。
  アプリ側でスタイルを読み込む必要はない（Avalonia 版と違う点）。
- XML 名前空間は `urn:calendarui-wpf`（`XmlnsDefinition`。`CalendarUI.Wpf` と Core の `CalendarUI` を含む）。
  `clr-namespace:CalendarUI.Wpf;assembly=CalendarUI.Wpf` でもよい。
- オプションは依存関係プロパティ。種類と文字列形式は Avalonia 版と同じ（09 章 §3）。追加で `Events`, `View`, `FirstDay`, `DayMaxEvents`,
  `WeekNumbers`, `Culture`, `HeaderToolbar`, `CalendarTheme`。`View` は既定で双方向バインド（ビュー ボタンでも変わる）。
- 通知は CLR イベント（Avalonia 版と同じ名前: `DatesSet`, `DateClick`, `EventClick`, `EventDrop`, `EventResize`, `Select`,
  `CustomDrawEvent`）。その他は `Engine` の通知を使う。
- メソッド: 02 章 §4 の委譲に加え、`OpenPopup` / `ClosePopup` / `ClickToolbarItem(name)` / `Redraw()`。`CurrentView` で表示中のビュー要素を取れる。

## 2. 構造と描画

- テンプレート: `DockPanel` に `PART_Toolbar`（`CalendarToolbar`）と、枠 `Border` 内の `PART_ViewHost`（`ContentPresenter`）。
- ツールバー: `Grid` の 3 列に `StackPanel`。ボタンは `ToolbarButton : Button`（`IsActive`, `CornerRadius` 依存関係プロパティ）。
  グループ内は角の丸めを位置で変え、境界線を 1px 重ねる。タイトルは `ToolbarStyles.TitleStyleKey` のスタイル。
- ビュー（`DayGridView` / `TimeGridView` / `ListView`）は子要素を固定で持つ `CompositeElement` で、
  ヘッダ・`ScrollViewer` 内の本体・ポップアップを `OnRender` で自前描画する。描画内容は Avalonia 版と同じ。
  - 角ごとに半径が違う角丸（切れたイベントの端）は `StreamGeometry` で描く。
  - 「+N more」ポップアップの影は CSS の box-shadow の代わりに薄い縁取りで描く。
  - 文字は `FormattedText`（`PixelsPerDip` 指定）。フォント・DPI の変更で描画情報を作り直す。
- **スクロールバーの幅**: WPF の `ScrollViewer` はスクロールバーの分だけ内容の幅を減らす（Avalonia は重ねて表示する）。
  本体が表示域より高いときは `SystemParameters.VerticalScrollBarWidth` を引いた幅で配置し直し、ヘッダと列をそろえる。
- テーマ: `CalendarTheme` の色を `EcBackgroundBrush` などのブラシ リソースとしてコントロールの `Resources` に入れ、
  Generic.xaml のスタイルは `DynamicResource` で参照する（Avalonia 版と同じキー）。

## 3. 入力

- 本体は `InteractiveSurface`: 左ボタンの押下・移動・離す・キャプチャ喪失・マウスの離脱を `InteractionController` に渡す。
  カーソル（移動・リサイズ・不可・手）と端での自動スクロール（16ms の `DispatcherTimer`）も Avalonia 版と同じ。
- Esc で操作の取り消し、ポップアップを閉じる。
- テスト用に `PointerDown/PointerMove/PointerUp`（internal）を直接呼べる。`InteractiveSurface.SimulatedInput` を立てると
  実マウスを無視し、キャプチャもしない（キャプチャ時に実カーソル位置の MouseMove が来て操作が動くため）。

## 4. デザイナー

### 4.1 コントロール側（`CalendarUI.Wpf`）

- 依存関係プロパティに `[Category]`（Calendar / Calendar Time Grid / Calendar Interaction / Calendar Appearance）と
  `[Description]` を付け、プロパティ ウィンドウで分類と説明が出る。`View` はビュー名の候補、`CalendarTheme` は Light / Dark を選べる
  （Core の型コンバーター、09 章 §1）。`Engine` などは `[Browsable(false)]`。

### 4.2 デザイン時アセンブリ（`CalendarUI.Wpf.Design`）

Visual Studio の WPF デザイナー（.NET Framework 用の XAML デザイナー）の拡張機能（`Microsoft.Windows.Design.Extensibility` /
`.Interaction` 4.3）で作る。デザイナーは `CalendarUI.Wpf.dll` の隣の `Design` フォルダーにある `CalendarUI.Wpf.Design.dll` を読む。

- `[assembly: ProvideMetadata(typeof(Metadata))]` の属性テーブル:
  - `EventCalendar` に右クリック メニュー（`EventCalendarContextMenu : PrimarySelectionContextMenuProvider`）を付ける。
  - 内部で作る部品（`CalendarToolbar`, `ToolbarButton`, `CompositeElement`, 各ビュー）は `ToolboxBrowsable(false)` でツールボックスから隠す。
- 右クリック メニュー「Calendar」（WinForms のスマートタグ・動詞に当たる）:
  - **View** ▸ ビュー名（基本 4 ビューを先頭に全ビュー）: `View` を XAML に書く。現在の値にチェック。
  - **Theme** ▸ Light / Dark: `CalendarTheme` を XAML に書く（型コンバーターで `CalendarTheme="Dark"`）。
  - **Preview (not saved)** ▸ Previous / Next / Today: デザイン画面上のコントロールの表示日付だけを動かす。XAML は変えない。
  - 書き込みは `ModelItem.Properties[…].SetValue` を編集スコープ内で行うので、元に戻せる。
  - メニューの中身は設計 API に依存しない `DesignActions`（`IDesignTarget` に対する操作）にまとめ、テストする。
- ツールボックスのアイコン: 埋め込みリソース `CalendarUI.Wpf.EventCalendar.Icon.png`（16×16）。
- 配布: WPF パッケージの `lib/net48/Design/CalendarUI.Wpf.Design.dll`。利用側の参照には入らない（compile / runtime 資産は
  `CalendarUI.Wpf.dll` のみ。確認済み）。ソースを参照するプロジェクト向けに、ビルド時に `CalendarUI.Wpf` の出力の `Design` フォルダーにもコピーする。
- ビルド条件: 拡張機能の DLL は Visual Studio にだけ含まれる（再配布しない、`Private=false`）。`WpfDesign.props` が
  Visual Studio 18 / 2022 のインストールから探し、`WpfDesignAssembliesDir` で指定もできる。見つからなければ
  デザイン時アセンブリは空になり、パッケージにも入らない（WPF のテストのうちデザイナーの分も除外される）。
- 制限:
  - WinForms 版のような「デザイン画面上でツールバーのボタンを押す」操作はない（デザイナーがクリックを選択に使うため）。代わりにメニューを使う。
  - Visual Studio の「新しい WPF XAML デザイナー（.NET Framework 用）」を有効にした場合、この拡張は読まれない
    （新方式は別の拡張 API）。分類・説明・型コンバーターはどちらでも効く。

## 5. テスト（`CalendarUI.Wpf.Tests`）

- 各テストを新しい STA スレッドで実行し、画面外（-20000, -20000）に枠なしウィンドウを出す（`Wpf.Run` / `Wpf.DoEvents`）。
  対話型のデスクトップ セッションが必要。
- デザイナー（`DesignerTests`）: 属性テーブル（メニュー、ツールボックスから隠す型、アイコン）、メニューの構成、
  `DesignActions` の動作（View / Theme は書き込み、Preview は書き込まない）、プロパティの分類と説明。
- 月表示の配置とツールバー、ボタンでの移動とビュー切り替え、プロパティの反映、ポップアップ、スクロールと
  `ObservableCollection` の追従、scrollTime、リストのクリック、時間グリッドのドラッグ、月表示の選択とクリック、
  `RenderTargetBitmap` でのカスタム描画とダークテーマの色、`XamlReader` での属性指定。
