# 06. WinForms 実装仕様

## 1. 公開コントロール

```csharp
var cal = new EventCalendarControl { Dock = DockStyle.Fill };
cal.View = "dayGridMonth";
cal.Events.Add(new EventInput { Title = "会議", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = ... });
cal.EventClick += (s, e) => MessageBox.Show(e.Event.Title);
```

- `EventCalendarControl : Control`（`UserControl` ではなく軽量な Control）。`DoubleBuffered=true`、
  `SetStyle(AllPaintingInWmPaint | OptimizedDoubleBuffer | ResizeRedraw | UserPaint | Selectable)`。
- デザイナ対応: 主要オプションに `[Category("Calendar")]`, `[DefaultValue]` を付与。`Events` はデザイナ非シリアライズ。
- オプション・メソッド・イベントは 02 章に準拠（.NET の `event EventHandler<T>`）。

## 2. 描画方式

- **全面オーナードロー**（ツールバー・ヘッダ・セル・イベント・時刻軸）。子コントロールは使わず、例外として
  - timeGrid / list の縦スクロールに `VScrollBar` を 1 つ
  - 「+N more」ポップアップに `ToolStripDropDown`（中に小さなオーナードロー Control をホスト）
- 内部に「ビジュアルツリー」相当の矩形リスト（`RenderItem { Kind, Bounds, Chunk/Day/Button }`）を
  レイアウトパスで作り、Paint・ヒットテスト・ツールチップ・アクセシビリティで共用する。
- 文字は `TextRenderer.DrawText`（GDI、ClearType）。省略記号は `TextFormatFlags.EndEllipsis`。
- 角丸・半透明（背景イベント、選択範囲、ドラッグ中ゴースト）は `Graphics` + `GraphicsPath` + アルファ付き `SolidBrush`。
- 無効化範囲: ドラッグ中は変化したチャンクの矩形のみ `Invalidate(Rectangle)`。

## 3. カスタム描画（Content 系オプションの置き換え）

| 参照 | WinForms |
|---|---|
| eventContent | `DrawEvent` イベント（`Graphics`, `Bounds`, `Event`, `TimeText`, `State`, `DrawDefault()`）。`EventContent` Func で文字列だけ差し替えも可 |
| dayCellContent | `DrawDayCell` イベント / `DayCellContent` Func |
| moreLinkContent | `MoreLinkContent` Func（文字列） |
| allDayContent / noEventsContent | 文字列オプション |
| customButtons | `CustomButtons`（Text, Click, Active）— ツールバー上にオーナードローボタンとして描画 |

`DrawEvent` で `e.Handled=true` にすると既定描画を抑止する。

## 4. DPI・フォント

- サンプルの `app.config` で `<System.Windows.Forms.ApplicationConfigurationSection><add key="DpiAwareness" value="PerMonitorV2"/>`。
- テーマ寸法は DIP で保持し、`DeviceDpi / 96f` を掛けて px 化。`DpiChangedAfterParent` で再レイアウト。
- フォントは `Control.Font` を基準に、タイトルは 1.25 倍・太字など 07 章の比率で派生。

## 5. 入力

- `OnMouseDown/Move/Up`, `OnMouseCaptureChanged`, `OnKeyDown(Escape)`, `OnMouseWheel`（timeGrid のスクロール）を Core の `InteractionController` へ。
- カーソル: イベント上=Hand（編集可なら SizeAll）、リサイズハンドル=SizeNS / SizeWE。
- 自動スクロールは `System.Windows.Forms.Timer`（16ms）。
- ツールチップ: イベント上ホバーでタイトル＋時刻（`ToolTip` コンポーネント、無効化可能 `ShowEventToolTips`）。

## 6. テスト

コントロールを `DrawToBitmap` で描画し、RenderItem の矩形とヒットテスト結果を検証。画素比較は行わない（フォント差で不安定なため）。
