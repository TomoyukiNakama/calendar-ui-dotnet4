# calendar-ui-dotnet4

`refs/calendar`（Svelte 製 EventCalendar v5.23, MIT, vkurko/calendar）の API と UI を参考に、
**.NET Framework 4.8 で動作するカレンダー UI コンポーネント**を **Avalonia UI**・**WinForms**・**WPF** の 3 系統で提供するプロジェクト。

- 仕様書: `docs/spec/README.md` から辿る。実装前に該当章を読み、仕様と実装がずれたら仕様を先に直す。
- 参照実装: `refs/calendar/`（読み取り専用。編集しない）。
  - API 型定義: `refs/calendar/packages/core/types/index.d.ts`
  - オプション/メソッドの説明: `refs/calendar/docs/src/content/docs/{options,methods}/*.mdx`
  - ロジック: `refs/calendar/packages/core/src/{lib,storage,plugins}/`
  - 単体テスト: `refs/calendar/tests/unit/*.test.js`（Core テスト移植の元）

## 技術的制約（厳守）

- 実行環境は **.NET Framework 4.8**。Core は `netstandard2.0`、UI ライブラリ・サンプル・テストは `net48`。
- **Avalonia は 11.3.x に固定**。Avalonia 12 以降は net8.0+ 専用で .NET Framework 非対応（NuGet で確認済み 2026-12）。
- C# は SDK スタイル csproj + `LangVersion` latest + PolySharp。ランタイム機能が必要な構文
  （default interface members、`Span` 前提 API、`System.Text.Json` 前提コード等）は使わない。
- Core は UI 非依存（Avalonia / WinForms / WPF / System.Drawing を参照しない）。日付計算・オプション解決・イベント配置・
  操作（ドラッグ等）の状態機械はすべて Core に置き、UI 層は「描画」と「入力→Core への橋渡し」だけを持つ。
- 日時は **壁時計時刻（`DateTime`, `Kind=Unspecified`）** で扱う（参照実装が UTC フィールドを壁時計として使うのと同じ考え方）。

## ビルド / テスト

```
./build.ps1        # = dotnet build + dotnet test（CalendarUI.sln）
```
Avalonia の UI テストは `[AvaloniaFact]` ではなく `[Fact]` + `Headless.Run(...)` で書く（net48 制約、`docs/spec/08-testing.md` §1.1）。
詳細は `/build-test` スキル。

## 作業の進め方

- 機能移植は `/port-feature` スキルの手順に従う（参照確認 → Core + テスト → Avalonia → WinForms → WPF → 仕様の対応表更新）。
- 参照実装のどこを読めばよいか分からないときは `/ref-lookup` スキル。
- 進捗は `docs/spec/02-api.md` の「オプション対応表」と `docs/spec/README.md` のロードマップで管理する。
