---
name: write-docs
description: Workflow and conventions for writing the user-facing documentation of this library - the documentation site under docs/site (VitePress, English and Japanese: getting started, tutorial, examples, options reference), the README (packed into the NuGet packages) and the XML documentation comments that become IntelliSense. Use when asked to write, extend, review or fix documentation for people who install and use CalendarUI (getting started, options, events, theming, per-UI differences, troubleshooting), or when a feature change must be reflected in the docs.
---

# 利用者向けドキュメントの書き方

引数: 書く対象（例 `はじめかた WinForms`、`オプション一覧`、`EventCalendar の XML コメント`）。

読者は **このライブラリを自分の .NET Framework 4.8 か .NET 10 のアプリに入れる人**。リポジトリの内部構造も参照実装（EventCalendar）も知らない前提で書く。

## 1. どこに何を書くか

| 場所 | 読者 | 言語 | 内容 |
|---|---|---|---|
| `README.md` / `README.ja.md` | 初めて見る人 | **英語** / 日本語（同じ構成。必ず両方直す） | 何ができるか、インストール、最短の動く例、ドキュメント サイトへの入口。詳細はサイトへ移して README は短く保つ |
| `src/<パッケージ>/README.md` | nuget.org でパッケージを見る人 | **英語**（先頭に日本語の案内） | そのパッケージに関係することだけ。インストール、最短の例、主な設定。`CalendarUI.Core` は「コントロールは入っていない。UI のパッケージを入れる」という案内だけで、スクリーンショットは載せない |
| `docs/site/`（VitePress） | 導入する人 | **英語と日本語** | 手順と説明（下の構成）。英語は `docs/site/<path>.md`、日本語は `docs/site/ja/<path>.md` |
| XML ドキュメント コメント（`src/`） | コードを書いている人 | 英語 | IntelliSense に出る 1〜2 文。`.xml` は nupkg に同梱済み |
| `docs/spec/` | 開発者 | 日本語 | 内部仕様。**利用者向けの説明をここに足さない**。サイトから仕様書へ誘導しない |

サイトの構成（目次は `docs/site/.vitepress/config.mts`。ページを足す・改名するときは目次に英語と日本語の題名を足す）:

| フォルダー | 内容 | 書き方 |
|---|---|---|
| `guide/` | 概要、インストール、UI 別のクイック スタート | 空のプロジェクトからカレンダーが出るまで。省略なしの手順 |
| `tutorial/` | 小さな例から順に学ぶチュートリアル | 1 つの例を育てる。各ステップは前のステップの続きで、最後に「ここまでのコード全体」を載せる |
| `examples/` | 1 ページ 1 テーマの短い例 | 何を示すか → コード → しくみ（使ったオプションへのリンク）→ 注意 → 関連 |
| `options/` | オプションのリファレンス | グループごとに 1 ページ。オプションごとに `## OptionName`（`CalendarOptionKeys` の名前、両言語で同じ）、型・既定値・コントロールのプロパティ・対応バージョン・参照実装での名前 |
| `reference/` | メソッド、通知、オブジェクト | メンバーごとに `## 名前` |
| `more/` | テーマ、デザイナー、UI による違い、困ったときは、変更履歴 | |

**英語と日本語は必ず同じ変更で両方直す**（同じパス、同じ節、同じコード。検査で片方だけのページは検出される）。
新しい機能は、リファレンス（`options/` など）に足すだけでなく、学ぶ順に読む人のために `examples/` か `tutorial/` にも置き場所を考える。

## 2. 手順

### 2.1 事実を集める（記憶や仕様書だけで書かない）

```powershell
./build.ps1                                            # まずビルド
./tools/docs/api-surface.ps1 -Type EventCalendar*      # 公開 API の実際のシグネチャ（! は XML コメントなし）
./tools/docs/api-surface.ps1 -Project Core -Type CalendarOptions
./tools/docs/api-surface.ps1 -Summary                  # ライブラリごとの XML コメントの充足率
```

- 名前・型・既定値は **コードから** 取る。既定値は `src/CalendarUI.Core` のオプション定義、コントロールのプロパティは各 UI の
  `*.Options.cs`（`[DefaultValue]` / 依存関係プロパティの既定値）。
- 挙動は `docs/spec/` の該当章とテストで確認する。仕様と実装が食い違っていたら、文書を書く前にユーザーへ報告する。
- 実装状況は `docs/spec/02-api.md` §6。**未実装（後 / ×）のものを使えるように書かない**。
- 使い方の実例は `samples/`（3 つのサンプル アプリと `samples/Shared/DemoData.cs`）。

### 2.2 書く

- 1 ページは「何ができるか（1〜2 文）→ 最小の例 → 詳細 → 関連ページ」の順。
- 手順は番号付きで、1 手順 1 操作。メニュー名・ボタン名は画面の表記どおりに「」で書く。
- 3 つの UI で書き方が違うところは、**Avalonia → WinForms → WPF の順**のコード グループ（`::: code-group`、ラベルは `[Avalonia]` `[WinForms]` `[WPF]`、
  XAML は `[Avalonia (.axaml)]` `[WPF (.xaml)]`）にする。同じなら 1 回だけ書く。
