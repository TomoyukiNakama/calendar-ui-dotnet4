# calendar-ui-dotnet4

`refs/calendar`（Svelte 製 EventCalendar v5.23, MIT, vkurko/calendar）の API と UI を参考に、
**.NET Framework 4.8 と .NET 10 で動作するカレンダー UI コンポーネント**を **Avalonia UI**・**WinForms**・**WPF** の 3 系統で提供するプロジェクト。

- 利用者向けドキュメント: `README.md`（GitHub の入口。英語）とその日本語版 `README.ja.md`、`src/<パッケージ>/README.md`（英語。各 NuGet パッケージに同梱）、 `docs/site/`（ドキュメント サイト。VitePress、**英語と日本語**、
  GitHub Pages で公開）。書くときは `/write-docs` スキル。
- 仕様書（開発者向け）: `docs/spec/README.md` から辿る。実装前に該当章を読み、仕様と実装がずれたら仕様を先に直す。
- 参照実装: `refs/calendar/`（読み取り専用。編集しない）。
  - API 型定義: `refs/calendar/packages/core/types/index.d.ts`
  - オプション/メソッドの説明: `refs/calendar/docs/src/content/docs/{options,methods}/*.mdx`
  - ロジック: `refs/calendar/packages/core/src/{lib,storage,plugins}/`
  - 単体テスト: `refs/calendar/tests/unit/*.test.js`（Core テスト移植の元）

## 技術的制約（厳守）

- 実行環境は **.NET Framework 4.8** と **.NET 10**（v1.5 から）。Core は `netstandard2.0`、UI ライブラリ・サンプル・テストは
  `net48` と `net10.0`（WinForms・WPF は `net10.0-windows`）のマルチターゲット。**両方でビルドとテストを通す。**
  公開 API と描画は両方で同じにし、.NET 10 専用の型（`DateOnly` 等）を公開 API に使わない。`#if` は避け、違いはプロジェクト ファイルに置く。
  `CalendarUI.Wpf.Design` は net48 だけ。
- **Avalonia は 11.3.x に固定**（.NET 10 でも）。Avalonia 12 以降は net8.0+ 専用で .NET Framework 非対応（NuGet で確認済み 2026-12）。
- C# は SDK スタイル csproj + `LangVersion` latest + PolySharp。ランタイム機能が必要な構文
  （default interface members、`Span` 前提 API、`System.Text.Json` 前提コード等）は使わない。
- Core は UI 非依存（Avalonia / WinForms / WPF / System.Drawing を参照しない）。日付計算・オプション解決・イベント配置・
  操作（ドラッグ等）の状態機械はすべて Core に置き、UI 層は「描画」と「入力→Core への橋渡し」だけを持つ。
- 日時は **壁時計時刻（`DateTime`, `Kind=Unspecified`）** で扱う（参照実装が UTC フィールドを壁時計として使うのと同じ考え方）。

## XML ドキュメント コメント（厳守）

利用者が IntelliSense で読む説明なので、公開 API の一部として扱う。**漏れ（`CS1591`）と `cref` の誤りはビルド エラーになる。**
`NoWarn` や `#pragma warning disable` で抑止しない。

- `src/` の **公開（`public` / `protected`）の型とメンバーには必ず `/// <summary>` を書く**。新しく足すもの・シグネチャを変えるものは
  同じ変更の中で書く。`internal` / `private` は任意。
- 英語で 1〜2 文。何をするか、単位、既定値、対応するオプション名（例 `(option slotMinTime)`）を書く。名前の言い換えだけにしない。
  挙動を変えたらコメントも同じ変更で直す。
- コントロールのオプション プロパティは、`[Description("...")]`（プロパティ グリッド）と `<summary>`（IntelliSense）に **同じ文** を書き、
  Avalonia・WinForms・WPF の 3 つで揃える（Avalonia は `[Description]` がないので WPF の文を使う）。型が違うために説明が変わるもの
  （色: WinForms は `Color`、他は CSS 文字列）だけは別の文でよい。
- コントロールの通知（.NET のイベント）は 3 つの UI で同じ文にし、`Raised when ... (callback eventClick).` の形で書く。
- プロパティ識別子は `Identifies the <see cref="Xxx"/> styled property.`（Avalonia）/ `... dependency property.`（WPF）。
- 位置指定レコードは型の宣言に `<param name="...">` を書く。`override` で基底の説明がそのまま当てはまるものは `/// <inheritdoc/>`。
- 引数に意味の説明が要るメソッドは `<param>`、`null` や例外があり得るなら `<returns>` / `<exception>` も書く。
- `CalendarUI.Wpf.Design` は XML を出力しないのでビルドでは検出されない。同じ決まりで書く。
- 一覧の確認: `./tools/docs/api-surface.ps1 -Type <型名>`（公開 API とコメントの有無）、`-Summary`（充足率。100% を保つ）。

## ビルド / テスト

```
./build.ps1        # = dotnet build + dotnet test（CalendarUI.sln）+ ドキュメントのリンク検査
```
Avalonia の UI テストは `[AvaloniaFact]` ではなく `[Fact]` + `Headless.Run(...)` で書く（net48 制約、`docs/spec/08-testing.md` §1.1）。
詳細は `/build-test` スキル。

## 作業の進め方

- 機能移植は `/port-feature` スキルの手順に従う（参照確認 → Core + テスト → Avalonia → WinForms → WPF → 仕様の対応表更新）。
- 参照実装のどこを読めばよいか分からないときは `/ref-lookup` スキル。
- ドキュメントは `/write-docs` スキルの手順と決まりに従う。公開 API の事実は `./tools/docs/api-surface.ps1`、
  リンクは `./tools/docs/check-docs.ps1` で確かめる。公開 API・既定値・挙動を変えたら、同じ変更で README（`README.md`・`README.ja.md`・`src/*/README.md`）/ `docs/site/`（英語と日本語の両方）/ XML コメントも直す。
  サイトの確認は `cd docs/site; npm run build`、スクリーンショットは `./tools/docs/screenshots.ps1`。
- 進捗は `docs/spec/02-api.md` の「オプション対応表」と `docs/spec/README.md` のロードマップで管理する。
