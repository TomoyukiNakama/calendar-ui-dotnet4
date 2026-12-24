# 01. アーキテクチャ

## 1. 目的

- Web 版 EventCalendar と同等の操作感・オプション体系を持つデスクトップ用カレンダーコンポーネントを提供する。
- 同じ業務ロジック（イベント配置・ドラッグ判定など）を Avalonia 版・WinForms 版・WPF 版で**共有**し、見た目と挙動を揃える。
- 利用者は参照元ドキュメントのオプション名からほぼ機械的に C# の API を推測できること（命名は PascalCase 化）。

## 2. ソリューション構成

```
CalendarUI.sln
├─ src/
│  ├─ CalendarUI.Core/            netstandard2.0  UI 非依存のモデル・計算・状態機械
│  ├─ CalendarUI.Avalonia/        net48;net10.0          Avalonia 11.3 コントロール (EventCalendar)
│  ├─ CalendarUI.WinForms/        net48;net10.0-windows  WinForms コントロール (EventCalendarControl)
│  ├─ CalendarUI.Wpf/             net48;net10.0-windows  WPF コントロール (EventCalendar、10 章)
│  └─ CalendarUI.Wpf.Design/      net48                  WPF デザイナー拡張（右クリック メニュー等。Visual Studio があるときだけ中身を作る）
├─ samples/
│  ├─ CalendarUI.Samples.Avalonia/  net48;net10.0 WinExe
│  ├─ CalendarUI.Samples.WinForms/  net48;net10.0-windows WinExe
│  └─ CalendarUI.Samples.Wpf/       net48;net10.0-windows WinExe
├─ tests/
│  ├─ CalendarUI.Core.Tests/        net48;net10.0  xUnit 2.x
│  ├─ CalendarUI.Avalonia.Tests/    net48;net10.0  xUnit 2.x + Avalonia.Headless 11.3（HeadlessUnitTestSession）
│  ├─ CalendarUI.WinForms.Tests/    net48;net10.0-windows  xUnit 2.x（Bitmap への描画・ヒットテスト検証）
│  └─ CalendarUI.Wpf.Tests/         net48;net10.0-windows  xUnit 2.x（STA スレッド、画面外ウィンドウ）
├─ Directory.Build.props          共通設定（LangVersion, Nullable, PolySharp, 警告=エラー）
├─ Directory.Packages.props       中央パッケージ管理（Avalonia 11.3.x を固定）
└─ docs/spec/                     本仕様書
```

UI ライブラリは v1.5 から .NET Framework 4.8 と .NET 10 の両方を出力する（マルチターゲット）。公開 API と描画は同じにし、
`#if` は使わない。違いはプロジェクト ファイルだけに置く（WinForms は net48 で `System.Windows.Forms` 等を参照し、.NET 10 では
`UseWindowsForms`）。テストは両方で実行する。.NET 10 専用の型（`DateOnly` 等）は公開 API に使わない。

名前空間: `CalendarUI`（Core）, `CalendarUI.Avalonia`, `CalendarUI.WinForms`, `CalendarUI.Wpf`。

## 3. レイヤ責務

```
          ┌──────────── 利用者アプリ ────────────┐
          │                                      │
 ┌────────▼─────────┐                ┌───────────▼──────────┐
 │ CalendarUI.Avalonia│              │ CalendarUI.WinForms   │
 │ ・XAML/ControlTheme│              │ ・オーナードロー(GDI+) │
 │ ・DataTemplate    │                │ ・DPI スケーリング      │
 │ ・入力→Core       │                │ ・入力→Core           │
 └────────┬─────────┘                └───────────┬──────────┘
          │      IHitTester / IMeasure (UI 実装)  │
          └───────────────┬──────────────────────┘
                 ┌────────▼─────────┐
                 │ CalendarUI.Core  │
                 │ ・CalendarEngine (状態・メソッド・通知)
                 │ ・Options 解決 (既定<ビュー既定<利用者<利用者ビュー)
                 │ ・DateMath / Duration / Range
                 │ ・Layout: DayGrid / TimeGrid / List
                 │ ・Interaction 状態機械 (drag/resize/select)
                 │ ・Formatting (CultureInfo ベース)
                 └──────────────────┘
```