- 名前が違う API は必ず併記する（例: `Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）、`Select` / `DatesSelected`）。
  新しく見つけた違いは `more/ui-differences.md` にも足す。
- オプションの表は「名前 | 型 | 既定値 | 説明 | 対応バージョン」。コントロールのプロパティにないものは `Engine.SetOption` で設定すると書く。
- ある版から入った機能には「v1.2 から」のように書く（現在の版は `Directory.Build.props` の `Version`）。
- 日時はすべて壁時計時刻（`DateTime`, `Kind=Unspecified`）で、タイムゾーン変換をしないことを、日時を扱うページで一度は書く。

### 2.3 コード例を確かめる

載せるコードは **コンパイルが通り、動くもの** だけにする。

- 可能なら `samples/` や `tests/` の既存コードから取る（その場合もビルドが通っていることを確認）。
- 新しく書いた例は、サンプル アプリに一時的に入れるかスクラッチの net48 プロジェクト（.NET 10 の手順なら net10.0 のプロジェクトも）でビルドして確かめ、確認用の変更は残さない。
- 確かめられなかった例は載せないか、未確認であることを報告に書く。
- 例は貼ればそのまま動く形にする。`using`、XAML の `xmlns`、`...` で省いた箇所が何かを明示する。
- パッケージのバージョンは実在するリリースの番号を書く（`gh release list` で確認）。

### 2.4 XML ドキュメント コメント

決まりは `CLAUDE.md` の「XML ドキュメント コメント」節（公開の型・メンバーは必須、英語 1〜2 文、`[Description]` と同じ文、3 つの UI で揃える）。
漏れと `cref` の誤りはビルド エラーになるので、コメントだけの変更でも `./build.ps1` を通す。

- サイトのページを書いていて説明が足りない・古いと分かったコメントは、その場で直す（サイトと IntelliSense で言っていることを揃える）。
- 同じオプションの説明は 3 つの UI の `[Description]` の文を基準にし、Core の `CalendarOptions` も原則同じ文にする
  （Core では意味が変わるもの、例えば「空文字は既定」ではなく「null は既定」は Core 側の事実に合わせる）。
- `./tools/docs/api-surface.ps1 -Type <型名>` で、サイトに載せる型のシグネチャとコメントの有無を確かめる。

### 2.5 検査と仕上げ

```powershell
./tools/docs/check-docs.ps1     # リンク切れ・見出しアンカー・README の相対リンク・2 言語の対応（build.ps1 からも実行される）
```

- サイト全体のビルド: `cd docs/site; npm run build`（リンク切れのページがあると失敗する）。
- 新しいページは `docs/site/.vitepress/config.mts` の目次に足す。README から参照するなら絶対 URL で。
- 報告には: 書いた/直したページ、確認したコード例と未確認のもの、文書を書く過程で見つけた実装・仕様の食い違いを明記する。

## 3. 書式の決まり

- **リンク**: サイトの中は同じ言語の中で `.md` 付きの相対パス（`[Events](../options/events.md)`）。節へのリンク（`#...`）は、見出しが
  オプション名・メンバー名のような識別子 1 つのときだけ（`../options/time-grid.md#slotduration`）。それ以外はページへリンクする。`src/<パッケージ>/README.md` は NuGet パッケージに同梱され nuget.org に表示されるので（`README.md` / `README.ja.md` も同じ書き方に揃える）、
  リポジトリ内へのリンクは `https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/...`、
  ドキュメントのページへのリンクは `https://tomoyukinakama.github.io/calendar-ui-dotnet4/...`（公開サイト、`.md` なし）の絶対 URL にする。
- **見出し**: ページ先頭に `#` を 1 つ、以降は `##` / `###`。見出しを変えたらアンカーへのリンクも直す（検査で検出される）。
- **コード**: 言語を付ける（`csharp` / `xml` / `powershell`）。Avalonia の XAML は `.axaml`、WPF は `.xaml` とファイル名をコメントで示す。
- **用語**: 「イベント」はカレンダーの予定（`EventInput`）。.NET のイベントは「通知」または `EventClick` のように名前で呼ぶ。
  ビュー名・オプション名はコードの表記（`timeGridWeek`、`SlotMinTime`）をそのまま `` ` `` で囲む。
- **コード例は C# 7.3 で書く**（.NET Framework の既定。同じ例が .NET 10 でもそのまま動く）。`with` 式、レコード、`init`、`string?`、`new()` の型省略、switch 式などを使わない。
- **対象のフレームワーク**: 手順が .NET Framework と .NET 10 で違うところ（プロジェクトの作り方、`TargetFramework`、デザイナー拡張）は両方を書く。
  .NET 8・9 は対象外。
- **文体**: 日本語は です・ます、英語は二人称の平易な文。短い文で、何をすればどうなるかを書く。内部の事情（参照実装のファイル名、Core のクラス構成、フェーズ番号）は書かない。
- **画像**: スクリーンショットは手で撮らず、`tools/docs/screenshots/Program.cs` に 1 枚足して `./tools/docs/screenshots.ps1` で作る
  （WinForms 版を固定の日時で描画し、`docs/site/public/images/{en,ja}/<名前>.png` に出力）。ページからは `![説明](/images/en/<名前>.png)`
  （日本語ページは `/images/ja/`）。Visual Studio の画面など自動で作れない画像は、撮る内容を挙げてユーザーに依頼する。
  README の画像は `https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/...` で参照する
  （nuget.org が表示するのはこのホストなど一部だけ）。公開済みのパッケージの README からも参照されるので、使っている画像は改名・削除しない。

## 4. してはいけないこと

- `refs/` を編集しない。参照実装のドキュメントの文章をそのまま写さない（挙動の確認に使い、文章は自分で書く）。
- 未実装の機能、存在しないパッケージ バージョン、確かめていない既定値を書かない。
- nuget.org にない版を、あるように書かない（nuget.org にあるのは 1.4.1 以降。1.4.0 以前は GitHub Releases のみ）。
- 文書のためにコードの公開 API や挙動を変えない（必要なら先にユーザーへ提案する）。
