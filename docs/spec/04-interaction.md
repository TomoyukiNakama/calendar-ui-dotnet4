# 04. インタラクション

参照: `packages/core/src/plugins/interaction/`, `tests/unit/interaction.test.js`, `docs/.../options/{editable,select*,drag*,resize*}.mdx`

## 1. 方針

- 操作ロジックは Core の `InteractionController`（状態機械）に置き、UI 層は次だけを担う:
  1. ポインタ入力（Down/Move/Up/Cancel、Esc キー）を論理座標で Core へ渡す
  2. ヒットテスト（座標 → `DateHit(Date, AllDay, IsDisabled)`。各レイアウトの `HitAt` / `AllDayHitAt` / `EventAt`、
     リサイズハンドルは `InteractionActions.ResizerAt`）
  3. 自動スクロール（`DragScroll`）の実行、カーソル形状の変更
- 操作中は Core がプレビュー用の一時イベント（`CalendarEngine.InteractionPreview`、Display=Preview）と
  元位置のゴースト（`GhostEventId`）、選択（`Selection`）、ポインタイベント（`PointerEvent`）を公開し、
  レイアウトが `IsPreview` / `IsGhost` / `Selection` 矩形として配置する。UI はゴーストを不透明度 0.5、プレビューを 0.8、
  選択を選択色 0.3 で描く（WinForms は背景色との合成で近似）。

### 1.1 API（実装）

| 型 | 役割 |
|---|---|
| `InteractionController`（`engine.Interaction`） | `PointerDownOnEvent` / `PointerDownOnResizer` / `PointerDownOnDate` / `PointerMove` / `PointerUp` / `Cancel` / `Hover` / `HoverEvent` / `ClickEvent` |
| `InteractionActions` | `interaction/lib` の純粋関数（`PrepareResize`、各候補計算、可否判定、`ScrollNearEdges`、`ResizerAt`） |
| エンジンの通知 | `DateClick`, `EventClick`, `EventPointerEnter/Leave`, `EventDragStart/Stop`, `EventDrop`, `EventResizeStart/Stop`, `EventResize`, `Select`, `Unselected`、メソッド `Unselect()` |
| UI コントロールの転送 | `DateClick`, `EventClick`, `EventDrop`, `EventResize`、選択は Avalonia `Select` / WinForms `DatesSelected`（`Control.Select()` と衝突するため） |

## 2. 状態機械

```
Idle ──Down(on event body, editable)──► PendingDrag ──Move ≥ EventDragMinDistance──► Dragging ──Up──► Drop処理 ─► Idle
  │                                         └─Up(移動量不足)──► Click (EventClick) ─► Idle
  ├─Down(on resizer)──► Resizing ──Up──► Resize処理 ─► Idle
  ├─Down(on empty cell, Selectable)──► PendingSelect ──Move ≥ SelectMinDistance──► Selecting ──Up──► Select ─► Idle
  │                                         └─Up──► DateClick ─► Idle
  └─Esc / Cancel（どの状態でも）──► 元に戻して Idle
```

## 3. 各操作

### 3.1 クリック・ホバー
- `DateClick`: 空きセルでのクリック（ドラッグ閾値未満）。timeGrid ではスナップした時刻を含む。
- `EventClick`: イベント上でのクリック。
- `EventPointerEnter/Leave`: イベント要素の出入り。
- `Pointer=true`: timeGrid でホバー位置にスナップした時刻の「ポインタイベント」を表示（参照 `pointer.mdx`）。

### 3.2 ドラッグ移動
- 可否: `event.StartEditable ?? event.Editable ?? EventStartEditable ?? Editable`（参照の優先順）。
- 時間差 `Delta` は「掴んだ位置の日時」と「現在の日時」の差。timeGrid では `SnapDuration ?? SlotDuration` 単位にスナップ、dayGrid は日単位。
- 終日枠 ⇔ 時間枠をまたぐ移動は**不可**（参照 `Action.svelte` は `newAllDay === allDay` のときだけ候補を更新する）。
  ポインタが別種の枠に入っても、プレビューは最後の有効位置に留まる。
- 制約はドラッグ**中**の各移動で評価する: `DragConstraint(info)` が false の位置は拒否され、プレビューは最後に許可された位置に留まる
  （拒否中は not-allowed カーソル）。ドロップ時に位置が変わっていれば `EventDrop`（`Revert()` 呼び出しで取り消し可）。
  リサイズ（`ResizeConstraint`）・選択（`SelectConstraint`）も同じ方式。
- 開始/終了で `EventDragStart` / `EventDragStop`。

### 3.3 リサイズ
- 可否: `event.DurationEditable ?? event.Editable ?? EventDurationEditable ?? Editable`。
- ハンドル: 終端（timeGrid は下端、dayGrid は右端）。`EventResizableFromStart=true` なら始端にも。
- 最小長: timeGrid は 1 スナップ、dayGrid は 1 日。`ResizeConstraint` → `EventResize`（`Revert()` 可）。

### 3.4 範囲選択
- `Selectable=true` のときのみ。選択範囲は `SelectBackgroundColor` で塗る。
- 選択単位: 終日枠/dayGrid は 1 日、timeGrid は `SnapDuration ?? SlotDuration`。確定時 `Select`（Start, End, AllDay）。
- `UnselectAuto=true` なら、カレンダー内の次のクリックで解除し `Unselected`（カレンダー外のクリックと `UnselectCancel` は後続）。
- 確定時に制約で拒否された位置にあれば選択は破棄される（参照と同じ）。

### 3.5 自動スクロール（DragScroll）
参照 `interaction/lib/utils.js` scrollNearEdges と同じ規則: 端から 24px 以内で、近いほど速く最大 8px/フレーム。

### 3.6 参照との差異
- `eventStartEditable` / `eventDurationEditable` の既定は未設定（`null`）。参照の既定 true は「editable に従う」と同じ効果になるよう、
  null のときは `Editable` を見る（参照では eventStartEditable=true が editable=false より優先されるが、既定値の組み合わせで差は出ない）。
- list ビューと「+N more」ポップアップ内のイベントはクリックのみ（ドラッグしない）。
- タッチの長押し（longPressDelay 系）は後続。

## 4. 受け入れ基準

- `interaction.test.js` の純粋関数部分（delta 計算、スナップ、制約）を Core テストとして移植し緑。
- 手動: 月/週/日ビューで、移動・リサイズ・選択・Esc キャンセル・Revert が Avalonia/WinForms 両方で同じ結果になる。
