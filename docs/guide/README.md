# CalendarUI ガイド

CalendarUI は、.NET Framework 4.8 のアプリに予定表（イベント カレンダー）を表示するコントロールです。
Avalonia UI 版、WinForms 版、WPF 版があり、使い方はほぼ共通です。このガイドでは、パッケージの入手から、予定の表示、
操作、見た目の調整までを説明します。

## 最初に読むページ

1. [インストール](install.md): パッケージの入手と、プロジェクトへの追加
2. 使う UI の「はじめかた」: 空のプロジェクトにカレンダーを表示し、予定のクリックを受け取るまで
   - [Avalonia](getting-started-avalonia.md)
   - [WinForms](getting-started-winforms.md)
   - [WPF](getting-started-wpf.md)

## やりたいことから探す

| やりたいこと | ページ |
|---|---|
| 予定を追加・更新・削除する、自分のデータから予定を読み込む | [イベント（予定）](events.md) |
| 月・週・日・リスト・タイムラインを切り替える、表示する期間を変える、ツールバーを変える | [ビューとナビゲーション](views.md) |
| 会議室や担当者ごとに列・行を分けて表示する（v1.4 から） | [リソース](resources.md) |
| クリックを受け取る、予定をドラッグで移動・伸縮させる、範囲を選択させる | [操作](interaction.md) |
| 色、テーマ、文言、日付の書式、言語を変える、予定を自分で描く | [見た目のカスタマイズ](appearance.md) |
| 設定できる項目と既定値を調べる | [オプション](options.md) |
| Visual Studio のデザイナーや XAML で設定する | [デザイナー](designer.md) |
| Avalonia・WinForms・WPF で名前や書き方が違うところを知る | [UI による違い](ui-differences.md) |
| うまく動かないとき | [困ったときは](troubleshooting.md) |

## 知っておくこと

- **対象**: .NET Framework 4.8 のプロジェクトです。Avalonia 版は Avalonia 11.3.x が必要です（12 以降は .NET Framework に対応していません）。
- **入手先**: パッケージは [GitHub の Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) で配布しています。nuget.org にはありません。
- **日時の扱い**: 日時は壁時計時刻（`DateTime`、`Kind=Unspecified`）として扱います。渡した `DateTime` の年月日・時分秒が
  そのまま表示されます。`Kind=Utc` の値と、`Z` やオフセットの付いた ISO 文字列だけは PC のローカル時刻に変換されます
  （詳しくは [イベント（予定）](events.md)）。
- **用語**: このガイドの「イベント」はカレンダーに表示する予定（`EventInput`）のことです。.NET のイベント（`EventClick` など）は「通知」と呼びます。
- **バージョン**: 途中の版で入った機能には「v1.4 から」のように書いてあります。書いていないものは v1.0 から使えます。
- **C# のバージョン**: .NET Framework のプロジェクトは既定で C# 7.3 です。ガイドの例は 7.3 で書けるようにしてありますが、
  テーマの色を `with` で変える例など一部は C# 9 以降が必要です（csproj に `<LangVersion>latest</LangVersion>` を足します）。
- **IntelliSense**: 公開されている型とメンバーにはすべて説明（英語）が付いています。Visual Studio で名前にカーソルを合わせると読めます。

## サンプル

リポジトリの `samples/` に、3 つの UI それぞれのサンプル アプリがあります。同じデモ データで、全ビューと主な設定を試せます。

```powershell
dotnet run --project samples/CalendarUI.Samples.Avalonia
dotnet run --project samples/CalendarUI.Samples.WinForms
dotnet run --project samples/CalendarUI.Samples.Wpf
```
