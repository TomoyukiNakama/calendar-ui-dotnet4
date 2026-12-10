---
name: ref-lookup
description: Find where a feature, option, method or behavior is defined and implemented in the Svelte reference (refs/calendar, EventCalendar v5.23) so it can be ported to C#. Use when asked how the reference does something, what an option's default or semantics are, or before porting any option/view/interaction.
---

# 参照実装の引き方（refs/calendar）

`refs/calendar` は読み取り専用。編集しない。

## 1. まず仕様（ドキュメント）

| 知りたいこと | 場所 |
|---|---|
| オプションの意味・既定値・例 | `refs/calendar/docs/src/content/docs/options/<optionname小文字>.mdx`（または `.md`） |
| メソッド | `refs/calendar/docs/src/content/docs/methods/_<name小文字>.md` |
| Event / Duration / View / Resource オブジェクト | `refs/calendar/docs/src/content/docs/{event-object,duration-object,view-object,resource-object}.md` |
| 使用例（シナリオ） | `refs/calendar/docs/src/content/docs/examples/*.mdx` |
| 型（公開 API の正） | `refs/calendar/packages/core/types/index.d.ts` |

## 2. 次に実装

| 対象 | 場所 |
|---|---|
| 全体の既定値・パーサ・ビュー別オプションのマージ | `packages/core/src/storage/options.js` |
| 派生状態（currentRange, activeRange, viewDates, 並び替え, タイトル） | `packages/core/src/storage/derived.js` |
| 副作用（イベント取得、datesSet 発火、lazyFetching） | `packages/core/src/storage/effects.js` |
| 日付・Duration | `packages/core/src/lib/date.js`, `lib/range.js` |
| イベント正規化・交差判定・既定コンテンツ | `packages/core/src/lib/events.js` |
| チャンク生成・終日段積み | `packages/core/src/lib/chunks.js` |
| 書式（Intl） | `packages/core/src/lib/derived.js`, `lib/content.js` |
| 月/週(dayGrid) | `packages/core/src/plugins/day-grid/`（`index.js`=ビュー既定, `derived.js`=グリッドとチャンク） |
| 時間グリッド | `packages/core/src/plugins/time-grid/`（`lib.js`=チャンク/重なり列, `derived.js`=スロット/スナップ, `options.js`） |
| リスト | `packages/core/src/plugins/list/` |
| ドラッグ/リサイズ/選択 | `packages/core/src/plugins/interaction/`（`Action.svelte`=状態遷移, `lib/actions.js`=候補計算, `lib/utils.js`=自動スクロール） |
| 見た目（色・寸法） | `packages/core/src/styles/*.css`（`theme.css` が CSS 変数） |
| 単体テスト | `refs/calendar/tests/unit/*.test.js` |

## 3. 手順

1. `Grep` でオプション名（camelCase）を `refs/calendar/packages/core/src` に対して検索し、既定値（`createOptions`）・パーサ（`createParsers`）・使用箇所を確認する。
2. ドキュメントの `.mdx` で意図と例を確認する。
3. 回答・移植時は「参照ファイル:行」を必ず添える。
4. 注意: 参照実装の `Date` は **UTC フィールドを壁時計として使う**（`getUTCDay()` 等）。C# では `DateTime`(Kind=Unspecified) にそのまま対応させる。
5. 本プロジェクトでの扱い（○/△/後/×）は `docs/spec/02-api.md` §6 の対応表を確認する。
