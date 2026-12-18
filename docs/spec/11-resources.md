# 11. リソースとリソース系ビュー

参照: `plugins/resource-time-grid`、`plugins/resource-timeline`、`lib/resources.js`、`lib/events.js eventIntersects`、
`plugins/interaction/Action.svelte`（リソースをまたぐドラッグ）。

## 1. データ

- `ResourceInput`（利用者の入力）: `Id`（文字列か数値。null は空文字）、`Title`、`EventBackgroundColor`、`EventTextColor`、
  `Expanded`（bool?）、`Children`、`ExtendedProps`。
- `CalendarResource`（正規化後）: 上の値に加えて木構造の `Level`（0 = 最上位）、`Parent`、`Children`。
  `CalendarResource.CreateResources` は **木の順の平らな一覧**（親の直後に子）を返す（参照 createResources）。
- イベントは `ResourceIds`（`EventInput.ResourceIds`、文字列化）でリソースに属する。
- エンジン: `Resources`（全リソース）、`ViewResources`（表示するリソース、§3）、`GetResourceById`、`FirstResourceOf(event)`、
  `ResourceLabelText(resource, date?)`、`IsResourceExpanded` / `SetResourceExpanded` と通知 `ResourceExpandChanged`（§6、P12）。
- `resources` オプションは新しい一覧を代入したときに正規化し直す（`events` と同じ）。リソースの非同期ソースと
  `refetchResources()` は対象外。

## 2. オプション

| オプション | 既定値 | 内容 |
|---|---|---|
| `Resources` | [] | リソースの入力 |
| `DatesAboveResources` | false | リソース付き時間グリッドで、日付を上段・リソースを下段にする |
| `FilterEventsWithResources` | false | どのリソースにも属さないイベントを（全ビューで）隠す |
| `FilterResourcesWithEvents` | false | リソース系ビューで、表示範囲にイベント（背景イベントを除く）のないリソースを隠す |
| `ResourceLabelContent` | null | `Func<ResourceLabelInfo, string?>`。null（または null を返す）ならリソースのタイトル |
| `ResourcesInitiallyExpanded` | true | リソース タイムラインで、子を持つリソースを最初に開いておくか |

コントロール: `CalendarResources`（3 UI 共通。Avalonia / WPF の `Resources` は UI フレームワークのリソース辞書なので別名、
WinForms も `CalendarEvents` に合わせた）と、`DatesAboveResources` / `FilterEventsWithResources` / `FilterResourcesWithEvents`
（分類「Calendar Resources」）。

## 3. 共通の規則

- **表示するリソース**（resource-time-grid/derived.js viewResources）: 全リソース → リソース タイムラインでは閉じた親の子孫を除く →
  `FilterResourcesWithEvents` ならイベントのあるものだけ → 1 つも残らなければ **Id が空のプレースホルダー 1 つ**（列/行が 1 つ出る）。
- **イベントの所属**: リソース系ビューでは、列/行のリソースが `ResourceIds` に含まれるイベントだけをその列/行に置く。
  `ResourceIds` が空のイベント（背景イベントも）はリソース系ビューには出ない（参照と同じ）。
- **色**: イベントの色 → **列/行のリソースの色**（リソース系以外のビューではイベントの最初のリソースの色）→ `eventBackgroundColor` → `eventColor`。
  文字色も同様（BaseEvent.svelte）。
- **当たり判定**: `DateHit.Resource` に列/行のリソースが入る。
- **操作**（Action.svelte）:
  - ドラッグ: 別リソースの上に動かすと、プレビューの `ResourceIds` が「元のリソースを除き、新しいリソースを足したもの」になる
    （`InteractionController.MoveResource`）。ドロップで保存し、`EventDrop` の `OldResource` / `NewResource` に入る
    （同じリソース内なら両方 null）。`Revert()` で元のリソースにも戻る。`DragConstraint` の候補にも新しい `ResourceIds` が入る。
  - 選択とリサイズは始めたリソースの中に留まる（ほかのリソースの上では位置を更新しない）。
  - `Select`・`SelectConstraint`・`DateClick` の引数の `Resource` にリソースが入る。
  - `pointer` オプションの仮イベントも、ポインターの下のリソースに属する。

## 4. resourceTimeGridDay / resourceTimeGridWeek（P10）

- ビュー定義は timeGridDay / timeGridWeek と同じ既定値（期間・見出し書式・題名書式・有効範囲の延長）で、`ViewDefinition.HasResources`。
  レイアウトは `TimeGridLayout` がそのまま扱う（`HasResources`）。
- **列**: リソースごとに表示日のグループ（既定）、`DatesAboveResources` なら日付ごとにリソースのグループ。
  `TimeGridColumn.Resource`、`EndsGroup`（グループの最後の列。最後の列は除く）。
- **ヘッダー**: 1 段目はグループ（リソース名、または日付）。グループに列が 2 つ以上あれば 2 段目に各列（日付、またはリソース名）。
  `TimeGridLayout.HeaderHeight` は 1 段か 2 段分。`DayGridHeaderCell.Resource` はリソース名のセルのリソース。
  日付の下に出るリソース名には `ResourceLabelInfo.Date` が入る。
- **終日の段**: グループごとに作る。リソースが上のときはそのリソースの連続した日、日付が上のときは列ごと（1 日幅）。
- **現在時刻の線**: 今日の列の上に引き、隣り合う列はまとめて 1 本にする（日付が上のとき・日表示ではリソースをまたぐ 1 本、
  リソースが上の週表示ではリソースごとに 1 本）。`TimeGridLayout.NowIndicators`（`NowIndicator` はその先頭）。
- 列の最小幅はなく、表示幅を列数で割る（参照の横スクロールと `datesAboveResources` 時の横方向の scrollTime は対象外）。

## 5. テスト

- Core（`ResourceTests`）: 正規化（木・平らな順・Id の文字列化）、色の継承、`FilterEventsWithResources`、
  `ViewResources`（フィルター・プレースホルダー・リソース系以外は空）、`ResourceLabelContent`、日表示・週表示・
  `DatesAboveResources` の列とヘッダーと終日の段と現在時刻の線、リソースをまたぐドラッグと `Revert`、同じリソース内のドラッグ、
  選択がリソースに留まること、`DateClick` と `pointer` のリソース、ビュー定義。
- 各 UI: リソース日表示でイベントを隣のリソースへドラッグすると `ResourceIds` と `NewResource` が変わる。
