# カレンダー UI コンポーネント仕様書（.NET Framework 4.8・.NET 10 / Avalonia + WinForms + WPF）

| 章 | 内容 |
|---|---|
| [01-architecture.md](01-architecture.md) | 目的・スコープ・ソリューション構成・レイヤ責務・技術選定 |
| [02-api.md](02-api.md) | 公開 API（オプション・メソッド・イベント・データモデル）と参照実装との対応表 |
| [03-views-layout.md](03-views-layout.md) | 基本 4 ビューの範囲計算・グリッド構成・イベント配置アルゴリズム |
| [04-interaction.md](04-interaction.md) | クリック・ホバー・ドラッグ&ドロップ・リサイズ・範囲選択 |
| [05-avalonia.md](05-avalonia.md) | Avalonia UI 実装仕様（コントロール構成・テンプレート・スタイル） |
| [06-winforms.md](06-winforms.md) | WinForms 実装仕様（オーナードロー・DPI・カスタム描画） |
| [07-theme-format-locale.md](07-theme-format-locale.md) | テーマ（色・寸法）、日付書式、ロケール |
| [08-testing.md](08-testing.md) | テスト方針・参照テストの移植・受け入れ基準 |
| [09-designer.md](09-designer.md) | UI デザイナー対応（WinForms デザイナー、Avalonia XAML / プレビューア） |
| [10-wpf.md](10-wpf.md) | WPF 実装仕様（コントロール構成・描画・入力・テスト） |
| [11-resources.md](11-resources.md) | リソースとリソース系ビュー（resourceTimeGrid / timeline / resourceTimeline） |

## 参照元

- EventCalendar v5.23.0（`refs/calendar`, MIT License, © 2021 vkurko）。FullCalendar 互換に近いオプション体系を持つ。
- 本プロジェクトはそのロジックを C# に移植するため、成果物に MIT のライセンス表記を `THIRD-PARTY-NOTICES.md` として同梱する。
- 本プロジェクト自体も MIT License（ルートの `LICENSE`、パッケージには `PackageLicenseExpression=MIT`）。

## スコープ（初期リリース v1.0）

対象ビュー: **dayGridMonth / timeGridWeek / timeGridDay / list（listDay/listWeek/listMonth/listYear）**
（dayGridWeek / dayGridDay は dayGrid の duration 違いで追加コストがほぼ無いため同梱する）

resourceTimeGrid / timeline / resourceTimeline とリソース関連オプションは当初の対象外だったが、P10〜P12 で追加する（11 章）。
対象外（後続フェーズ）: IANA タイムゾーン、URL ベースのイベントソース。

## ロードマップ

| フェーズ | 内容 | 完了条件 |
|---|---|---|
| P0 ✅ | ソリューション雛形、CI 相当のビルド/テストスクリプト、サンプルアプリ 2 種の空ウィンドウ | `dotnet build`/`dotnet test` が通る |
| P1 ✅ | Core: 日付・Duration・イベントモデル・オプション解決・ビュー範囲・ナビゲーション | `date.test.js`/`events.test.js` 相当が緑 |
| P2 ✅ | dayGridMonth（Core 配置 + Avalonia + WinForms 描画、ツールバー、dayMaxEvents/+more ポップアップ） | サンプルで月表示・前後移動・今日 |
| P3 ✅ | timeGridWeek/Day（終日スロット、時間軸、重なり列配置、nowIndicator、scrollTime） | サンプルで週/日表示 |
| P4 ✅ | list ビュー | サンプルでリスト表示 |
| P5 ✅ | インタラクション（dateClick/eventClick/hover、ドラッグ移動、リサイズ、範囲選択、制約） | `interaction.test.js` 相当が緑、手動受け入れ |
| P6 ✅ | テーマ（ライト/ダーク）、書式・ロケール（ja-JP/en-US）、カスタム描画、ドキュメント整備、NuGet パッケージ化 | v1.0 |
| P7 ✅ | UI デザイナー対応（WinForms のプロパティ グリッド・スマートタグ・デザイン時のツールバー操作、Avalonia の XAML 属性） | v1.1 |
| P8 ✅ | WPF 版（`CalendarUI.Wpf`: 4 ビュー・操作・テーマ・カスタム描画・XAML 属性、サンプル、テスト） | v1.2 |
| P9 ✅ | WPF のデザイナー対応（デザイン時アセンブリ: 右クリック メニュー、ツールボックス、プロパティの説明） | v1.3 |
| P10 ✅ | リソース（データ・オプション・フィルター・リソースをまたぐドラッグ）と resourceTimeGridDay / Week | v1.4 |
| P11 ✅ | timelineDay / Week / Month / Year | v1.4 |
| P12 ✅ | resourceTimelineDay / Week / Month / Year（リソースの入れ子と開閉） | v1.4 |
| 後続 | タイムゾーン、非同期イベントソース拡張、リソースの非同期ソース | — |

