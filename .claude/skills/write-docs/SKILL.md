---
name: write-docs
description: Workflow and conventions for writing the user-facing documentation of this library - the guide under docs/guide, the README (packed into the NuGet packages) and the XML documentation comments that become IntelliSense. Use when asked to write, extend, review or fix documentation for people who install and use CalendarUI (getting started, options, events, theming, per-UI differences, troubleshooting), or when a feature change must be reflected in the docs.
---

# 利用者向けドキュメントの書き方

引数: 書く対象（例 `はじめかた WinForms`、`オプション一覧`、`EventCalendar の XML コメント`）。

読者は **このライブラリを自分の .NET Framework 4.8 アプリに入れる人**。リポジトリの内部構造も参照実装（EventCalendar）も知らない前提で書く。

## 1. どこに何を書くか

| 場所 | 読者 | 言語 | 内容 |
|---|---|---|---|
| `README.md` | 初めて見る人 | 日本語 | 何ができるか、インストール、最短の動く例、ガイドへの入口。詳細はガイドへ移して README は短く保つ |
| `docs/guide/` | 導入する人 | 日本語 | 手順と説明（下の構成）。1 ページ 1 テーマ |
| XML ドキュメント コメント（`src/`） | コードを書いている人 | 英語（既存に合わせる） | IntelliSense に出る 1〜2 文。`.xml` は nupkg に同梱済み |
| `docs/spec/` | 開発者 | 日本語 | 内部仕様。**利用者向けの説明をここに足さない**。ガイドから仕様書へ誘導しない（対応表 `02-api.md` §6 だけは可） |

`docs/guide/` の構成（未作成のページは必要になった時点で作る。追加・改名したら `docs/guide/README.md` の目次を直す）:

