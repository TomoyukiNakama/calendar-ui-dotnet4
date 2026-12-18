# 03. ビューと配置アルゴリズム

参照: `packages/core/src/storage/derived.js`, `lib/chunks.js`, `plugins/{day-grid,time-grid,list}/`

## 1. 日付範囲

すべて壁時計 `DateTime`、終端は排他的（[start, end)）。

### 1.1 currentRange（`storage/derived.js` currentRange）
`date` から:
- `Duration.Years` あり → その年の 1/1 を start
- `Duration.Months` あり → その月の 1 日を start
- `Duration.InWeeks` → `FirstDay` 以前で最も近い日を start
- それ以外 → `date` そのもの（0 時）
- end = start + Duration

### 1.2 activeRange
currentRange をビュー拡張で補正したもの:
- dayGridMonth: start を `FirstDay` 以前の最寄りへ、end を `FirstDay` 以後の最寄りへ（6 週固定ではなく必要週数）。
- timeGrid: `SlotMaxTime` が 24h を超える場合、end を延長（`time-grid/lib.js` setExtensions）。

### 1.3 viewDates
activeRange の各日から `HiddenDays` を除いた列。全日が非表示で `HiddenDays.Count < 7` の場合は、`Date` を次の表示可能日に移す。

### 1.4 ナビゲーション
`Next/Prev` は `DateIncrement ?? Duration` を `Date` に加減算（`lib/date.js` nextDate/prevDate: hiddenDays を考慮）。
`ValidRange` 外へは移動不可（ツールバーの prev/next を無効化）。`DatesSet` は activeRange が実際に変わったときだけ発火。

### 1.5 タイトル
`TitleFormat` で currentRange.start 〜 (currentRange.end − 1 日) を**範囲書式**で整形（`07` 章）。

## 2. ビュー定義（組み込みビュー既定）

| ビュー | Duration | 主なビュー既定 |
|---|---|---|
| dayGridMonth | 1 月 | dayHeaderFormat=weekday short, displayEventEnd=false, titleFormat=年月 |
| dayGridWeek | 1 週 | displayEventEnd=false |
| dayGridDay | 1 日 | dayHeaderFormat=weekday long, displayEventEnd=false |
| timeGridWeek | 1 週 | — |
| timeGridDay | 1 日 | dayHeaderFormat=weekday long, titleFormat=年月日 |
| listDay/Week/Month/Year | 1 日/週/月/年 | listDayFormat=weekday long, listDaySideFormat=年月日 long |
| resourceTimeGridDay/Week | 1 日/週 | timeGridDay/Week と同じ（11 章 §4） |
| timelineDay/Week/Month/Year、resourceTimeline… | 1 日/週/月/年 | 11 章 §5 |

組み込み既定ビューは `dayGridMonth`（参照はプラグイン登録順で決まるが、本実装は固定）。

## 3. 共通: Day と EventChunk

- **Day**（`lib/chunks.js` createDay）: `GridColumn, GridRow, DayStart, DayEnd, Disabled(validRange 外), Highlight, (Start, End: スロット時間範囲)`。
- **EventChunk**: イベントのうち 1 セル（または 1 行）に入る部分。`Event, Start, End, ZeroDuration, GridColumn, GridRow, Dates`
  ＋ビュー固有のレイアウト値。
- 交差判定: `event.Start < end && event.End > start`（`eventIntersects`）。
- 並び順: `EventFilter` 適用後、`EventOrder` があればそれで、なければ「Start 昇順、同時刻は終日優先」。

## 4. dayGrid（月/週/日）

### 4.1 グリッド
列数 = 表示曜日数（月表示は 7 − hiddenDays）、行数 = viewDates / 列数。`WeekNumbers` 時は各行先頭に週番号（`getWeekNumber(date, firstDay)`）。

### 4.2 チャンク生成（createAllDayChunks）
イベントごと・**行ごと**に、交差する非 disabled の日を集めて 1 チャンク（行をまたぐイベントは行数分に分割）。
`Dates` = 含む日付列、`GridColumn` = 先頭日の列。前後が切れている場合 `StartClipped/EndClipped` を立てる。

### 4.3 段積み（prepareAllDayChunks + repositionEvent）
1. 同じ起点セルのチャンクを `Prev` で連結、複数日チャンクは通過セルの `Long` リストに登録。
2. 各チャンクを順に `top = prev.bottom + gap`（初期 top=1）に置き、通過する長いチャンクと縦に重なれば下へずらす。
3. 高さは UI から `Func<EventChunk,double>`（既定: テーマの `EventHeight`）。
- `EventOrderStrict=false` のときは参照と同じく空きを詰める挙動、true のときは順序を厳守（参照 `eventorderstrict.md`）。

### 4.4 dayMaxEvents
true のとき、セル高さに収まらないチャンクを隠し、「+N more」リンク（`MoreLinkContent`）を表示。クリックで
その日のイベント一覧ポップアップ（タイトル=`DayPopoverFormat`、閉じるボタン=`ButtonText.Close`）。

### 4.5 P2 実装での確定事項・参照との差
- 配置は `DayGridLayout.Build(engine, width, viewportHeight, metrics)` が DIP 矩形まで計算する（UI は描画のみ）。
  寸法は `DayGridMetrics.FromFont(fontSize, lineHeight, smallLineHeight)` で UI のフォントから求める。
- 段積みで考慮する長いチャンクは「自分より先に置かれたもの」のみ（参照の repositionEvent と同じ結果になる順序で処理）。
- 行の高さ: dayMaxEvents=false のときは各行の最大 bottom + 余白、ビューポートが余ればすべての行に均等配分して埋める
  （参照の flex 行と同じ見た目）。足りなければ本体が縦スクロールする。dayMaxEvents=true のときは均等高さ（最小 = 日付行 + フッタ）。