## 決定事項ログ

| 日付 | 決定 |
|---|---|
| 2026-12-10 | UI は Avalonia UI と WinForms の 2 系統。初期リリースは基本 4 ビュー。 |
| 2026-12-10 | Avalonia は 11.3.x 固定（12.x は .NET Framework 非対応）。 |
| 2026-12-10 | Avalonia の UI テストは Avalonia.Headless.XUnit ではなく `HeadlessUnitTestSession` を直接使う（net48 で検出されないため）。 |
| 2026-12-10 | P0 完了: ソリューション雛形、`build.ps1`、サンプル 2 種、各テストプロジェクトのスモークテスト。 |
| 2026-12-10 | `EventInput.AllDay` 省略時は false（JS `Date` 入力と同じ）。日付のみ文字列からの推定は `EventInput.FromIso`。 |
| 2026-12-10 | オフセット付き ISO 文字列はローカル壁時計に変換（参照の既定 timeZone 'local' と同じ）。タイムゾーン指定は後続。 |
| 2026-12-10 | P1 完了: 日付計算・Duration・イベント正規化・4 層オプション解決・範囲/ナビゲーション・イベントソース（Core テスト 73 件）。 |
| 2026-12-10 | P2 完了: 書式（en/ja の Intl 既定再現）、ツールバーモデル、dayGrid 配置（段積み・dayMaxEvents・ポップアップ）、Avalonia/WinForms 描画、サンプル 2 種。 |
| 2026-12-10 | UI のビューは子コントロールを持たない自前描画。配置（DIP 矩形）はすべて Core の `DayGridLayout` が計算する。 |
| 2026-12-10 | WinForms の events オプションは `CalendarEvents`（`Component.Events` と衝突するため）。 |
| 2026-12-10 | 「+N more」ポップアップは両 UI ともビュー内オーバーレイ（ウィンドウ外にはみ出さない参照と同じ挙動）。 |
| 2026-12-10 | P3 完了: スロット系オプション、`TimeGridLayout`（重なりグループ・終日行・nowIndicator・scrollTime・flexibleSlotTimeLimits）、両 UI の時間グリッド描画。 |
| 2026-12-10 | P4 完了: list 系オプション、`ListLayout`（日見出し・行・no events・sticky 見出し）、両 UI のリスト描画。 |
| 2026-12-10 | P5 完了: `InteractionController`（Action.svelte の状態機械）、ドラッグ・リサイズ・選択・クリック・ホバー・自動スクロール、両 UI の入力橋渡し。WinForms の選択通知名は `DatesSelected`。 |
| 2026-12-11 | P6 完了（v1.0）: ダークテーマの全面適用、customButtons / icons / eventContent、両 UI の `CustomDrawEvent`、利用者向け README、NuGet パッケージ 3 種。dayCellContent・アクセシビリティ・テンプレートは後続。 |
| 2026-12-11 | 本プロジェクトのライセンスは MIT。GitHub（public）で公開。 |
| 2026-12-11 | P7 完了（v1.1）: 主要オプションをデザイナー/XAML で設定可能に。`HeaderToolbar` の文字列形式は `"start \| center \| end"`、テーマは Light / Dark の名前で指定。WinForms デザイナーではツールバーの view ボタンで `View` を変更・保存できる。 |
| 2026-12-19 | P8 完了（v1.2）: WPF 版を追加。構成は Avalonia 版に合わせ、自前描画・Core のレイアウトと操作状態機械を共有。スクロールバーが幅を取るため、縦スクロール時は幅を詰めて配置する。 |
| 2026-12-19 | P9 完了（v1.3）: WPF のデザイン時アセンブリ `CalendarUI.Wpf.Design`（Microsoft.Windows.Design 4.3、Visual Studio から参照）を `lib/net48/Design` に同梱。右クリック メニューで View / Theme を XAML に書き、Previous / Next / Today はプレビューのみ。 |
| 2026-12-19 | P10 完了: リソース（11 章）と resourceTimeGridDay / Week。コントロールのプロパティ名は `CalendarResources`（Avalonia / WPF の `Resources` と衝突するため、3 UI でそろえた）。リソース系ビューに `ResourceIds` のないイベントは出さない（参照と同じ）。P10〜P12 をまとめて v1.4 とする。 |
| 2026-12-19 | P11 完了: timelineDay / Week / Month / Year（`TimelineLayout`、`SlotWidth` / `MonthHeaderFormat`）。タイムラインは縦横にスクロールし、ヘッダーとサイドバーが追従する。日数だけの `SlotDuration` を受け付ける（時間グリッドでは 30 分扱い）。 |
| 2026-12-19 | P12 完了（v1.4）: resourceTimelineDay / Week / Month / Year、リソースの入れ子の字下げと開閉ボタン、`ResourceExpandChanged` を各コントロールにも追加。 |
| 2026-12-19 | 公開の型とメンバーには XML ドキュメント コメントを必須とする（`CLAUDE.md`）。`CS1591` の抑止を外し、漏れはビルド エラー。コントロールのオプション プロパティは `[Description]` と `<summary>` を同じ文にし、3 UI で揃える。 |
| 2026-12-19 | 利用者向けドキュメントは `docs/guide/`（日本語）に置き、仕様書（`docs/spec/`）と分ける。README は入口と要約で、パッケージに同梱するためリンクは絶対 URL。リンクは `tools/docs/check-docs.ps1`（`build.ps1` から実行）で検査する。 |
| 2026-12-19 | `lazyFetching` が false のとき、イベントソースの再取得は表示範囲かソースの一覧が変わったときだけ（参照の effect の依存と同じ。以前はオプション変更のたびに取得していた）。 |
| 2026-12-19 | `slotDuration` は負の値も既定（30 分）に戻す。Avalonia の `CalendarTheme` は WPF と同じく null を Light として扱う。WinForms の `Dispose` はリソースのコレクションの購読も解除する。 |
| 2026-12-19 | `filterResourcesWithEvents` は参照と同じく、閉じたリソースの子も予定があれば表示する（閉じた親に予定がないと子を開く手段がなくなるため、変えない）。 |
| 2026-12-19 | `CalendarTheme` にプロパティごとの `WithXxx` メソッドを足す。プロパティは init 専用のままにする（`Light` / `Dark` は共有の静的インスタンスなので書き換え可能にしない）。.NET Framework の既定の C# 7.3 では init 専用プロパティを設定できず、色を変える手段がなかった。 |
| 2026-12-19 | 利用者向けドキュメントを `docs/site/`（VitePress、英語と日本語、GitHub Pages）へ移す。構成は参照実装のサイトにならい「はじめに / チュートリアル / 例 / オプション / メソッドと通知 / オブジェクト」。`docs/guide/` は v1.4.0 のリリース ノートからのリンク先（README と install）だけ案内として残す。スクリーンショットは `tools/docs/screenshots.ps1` で生成する。 |
| 2026-12-19 | パッケージを v1.4.1 から nuget.org で公開する。GitHub Actions（`.github/workflows/publish.yml`、手動実行のみ）から Trusted Publishing で push し、API キーは保存しない。 |
| 2026-12-19 | `README.md` は英語にし、日本語版を `README.ja.md` に分ける（v1.4.2 から）。nuget.org は言語別の README を持てず、パッケージに入れた 1 つを全員に表示するため。 |
| 2026-12-19 | パッケージに入れる README をパッケージごとに分ける（`src/<パッケージ>/README.md`、v1.4.4 から）。同じ README では `CalendarUI.Core` だけでカレンダーが動くと誤解されるため。 |
| 2026-12-24 | .NET 10 に対応する（v1.5 から）。別プロジェクトにせず、UI ライブラリ・サンプル・テストを `net48` と `net10.0`（WinForms・WPF は `net10.0-windows`）のマルチターゲットにする。Core は netstandard2.0 のまま。Avalonia は .NET 10 でも 11.3.x（12 への対応は必要になったら別パッケージで考える）。デザイナー拡張（WPF の `CalendarUI.Wpf.Design`）は .NET Framework 用だけ。.NET 8・9 はサポート終了済みのため対象外。 |