### 3.1 Core

- `CalendarEngine`: 参照実装の `mainState` + `Calendar` メソッドに相当。オプション、イベント集合、現在日付、ビューを保持し、
  変更時に `Invalidated`（再レイアウト要求）と各種通知イベントを発行する。スレッドは UI スレッド前提（非スレッドセーフ）。
- レイアウトは**ピクセルではなく論理単位**（列番号・行番号・秒・段番号）で出力し、UI 層が px に変換する。
  dayGrid の段積みのように実寸が必要な処理は、UI 層から高さ提供関数（`Func<EventChunk,double>`）を受け取る。
- 参照実装の Svelte リアクティブ（`$derived`）は、C# では「オプション/イベント変更 → `Recompute()` で派生状態を一括再計算」
  とする。差分最適化は計測で必要になってから行う。

### 3.2 UI 層（共通の約束）

- `EventCalendar`（Avalonia・WPF）/ `EventCalendarControl`（WinForms）は内部に `CalendarEngine` を 1 つ持ち、
  `Engine` プロパティで公開する。よく使うオプション・メソッド・イベントはコントロールに直接委譲プロパティを持つ。
- UI 層は `IHitTester`（座標 → 日付/終日フラグ/セル）を実装し、Core の操作状態機械に渡す。
- 描画結果は全 UI で一致させる（色・寸法は `07-theme-format-locale.md` のテーマトークンを共有）。

## 4. 技術選定

| 項目 | 採用 | 理由 |
|---|---|---|
| Avalonia | 11.3.x（固定） | netstandard2.0 を含む最後の系列。12.x は net8.0/net10.0 のみ |
| Avalonia テーマ | Avalonia.Themes.Fluent | 標準。カレンダー自体のスタイルは独自 ControlTheme |
| WinForms 描画 | GDI+（System.Drawing）＋ ダブルバッファ | 追加依存なし。文字描画は `TextRenderer` を基本とする。幅の測定は `NoPadding` を付けない（.NET Framework は測定時に `NoPadding` を無視し、.NET は従うため。余白込みの幅で両方そろう） |
| WPF 描画 | `OnRender`（DrawingContext）、既定スタイルは Themes/Generic.xaml | 追加依存なし。構成は Avalonia 版に合わせる（10 章） |
| テスト | xUnit 2.x, Avalonia.Headless 11.3（`HeadlessUnitTestSession` を直接使用） | Avalonia.Headless.XUnit は net48 で `[AvaloniaFact]` が検出されないため不採用（08 章） |
| 言語機能補完 | PolySharp | `init`/`record`/nullable 属性などを netstandard2.0/net48 で使うため |
| タイムゾーン（後続） | TimeZoneConverter | net48 の `TimeZoneInfo` は Windows ID のみのため IANA 変換に必要 |

## 5. 非機能要件

- 対応 OS: Windows 10/11（.NET Framework 4.8 / .NET 10。.NET 8・9 は対象外）。
- 性能目標: 1 か月 2,000 イベントで月ビュー再描画 < 100ms、ドラッグ中 60fps 相当（Core の再計算は対象範囲のみ）。
- 高 DPI: Avalonia・WPF は標準対応。WinForms は PerMonitorV2（`app.config` + `DeviceDpi` によるスケール）。
- アクセシビリティ: 後続（v1.0 ではビュー内の日セル・イベントを UI オートメーションに公開しない。キーボードは Esc のみ）。
- パッケージ: `CalendarUI.Core` / `CalendarUI.Avalonia` / `CalendarUI.WinForms` / `CalendarUI.Wpf` の 4 つ（`./build.ps1 -Configuration Release -Pack`
  で `artifacts/` に作成）。UI パッケージは `lib/net48` と `lib/net10.0`（WinForms・WPF は `lib/net10.0-windows7.0`）を持つ。パッケージごとの README（`src/<パッケージ>/README.md`）と THIRD-PARTY-NOTICES を同梱し、Avalonia 依存は `[11.3.23, 12.0)`。
- RTL: v1.0 は非対応（LTR のみ）。
