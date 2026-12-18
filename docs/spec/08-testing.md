# 08. テスト方針

## 1. 層別

| 層 | プロジェクト | 内容 |
|---|---|---|
| Core 単体 | `CalendarUI.Core.Tests` | 日付計算、Duration 解析、イベント正規化、オプション解決、範囲・ナビゲーション、配置アルゴリズム、操作状態機械 |
| Avalonia | `CalendarUI.Avalonia.Tests`（Avalonia.Headless） | ビュー生成、プロパティ→Engine 反映、要素 Bounds、ポインタ操作シミュレーション |
| WinForms | `CalendarUI.WinForms.Tests` | RenderItem 矩形、ヒットテスト、DPI スケール、`DrawToBitmap` が例外なく完走 |
| WPF | `CalendarUI.Wpf.Tests`（STA スレッド・画面外ウィンドウ） | ビュー生成、プロパティ→Engine 反映、ツールバー、ポインタ操作、`RenderTargetBitmap` での描画、XAML 属性（10 章 §5） |
| 手動受け入れ | samples 3 種 | 下記チェックリスト |

### 1.1 Avalonia テストの書き方（net48 の制約）

`Avalonia.Headless.XUnit` は使わない。同パッケージは `xunit.execution.dotnet` 向けにビルドされているが、net48 の xUnit 2 は
`xunit.execution.desktop` を使うため、`[AvaloniaFact]` のテストが**エラーなしで 0 件検出**になる（2026-12-10 確認）。
代わりに通常の `[Fact]` 内で `Headless.Run(() => { ... })`（`tests/CalendarUI.Avalonia.Tests/Headless.cs`）を使い、
UI スレッド上でテストコードを実行する。`xunit.runner.json` で `appDomain: denied` を指定している。

## 2. 参照テストの移植

`refs/calendar/tests/unit/` を Core テストに移植する（JS の `Date` は UTC フィールド=壁時計なので、`new Date(Date.UTC(y,m,d,h))` は `new DateTime(y,m+1,d,h)` に読み替え）。

| 参照 | 移植先 | フェーズ |
|---|---|---|
| `date.test.js` | `DateMathTests`, `DurationTests`（壁時計部分のみ。オフセット/IANA/DST の経路は後続のタイムゾーン対応で移植） | P1 ✅ |
| `events.test.js` | `EventNormalizationTests`（✅ P1）, `ChunkTests`（P2–P3） | P1–P3 |
| `interaction.test.js` | `InteractionTests` | P5 |
| `timeline-layout.test.js`, `zones/*` | — | 後続 |

e2e（`tests/e2e/*.spec.js`）はシナリオの出典として使い、Avalonia Headless テストに必要なものだけ書き直す。

## 3. 受け入れチェックリスト（v1.0、両 UI で実施）

- [ ] 4 ビューの切替、prev/next/today、タイトル表記（en-US / ja-JP）
- [ ] 月表示: 複数日イベントの段積み、行またぎ分割、dayMaxEvents と +N ポップアップ、他月日の淡色
- [ ] 週/日表示: 終日枠、重なりイベントの列分割、nowIndicator、scrollTime、slotMin/MaxTime
- [ ] リスト: 日見出し、イベント無し表示
- [ ] hiddenDays / firstDay / validRange / highlightedDates / weekNumbers
- [ ] ドラッグ移動（日またぎ・終日⇔時間枠）、リサイズ、範囲選択、Esc キャンセル、Revert、各 Constraint
- [ ] ライト/ダークテーマ、高 DPI（150%/200%）で崩れない
- [ ] 2,000 イベント/月で操作がもたつかない（01 章 §5）