| ファイル | 内容 |
|---|---|
| `README.md` | 目次と「どのページを読めばよいか」 |
| `install.md` | 入手（GitHub Releases）、パッケージ ソースの登録、packages.config / PackageReference、バージョンの上げ方 |
| `getting-started-avalonia.md` / `-winforms.md` / `-wpf.md` | 空のプロジェクトからカレンダーが出てイベントをクリックできるまで。省略なしの手順 |
| `events.md` | `EventInput`、追加・更新・削除、`ObservableCollection`、イベントソース、壁時計時刻 |
| `options.md` | オプションの設定方法（プロパティ / `Engine.SetOption` / ビュー別）と一覧（名前・型・既定値・説明） |
| `views.md` | 各ビューとそのオプション、ナビゲーション、ツールバー |
| `resources.md` | リソース（`ResourceInput`）、リソース ビュー、入れ子と開閉、リソース間のドラッグ（v1.4 から） |
| `interaction.md` | クリック、ドラッグ、リサイズ、選択、制約、`Revert()` |
| `appearance.md` | テーマ、色、書式、ロケール、文言、カスタム描画 |
| `designer.md` | WinForms デザイナー、WPF デザイナー、Avalonia プレビューア |
| `ui-differences.md` | 3 つの UI で名前や挙動が違う点の一覧 |
| `troubleshooting.md` | よくあるつまずき（症状 → 原因 → 対処） |
| `migration.md` | バージョン間の変更点（破壊的変更があったとき） |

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
- 3 つの UI で書き方が違うところは、**Avalonia → WinForms → WPF の順**で同じ見出し・同じ例を並べる。同じなら 1 回だけ書く。
- 名前が違う API は必ず併記する（例: `Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）、`Select` / `DatesSelected`）。
  新しく見つけた違いは `ui-differences.md` にも足す。
- オプションの表は「名前 | 型 | 既定値 | 説明 | 対応バージョン」。コントロールのプロパティにないものは `Engine.SetOption` で設定すると書く。
- ある版から入った機能には「v1.2 から」のように書く（現在の版は `Directory.Build.props` の `Version`）。
- 日時はすべて壁時計時刻（`DateTime`, `Kind=Unspecified`）で、タイムゾーン変換をしないことを、日時を扱うページで一度は書く。

### 2.3 コード例を確かめる

載せるコードは **コンパイルが通り、動くもの** だけにする。

- 可能なら `samples/` や `tests/` の既存コードから取る（その場合もビルドが通っていることを確認）。
- 新しく書いた例は、サンプル アプリに一時的に入れるかスクラッチの net48 プロジェクトでビルドして確かめ、確認用の変更は残さない。
- 確かめられなかった例は載せないか、未確認であることを報告に書く。
- 例は貼ればそのまま動く形にする。`using`、XAML の `xmlns`、`...` で省いた箇所が何かを明示する。
- パッケージのバージョンは実在するリリースの番号を書く（`gh release list` で確認）。

### 2.4 XML ドキュメント コメント

決まりは `CLAUDE.md` の「XML ドキュメント コメント」節（公開の型・メンバーは必須、英語 1〜2 文、`[Description]` と同じ文、3 つの UI で揃える）。
漏れと `cref` の誤りはビルド エラーになるので、コメントだけの変更でも `./build.ps1` を通す。

- ガイドを書いていて説明が足りない・古いと分かったコメントは、その場で直す（ガイドと IntelliSense で言っていることを揃える）。
- 同じオプションの説明は 3 つの UI の `[Description]` の文を基準にし、Core の `CalendarOptions` も原則同じ文にする
  （Core では意味が変わるもの、例えば「空文字は既定」ではなく「null は既定」は Core 側の事実に合わせる）。
- `./tools/docs/api-surface.ps1 -Type <型名>` で、ガイドに載せる型のシグネチャとコメントの有無を確かめる。

### 2.5 検査と仕上げ

```powershell
./tools/docs/check-docs.ps1     # リンク切れ・見出しアンカー・README の相対リンク（build.ps1 からも実行される）
```

- 新しいページは `docs/guide/README.md` の目次に足す。README から参照するなら絶対 URL で。
- 報告には: 書いた/直したページ、確認したコード例と未確認のもの、文書を書く過程で見つけた実装・仕様の食い違いを明記する。

## 3. 書式の決まり

- **リンク**: `docs/` の中は相対パス（`[イベント](events.md#追加)`）。`README.md` は NuGet パッケージに同梱されるので、
  リポジトリ内へのリンクは `https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/...` の絶対 URL にする。
- **見出し**: ページ先頭に `#` を 1 つ、以降は `##` / `###`。見出しを変えたらアンカーへのリンクも直す（検査で検出される）。
- **コード**: 言語を付ける（`csharp` / `xml` / `powershell`）。Avalonia の XAML は `.axaml`、WPF は `.xaml` とファイル名をコメントで示す。
- **用語**: 「イベント」はカレンダーの予定（`EventInput`）。.NET のイベントは「通知」または `EventClick` のように名前で呼ぶ。
  ビュー名・オプション名はコードの表記（`timeGridWeek`、`SlotMinTime`）をそのまま `` ` `` で囲む。
- **文体**: です・ます。短い文で、何をすればどうなるかを書く。内部の事情（参照実装のファイル名、Core のクラス構成、フェーズ番号）は書かない。
- **画像**: `docs/guide/images/` に PNG。サンプル アプリをライト テーマ・100% 表示で撮る。自動では撮れないので、必要な画像は
  ファイル名と撮る内容を挙げてユーザーに依頼する。画像がなくても読めるように書く。

## 4. してはいけないこと

- `refs/` を編集しない。参照実装のドキュメントの文章をそのまま写さない（挙動の確認に使い、文章は自分で書く）。
- 未実装の機能、存在しないパッケージ バージョン、確かめていない既定値を書かない。
- nuget.org から入手できると書かない（配布は GitHub Releases のみ）。
- 文書のためにコードの公開 API や挙動を変えない（必要なら先にユーザーへ提案する）。
