# 11. リソースとリソース系ビュー

参照: `plugins/resource-time-grid`、`plugins/timeline`、`plugins/resource-timeline`、`lib/resources.js`、
`lib/events.js eventIntersects`、`plugins/interaction/Action.svelte`（リソースをまたぐドラッグ）。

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

## 5. timelineDay / Week / Month / Year（P11）

参照: `plugins/timeline/{index.js,derived.js,lib.js,View.svelte,Event.svelte,NowIndicator.svelte}`、`styles/timeline.css`。

- **ビュー定義**（`ViewFamily.Timeline`、すべて `displayEventEnd=false`）:

  | ビュー | Duration | 主な既定 |
  |---|---|---|
  | timelineDay | 1 日 | dayHeaderFormat=weekday long、titleFormat=年月日、有効範囲の延長あり |
  | timelineWeek | 1 週 | 有効範囲の延長あり |
  | timelineMonth | 1 月 | slotDuration={days:1}、dayHeaderFormat=`WeekdayShortDay`（"10 Thu" / "10日(木)"）、titleFormat=年月 |
  | timelineYear | 1 年 | timelineMonth と同じ、titleFormat=年 |

  月・年表示は週の境界に揃えない（`ActiveRange` = `CurrentRange`）。`SlotDuration` が日数だけの値も受け付ける
  （時間グリッドでは 30 分として扱い、`SnapDuration` の既定も 30 分になる）。
- **オプション**: `SlotWidth`（既定 32 DIP、スロット 1 つの幅。0 以下は 32）、`MonthHeaderFormat`（既定 `MonthLong`、月の段）。
  コントロールのプロパティは `SlotWidth`（分類「Calendar Timeline」）。
- **月表示か**（`TimelineLayout.IsMonthView`）: `SlotDuration` に時刻の部分がない（`Seconds == 0`）とき。スロットは 1 日。
- **列（日）**: 日ごとに `slotMinTime`〜`slotMaxTime`（`flexibleSlotTimeLimits` を含め、時間グリッドと同じ計算を日ごとに行う）の
  スロット数 × `SlotWidth` の幅。月表示は表示幅を日数で割った幅（最小 `MinDayWidth` = 4em）。横にはみ出す分はスクロールする。
- **ヘッダーの段**（上から）: 月（月・年表示で、表示範囲がちょうど 1 か月なら省く）、週番号（`WeekNumbers`。ちょうど 1 週なら省く）、
  日、スロットの時刻（月表示以外）。時刻のラベルは `slotLabelInterval`（なければスロットが 1 時間未満で 2 つおき、それ以外は毎回）
  ごとで、最後のラベルは残りのスロットだけの幅。縦線はラベルの境と日の境だけに引く。
- **行**: 1 つ（リソース タイムラインはリソースごと、§6）。高さは中のイベントに合わせ（最小 `MinRowHeight`）、最後の行は
  表示の残りを埋める。
- **イベント**（lib.js createChunks）: 行ごとに、交わる日について見える時間を足した長さ（日の間の非表示時間は詰める）。
  X = 最初の日の左 + (見える開始 − その日の開始) ÷ スロット長 × `SlotWidth`。月表示では日単位で、幅は日数分 − 余白。
  縦は lib.js prepareChunks / layoutChunks: `LayoutGroup` が同じものを 1 単位にまとめ、先に置いたもので重なるものの
  一番上の隙間に置く（行の上端から 1、間隔 `EventGap`）。イベントの高さは一定（時刻とタイトルを 1 行）。リサイザーは左右。
- **背景イベント**: 行の高さいっぱい。月表示では終日の背景イベントだけ。
- **選択・プレビュー**: 選択は行の高さいっぱい。ドラッグ中のプレビューは同じ行の元イベント（ゴースト）と同じ高さに置く。
- **当たり判定**（Day.svelte dateFromPoint）: 月表示はその日（終日）、それ以外は日の開始 + snap × floor((x − 日の左) ÷
  (`SlotWidth` × snap ÷ スロット長))。`DateHit.Resource` は行のリソース。
- **現在時刻**: 月表示以外で、今日の列の位置に全行を貫く縦線と、ヘッダー下端の三角。
- **scrollTime**: 横方向。今日を表示していれば今日、そうでなければ最初の日の `scrollTime`（`slotMinTime`〜`slotMaxTime` に収める）
  の位置。月表示は今日の列。