- dayMaxEvents=true のときはフッタ（「+N more」の行）を常に確保する（参照は CSS で同等）。
- otherMonth は duration が月単位のビューのみ付与。
- `EventOrderStrict` は timeline 専用オプションのため後続フェーズ（02 章の表を参照）。

### 4.6 その他の装飾
今日（today）、`HighlightedDates`、他月日（otherMonth、月ビューのみ）、`Disabled`、曜日クラス（Sun..Sat）。
背景イベント（`Display=Background`）はセル全体の帯として描画し、段積み対象外。

## 5. timeGrid（週/日）

### 5.1 構成
上段: 日ヘッダ行 ＋ 終日スロット（`AllDaySlot`、dayGrid の 4.2–4.3 をそのまま 1 行で使う）。
下段: 左サイドバー（時刻ラベル）＋ 日ごとの列、スクロール可能。

### 5.2 スロット
- 時間範囲 `[SlotMinTime, SlotMaxTime)`。`FlexibleSlotTimeLimits` 時は表示中イベントに合わせて拡張（`time-grid/derived.js` slotTimeLimits）。
- スロット数 = 範囲 / `SlotDuration`、1 スロットの高さ = `SlotHeight`。
- ラベル間隔 `SlotLabelInterval` 省略時は自動（`slotLabelPeriodicity`: 30 分未満のスロットなら 1 時間ごと等）。
- 初期スクロール位置 = `ScrollTime`。

### 5.3 チャンク生成（time-grid/lib.js createChunks）
各日の `[day.Start, day.End)` と交差する時間イベントごとに 1 チャンク:
`Top = (chunk.Start − day.Start) 秒`, `Height = (chunk.End − chunk.Start) 秒`, `MaxHeight = (day.End − chunk.Start) 秒`。
px 変換: `px = 秒 / SlotDuration秒 * SlotHeight`。最小高さはテーマ値（ゼロ長イベントも見えるように）。

### 5.4 重なり列配置（groupChunks）
列（日）ごとに Start 順で走査。現在グループの end より前に始まるチャンクは同グループに入り、
「最後の要素の End ≤ chunk.Start」である最初の段列に置く（なければ新段列）。グループ end を更新。
描画幅 = 列幅 / group.Columns.Count、左 = groupColumn × 幅。
`SlotEventOverlap=true` のときは参照 CSS と同様に後続列を重ねて広げる（幅係数は 05/06 章で共通定数化）。

### 5.5 nowIndicator
`NowIndicator=true` のとき、今日の列に現在時刻の水平線。1 分ごとに更新（UI 層のタイマー）。

### 5.6 P3 実装での確定事項・参照との差
- 配置は `TimeGridLayout.Build(engine, width, metrics, measureText)`。サイドバー幅 = 最も広いラベル（と終日ラベル）+ 左右 .75rem + 境界 1。
  固定部（ヘッダ行 + 終日行、`FixedHeight`）と本体（`BodyHeight` = スロット数 × SlotHeight、縦スクロール）に分かれる。
- スロット線: ラベル位置は実線、グループ内のスロット境界は点線（SlotLines.svelte）。先頭ラベルは描かない。ラベルは線上に縦中央揃え・右寄せ。
- イベントの高さ = 長さ/SlotDuration × SlotHeight（ゼロ長は 1 スロット分、日の終わりで頭打ち）。最小高さは設けない（参照どおり）。
- 幅: 最大幅 = 列幅 − EventColumnGap を group の列数で等分。`SlotEventOverlap` 時は幅 = 1 分 × 0.5 × (1 + n − groupColumn)、
  描画順は groupColumn 昇順（参照の z-index）。重なりの区切りとして背景色の 1px 枠を描く（参照の box-shadow 相当）。
- 終日行: 段積みの初期 top = 1（AllDayEvent.svelte）、高さ = max(SlotHeight, 内容 + gap) + 境界 1。dayMaxEvents は適用しない（参照どおり）。
- 背景イベント（時間指定・終日とも）は本体の列全体の時間帯に、終日の背景イベントは終日行にも描く。
- 初期スクロール = (scrollTime − slotMin)/SlotDuration − 0.5 スロット。ビュー種別・表示開始日・scrollTime が変わったときだけ適用する。
- nowIndicator は UI のタイマー（30 秒）で再レイアウト。今日の列だけに 2px の線と列の左端に直径 12 の点。

## 6. list

- activeRange の各日で、イベントがある日だけ見出し（左 `ListDayFormat`、右 `ListDaySideFormat`）＋行を出す。
- 行: 色タグ（イベント色の丸）、時刻（終日は `AllDayContent` 文言）、タイトル。
- 1 件もなければ `NoEventsContent` を中央表示、クリックで `NoEventsClick`。
- 複数日イベントは各日に表示（時刻表記は日ごとのチャンク範囲）。

### 6.1 P4 実装での確定事項
- 配置は `ListLayout.Build(engine, width, metrics)`。見出し・行の高さは 1 行 + 上下 .5em、左右余白 1.5em（`ListMetrics.FromFont`）。
- 時刻列は「時刻テキスト幅 + 余白」と 8em の大きい方の幅で取り、タイトルの開始位置を揃える（参照は flex で時刻幅のみ。見やすさのための差）。
- 終日イベントは時刻を出さない（参照 createDefaultEventContent と同じ）。各日の行の時刻はその日に切った範囲（`22:00～0:00` など）。
- 日見出しはスクロール中も上端に固定（days.css sticky）、次の見出しに押し上げられる。範囲が変わったらスクロール位置を先頭に戻す。
- `NoEventsClick` は `Action<CalendarView>` のオプション。`ListLayout.ClickNoEvents(x, y)` で UI から呼ぶ。
