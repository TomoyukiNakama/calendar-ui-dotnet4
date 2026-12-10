# 06. WinForms 実装仕様

## 1. 公開コントロール

```csharp
var cal = new EventCalendarControl { Dock = DockStyle.Fill };
cal.View = "dayGridMonth";
cal.CalendarEvents = new[] { new EventInput { Title = "会議", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = ... } };
cal.EventClick += (s, e) => MessageBox.Show(e.Event.Title);
```

- `EventCalendarControl : Control`（`UserControl` ではなく軽量な Control）。`DoubleBuffered=true`、
  `SetStyle(AllPaintingInWmPaint | OptimizedDoubleBuffer | ResizeRedraw | UserPaint | Selectable)`。
- デザイナ対応: 主要オプションをカテゴリ別にプロパティ グリッドへ出し、専用デザイナー（スマートタグ・デザイン時のツールバー操作）を持つ。詳細は 09 章。`CalendarEvents` はデザイナ非シリアライズ。
- オプション・メソッド・イベントは 02 章に準拠（.NET の `event EventHandler<T>`）。

- **events オプションは `CalendarEvents` プロパティ**（`Component.Events` が既にあるため）。`INotifyCollectionChanged` なら変更を追従。

### 1.1 P2 時点の実装
- プロパティ `CalendarEvents`, `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar`, `CalendarTheme`、
  読み取り専用 `DayGridLayout`, `BodyBounds`, `ScrollOffset`, `PopupDate`。
- メソッド `OpenPopup(date)`, `ClosePopup()`, `ClickToolbarItem(name)`, `PerformCalendarLayout()`。通知 `DatesSet`。
- 「+N more」ポップアップは `ToolStripDropDown` ではなくコントロール内にオーナードロー（Avalonia と同じ配置規則。
  外側クリック / × / Escape で閉じる）。dayGrid でも行が収まらなければ `VScrollBar` を表示。

- P3: `TimeGridLayout` プロパティ、`ScrollOffset` は設定も可。時間グリッドの描画は `EventCalendarControl.TimeGrid.cs`（partial）。
  nowIndicator は `System.Windows.Forms.Timer`（30 秒）で再レイアウト。
- `TextRenderer` は `PreserveGraphicsClipping` 時に `TranslateTransform` 後の `IntersectClip` を正しく扱えないため、
  平行移動後にクリップを足さない（文字は描画矩形で切れる）。

## 2. 描画方式

- **全面オーナードロー**（ツールバー・ヘッダ・セル・イベント・時刻軸）。子コントロールは使わず、例外として
  - timeGrid / list の縦スクロールに `VScrollBar` を 1 つ
  - 「+N more」ポップアップに `ToolStripDropDown`（中に小さなオーナードロー Control をホスト）
- 内部に「ビジュアルツリー」相当の矩形リスト（`RenderItem { Kind, Bounds, Chunk/Day/Button }`）を
  レイアウトパスで作り、Paint・ヒットテスト・ツールチップ・アクセシビリティで共用する。
- 文字は `TextRenderer.DrawText`（GDI、ClearType）。省略記号は `TextFormatFlags.EndEllipsis`。
  `Graphics.TranslateTransform`/クリップを効かせるため常に `PreserveGraphicsTranslateTransform | PreserveGraphicsClipping` を付ける。
- 角丸・半透明（背景イベント、選択範囲、ドラッグ中ゴースト）は `Graphics` + `GraphicsPath` + アルファ付き `SolidBrush`。
- 無効化範囲: ドラッグ中は変化したチャンクの矩形のみ `Invalidate(Rectangle)`。

## 3. カスタム描画（Content 系オプションの置き換え）

| 参照 | WinForms |
|---|---|
| eventContent | `CustomDrawEvent` イベント（`Graphics`, `Bounds`, `Event`, `Title`, `TimeText`, `Background`, `Foreground`, `IsTimed`, `Handled`）。文字列だけなら Core の `EventContent` Func |
| dayCellContent | 後続 |
| moreLinkContent | `MoreLinkContent` Func（文字列） |
| allDayContent / noEventsContent | 文字列オプション |
| customButtons | `CustomButtons`（Text, Click, Active）— ツールバー上にオーナードローボタンとして描画 |

`CustomDrawEvent` で `e.Handled=true` にすると既定描画を抑止する（dayGrid のバー、ポップアップ、終日行、timeGrid のイベント。list の行は対象外）。
ゴースト・プレビューの色は背景色と合成済みの値が `Background` / `Foreground` に入る。

テーマ: `CalendarTheme` を直接参照して描く。`VScrollBar` はネイティブコントロールのためダークテーマでも OS の配色のまま（既知の制限）。

## 4. DPI・フォント

- サンプルの `app.config` で `<System.Windows.Forms.ApplicationConfigurationSection><add key="DpiAwareness" value="PerMonitorV2"/>`。
- テーマ寸法は DIP で保持し、`DeviceDpi / 96f` を掛けて px 化。`DpiChangedAfterParent` で再レイアウト。
- フォントは `Control.Font` を基準に派生（イベント・週番号 0.85 倍、タイトル 1.57 倍太字、‹ › 1.3 倍）。

## 5. 入力

- `OnMouseDown/Move/Up`, `OnMouseCaptureChanged`, `OnKeyDown(Escape)`, `OnMouseWheel`（timeGrid のスクロール）を Core の `InteractionController` へ。
- カーソル: イベント上=Hand（編集可なら SizeAll）、リサイズハンドル=SizeNS / SizeWE。
- 自動スクロールは `System.Windows.Forms.Timer`（16ms）。
- ツールチップ: イベント上ホバーでタイトル＋時刻（`ToolTip` コンポーネント、無効化可能 `ShowEventToolTips`）。

## 6. テスト

コントロールを `DrawToBitmap` で描画し、RenderItem の矩形とヒットテスト結果を検証。画素比較は行わない（フォント差で不安定なため）。
