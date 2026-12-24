---
name: build-test
description: Build, test and run the samples of this .NET Framework 4.8 / .NET 10 calendar solution (Core, Avalonia 11.3, WinForms, WPF) and diagnose common net48 / Avalonia build errors. Use after any code change, before reporting work as done, or when asked to build, test or launch the sample apps.
---

# ビルド・テスト・サンプル起動

環境: .NET SDK 10 以上（net48 と net10.0 をビルド）、.NET Framework 4.8 Targeting Pack（インストール済み）。
UI ライブラリ・サンプル・テストは net48 と .NET 10 のマルチターゲット。`dotnet test` は両方を実行し、結果はフレームワークごとに出る（どちらも通すこと）。
シェルは PowerShell が既定。リポジトリルートで実行する。

## ビルド / テスト

```powershell
./build.ps1                      # build + 全テスト + ドキュメントのリンク検査（CI 相当）
dotnet build CalendarUI.sln -c Debug
dotnet test  CalendarUI.sln -c Debug --no-build
# 一部だけ
dotnet test tests/CalendarUI.Core.Tests --filter "FullyQualifiedName~DateMath"
dotnet test tests/CalendarUI.WinForms.Tests -f net10.0-windows   # 片方のフレームワークだけ
```

## サンプル起動

```powershell
dotnet run --project samples/CalendarUI.Samples.Avalonia -f net48            # .NET 10 は -f net10.0
dotnet run --project samples/CalendarUI.Samples.WinForms -f net48            # .NET 10 は -f net10.0-windows
dotnet run --project samples/CalendarUI.Samples.Wpf -f net48                 # .NET 10 は -f net10.0-windows
```
GUI を起動した場合は、確認後にウィンドウを閉じるようユーザーへ伝える（バックグラウンドで放置しない）。

## よくあるエラー

| 症状 | 対処 |
|---|---|
| `NU1202` Avalonia が net48 と互換性なし | Avalonia が 12.x に上がっている。`Directory.Packages.props` で 11.3.x に戻す |
| `CS8400`/`init` や `record` が使えない | PolySharp 参照漏れ。`Directory.Build.props` を確認 |
| `IsExternalInit` 重複 | PolySharp と手書き polyfill の重複。手書き側を削除 |
| Avalonia XAML が反映されない | `AvaloniaResource` / `x:CompileBindings` 設定、`Avalonia.Build.Tasks` を確認 |
| Avalonia テストが「使用できるテストはありません」/ 0 件検出 | `[AvaloniaFact]` を使っていないか確認。net48 では検出されない。`[Fact]` + `Headless.Run(...)` に書き換える |
| WPF テストが失敗する / ハングする | STA スレッドで実行しているか（`Wpf.Run`）。対話型デスクトップのないセッションでは画面外ウィンドウを出せない |
| `CalendarUI.Wpf.Design` が空 / WPF の `DesignerTests` が実行されない | Visual Studio の `Microsoft.Windows.Design.*.dll` が見つからない。`-p:WpfDesignAssembliesDir=<…\Common7\IDE\PublicAssemblies\>` で指定 |
| net10.0 だけ `WFO1000`（プロパティのシリアル化が未構成） | .NET の WinForms アナライザー。公開・内部を問わずコントロールのプロパティに `[DesignerSerializationVisibility]`（保存しないなら `Hidden`）か `[DefaultValue]` を付ける |
| WinForms の文字幅・ボタン幅が net48 と .NET 10 で違う | `TextRenderer.MeasureText` に `NoPadding` を付けていないか（.NET Framework は測定時に無視、.NET は従う）。`GdiDrawing.MeasureText` を使う |
| WinForms デザイナで例外 | `DesignMode`/`LicenseManager.UsageMode` 中のタイマー・Engine 初期化を抑止 |

## 報告
失敗したテストは名前と出力を添えて正直に報告する。スキップしたテストや未実施の手動確認も明記する。