- **UI**: ヘッダーは本体の横スクロールに追従し、リソースの見出し（§6）は縦スクロールに追従する。日・月・週の見出しは見えている
  範囲の中央に文字を置く（参照の sticky 相当）。ドラッグ中の自動スクロールは縦横両方。WinForms は横スクロールバーを持ち、
  Shift + ホイール（縦スクロールバーがなければホイールだけ）で横に動く（`ScrollOffsetX`）。

## 6. resourceTimelineDay / Week / Month / Year（P12）

参照: `plugins/resource-timeline/{index.js,View.svelte,Expander.svelte,lib.js,derived.js}`、`styles/sidebar.css`。

- **ビュー定義**: timelineDay / Week / Month / Year と同じ既定値で `HasResources`（§5 の表）。レイアウトは `TimelineLayout`。
- **行**: `ViewResources`（§3）ごとに 1 行。閉じた親の子孫は行にならない。イベントは §3 の所属の規則で行に置き、
  色は行のリソースから継ぐ。当たり判定の `Resource` は行のリソース。
- **サイドバー**（`TimelineLayout.SidebarWidth`）: 行ごとのリソース名（`ResourceLabelContent`）。幅は一番長い見出しに合わせる
  （表示幅の半分まで）。入れ子 1 段ごとに `IndentWidth`（1.25em のボタン + .25em）だけ字下げし、どれかのリソースに子があれば
  全行に開閉ボタンの場所を取る（derived.js nestedResources: 判定は全リソース）。`TimelineRow.LabelX` が見出しの左端。
- **開閉ボタン**（Expander.svelte）: 子を持つリソースの行に、1.25em 角のボタン（`TimelineRow.ExpanderBounds`）。表示は
  `icons.expand` / `icons.collapse`（既定 "+" / "−"、`TimelineRow.ExpanderText`）、ツールチップは `buttonText.expand` /
  `buttonText.collapse`（既定 "Expand" / "Collapse"、ja は「展開」/「折りたたむ」、`ExpanderToolTip`）。押すと
  `SetResourceExpanded` で開閉し、`ResourceExpandChanged`（コントロールにも同名の通知）が起きる。
- **初期状態**（lib.js isExpanded）: リソースの `Expanded`（`ResourceInput.Expanded`）があればそれ、なければ
  `ResourcesInitiallyExpanded`（既定 true）。開閉の状態は新しいリソースの一覧を渡すと初期状態に戻る。
  時間グリッドのリソース ビューは開閉に関係なく全リソースを列にする。
- **UI**: サイドバーは本体の縦スクロールに追従する。コントロールのプロパティ `ResourcesInitiallyExpanded`（分類「Calendar Resources」）。

## 7. テスト

- Core（`ResourceTests`）: 正規化（木・平らな順・Id の文字列化）、色の継承、`FilterEventsWithResources`、
  `ViewResources`（フィルター・プレースホルダー・リソース系以外は空）、`ResourceLabelContent`、日表示・週表示・
  `DatesAboveResources` の列とヘッダーと終日の段と現在時刻の線、リソースをまたぐドラッグと `Revert`、同じリソース内のドラッグ、
  選択がリソースに留まること、`DateClick` と `pointer` のリソース、ビュー定義。
- Core（`TimelineLayoutTests`）: ビュー定義と既定値、日の幅とスロットのラベルと縦線、slotMin/MaxTime と最後のラベル、
  時刻による配置と重なりの積み上げと日の始まりでの切り取り、行の伸び、`LayoutGroup` の単位、月・年表示（日の幅・月の段の有無・
  終日の当たり）、週番号の段、snap した当たり判定、現在時刻と scrollTime、背景イベント・ドラッグのプレビュー・選択。
- 各 UI: リソース日表示でイベントを隣のリソースへドラッグすると `ResourceIds` と `NewResource` が変わる。
  タイムラインの日表示が scrollTime まで横にスクロールし、イベントを 1 時間右へドラッグできる。
  リソース タイムラインで親の開閉ボタンを押すと子の行が消える。
- Core（`TimelineLayoutTests` の resourceTimeline の節）: 行と見出し・字下げ・サイドバーの幅・開閉ボタンとツールチップ、
  行ごとのイベントと色と当たり判定、開閉と通知、`ResourcesInitiallyExpanded` と `Expanded`、入れ子のないときの見出し位置と
  文言の上書き・日本語、行をまたぐドラッグでリソースが変わること。
