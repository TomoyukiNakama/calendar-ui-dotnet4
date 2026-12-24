---
name: port-feature
description: Step-by-step workflow for porting one option, view or interaction from the Svelte reference (refs/calendar) into this .NET Framework 4.8 / .NET 10 calendar - Core logic with tests first, then the Avalonia, WinForms and WPF layers, then updating the spec tables. Use whenever implementing a feature listed in docs/spec/02-api.md or a roadmap phase.
---

# 機能移植ワークフロー

引数: 移植対象（例 `dayMaxEvents`、`timeGridWeek`、`eventResize`）。

## 0. 確認
- `docs/spec/02-api.md` §6 でその項目の状態（○/△/後/×）とフェーズを確認。「後」「×」なら実装せずユーザーに確認する。
- 該当する仕様章（03〜07）を読む。仕様が曖昧・参照と食い違う場合は、**先に仕様書を修正**してから実装する。

## 1. 参照を読む（`/ref-lookup`）
- ドキュメント `.mdx`、既定値、使用箇所、関連する unit テストを特定し、挙動を箇条書きにまとめる。

## 2. Core（`src/CalendarUI.Core`, netstandard2.0）
- オプションは `CalendarOption<T>` 記述子として既定値・パーサを定義し、`CalendarOptions`/`ViewOptions` に型付きプロパティを追加。
  ビュー別既定がある場合はビュー定義にも追加。
- ロジックは UI 非依存に。ピクセルではなく論理単位（列/行/秒/段）を出力。
- テストを先に書く（`tests/CalendarUI.Core.Tests`）。参照 unit テストがあれば移植し、JS の `Date.UTC(y, m, d, …)` は
  `new DateTime(y, m + 1, d, …)` に読み替える（月が 0 始まりである点に注意）。

## 3. Avalonia（`src/CalendarUI.Avalonia`, Avalonia 11.3.x）
- `EventCalendar` に `StyledProperty` を追加し `Engine` へ委譲。描画が変わるならビューコントロール/Panel/ControlTheme を更新。
- Content 系は `DataTemplate` プロパティで提供（`docs/spec/05-avalonia.md` §3）。
- Headless テストを追加。

## 4. WinForms（`src/CalendarUI.WinForms`）
- `EventCalendarControl` にプロパティ（`[Category("Calendar")]`, `[DefaultValue]`）を追加。
- レイアウトパスの RenderItem → Paint → ヒットテストの順で反映。DIP→px は `DeviceDpi/96f`。
- Content 系は描画イベント or 文字列 Func（`docs/spec/06-winforms.md` §3）。

## 5. WPF（`src/CalendarUI.Wpf`）
- `EventCalendar` に依存関係プロパティ（`[Category(...)]`）を追加し `Engine` へ委譲。描画が変わるなら Avalonia 版と同じ箇所の
  `OnRender` を直す（構成は Avalonia 版に合わせてある、`docs/spec/10-wpf.md`）。
- `CalendarUI.Wpf.Tests` にテストを追加（`Wpf.Run`、ポインタは `PointerDown/Move/Up` を直接呼ぶ）。

## 6. 仕上げ
- 3 つのサンプルアプリに確認用の設定/画面を追加。
- `/build-test` でビルドと全テストを通す。
- 追加・変更した公開の型とメンバーすべてに `/// <summary>` を書く（`CLAUDE.md`「XML ドキュメント コメント」。漏れはビルド エラーになる）。
  オプション プロパティは `[Description]` と同じ文を 3 つの UI に書く。
- 利用者向けドキュメントを更新（`/write-docs`）: `docs/site/` の該当ページ（`options/`・`more/ui-differences.md`、
  必要なら `examples/` に例。英語と日本語の両方）、
  必要なら README。
- `docs/spec/02-api.md` §6 の「済」列にチェック、新たな決定は `docs/spec/README.md` の決定事項ログへ。
- 報告には: 参照ファイル:行、追加した API、テスト結果、各 UI で手動確認した/していない事項を明記する。

## 禁止事項
- `refs/` を編集しない。
- Avalonia 12 系や net8.0 専用 API を使わない。Core から Avalonia/WinForms/WPF/System.Drawing を参照しない。
