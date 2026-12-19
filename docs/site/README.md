# ドキュメント サイト（VitePress）

利用者向けドキュメントのソースです。英語が `docs/site/`、日本語が `docs/site/ja/` で、**同じパスに同じ内容のページ**を置きます。
公開先は GitHub Pages（`https://tomoyukinakama.github.io/calendar-ui-dotnet4/`、`.github/workflows/docs.yml` が master への push で公開）。

```powershell
cd docs/site
npm install          # 初回だけ
npm run dev          # http://localhost:5173/calendar-ui-dotnet4/ で確認（保存すると反映）
npm run build        # 公開と同じビルド（リンク切れがあると失敗する）
```

| 場所 | 内容 |
|---|---|
| `.vitepress/config.mts` | 目次（サイドバー）。ページを足す・名前を変えるときはここも直す（英語と日本語の題名を並べて書く） |
| `guide/` | はじめに（概要、インストール、UI 別のクイック スタート） |
| `tutorial/` | チュートリアル（小さな例から順に学ぶ） |
| `examples/` | 例（1 ページ 1 テーマの短いレシピ） |
| `options/` | オプションのリファレンス（グループごとに 1 ページ、オプションごとに `## 名前` の節） |
| `reference/` | メソッド、通知、オブジェクト |
| `more/` | テーマ、デザイナー、UI による違い、困ったときは、変更履歴 |
| `public/images/{en,ja}/` | スクリーンショット。手で撮らず `./tools/docs/screenshots.ps1` で作り直す。`tutorial-N.png` だけは、チュートリアルの各ステップのコードを WinForms で実行して撮ったもの（スクリプトの対象外。チュートリアルのコードを変えたら撮り直す） |

書き方の決まりは `/write-docs` スキル（`.claude/skills/write-docs/SKILL.md`）。リンクと 2 言語の対応は
`./tools/docs/check-docs.ps1`（`./build.ps1` からも実行）で検査します。
