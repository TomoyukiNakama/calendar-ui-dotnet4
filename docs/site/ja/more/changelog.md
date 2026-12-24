# 変更履歴

CalendarUI の各バージョンで変わったことを、新しい順にまとめています。

パッケージは、1.4.1 から [nuget.org](https://www.nuget.org/packages?q=CalendarUI) にあります。それより前のものは
[GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) にあります。すべてのバージョンがパッケージとして
公開されたわけではありません。

| バージョン | パッケージ | 日付 | 主な内容 |
|---|---|---|---|
| 1.5.0 | 1.5.0 | 未リリース | .NET 10 対応 |
| 1.4.4 | 1.4.4 | 2026-12-19 | パッケージごとの README |
| 1.4.3 | 1.4.3 | 2026-12-19 | README にスクリーンショットを追加 |
| 1.4.2 | 1.4.2 | 2026-12-19 | README を英語に |
| 1.4.1 | 1.4.1 | 2026-12-19 | nuget.org で公開した最初の版 |
| 1.4 | 1.4.0 | 2026-12-19 | リソース、タイムライン、リソース タイムライン、テーマの `With...` メソッド |
| 1.3 | —（1.4.0 に含まれます） | — | WPF のデザイナー対応 |
| 1.2 | 1.2.0 | 2026-12-18 | WPF のコントロール |
| 1.1 | 1.1.0 | 2026-12-10 | 最初のパッケージ。WinForms と Avalonia のデザイナー対応 |
| 1.0 | —（1.1.0 に含まれます） | — | 基本のビュー、操作、テーマ |

同じバージョンのパッケージは、そろえて使います（`CalendarUI.Core` と UI のパッケージを同じバージョン番号にします）。
入れ方と更新の方法は [インストール](../guide/installation.md) にあります。

## 1.5.0

まだリリースしていません。

- .NET 10 に対応しました。`CalendarUI.Avalonia`、`CalendarUI.WinForms`、`CalendarUI.Wpf` には、.NET Framework 4.8 向けに加えて
  .NET 10 向けのビルドが入り、NuGet がプロジェクトに合うほうを選びます。パッケージ名とインストールのコマンドは変わりません。
  `CalendarUI.Core` は `netstandard2.0` のままです。.NET 11 のアプリでは .NET 10 向けのビルドが使われます。.NET 8 と .NET 9 には
  対応していません。
- API と描画は、.NET Framework 4.8 と .NET 10 で同じです。
- Avalonia は、.NET 10 でも 11.3.x のままです。
- デザイナー: WPF のデザイナーの追加機能（「Calendar」メニュー、ツールボックスのアイコン）は .NET Framework のプロジェクトでだけ
  使えます。.NET 10 のプロジェクトでは、WinForms のスマート タグが出ないことがあります。

**修正**

- 内部: 文字列の幅を .NET Framework 4.8 と .NET 10 で同じ方法で測るようにし、両方でレイアウトが同じになるようにしました。

[インストール](../guide/installation.md#対象のフレームワーク) と [デザイナー](designer.md#net-10-のプロジェクト) も見てください。

## 1.4.4

- README をパッケージごとに分けました。`CalendarUI.Core` の README には、コントロールが入っていないことと、どのパッケージを
  インストールすればよいかを書きました。
- コントロールは 1.4.3 と同じです。

## 1.4.3

- パッケージの README に、6 つのビューのスクリーンショットを載せました。コントロールは 1.4.2 と同じです。

## 1.4.2

- パッケージに入っていて nuget.org に表示される README を、英語にしました。日本語版は
  [GitHub](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/README.ja.md) にあります。
- コントロールは 1.4.1 と同じです。

## 1.4.1

nuget.org で公開した最初の版です（`CalendarUI.Core`、`CalendarUI.Avalonia`、`CalendarUI.WinForms`、`CalendarUI.Wpf`）。
コントロールの動作は 1.4.0 と同じです。

- このドキュメント サイト（英語と日本語）を作りました。リポジトリの `docs/guide` にあったガイドは、このサイトに置き換わりました。
- `SlotLabelInterval` の IntelliSense の説明を直しました。設定していないとき、スロットが 1 時間より短ければ、
  ラベルは 2 スロットごとに付きます。

## 1.4

パッケージ 1.4.0 として公開しました（`CalendarUI.Core`、`CalendarUI.Avalonia`、`CalendarUI.WinForms`、`CalendarUI.Wpf`）。

**リソース**

- イベントをリソースに割り当てられます（`EventInput.ResourceIds`）。コントロールは、リソースの一覧
  （`CalendarResources`。中身は `ResourceInput`）を受け取ります。
- 新しいビュー `resourceTimeGridDay` と `resourceTimeGridWeek`: 時間グリッドを、リソースごとの列に分けて表示します。
- 新しいオプション（コントロールのプロパティにもあります）: `DatesAboveResources`、`FilterEventsWithResources`、
  `FilterResourcesWithEvents`。
- リソースごとに、イベントの色を決められます（`EventBackgroundColor`、`EventTextColor`）。
- イベントを、あるリソースから別のリソースへドラッグできます。

**タイムライン**

- 新しいビュー `timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear`: 時間が左から右へ進みます。
- 新しいオプション `SlotWidth`（コントロールのプロパティ）と、新しい書式のオプション `MonthHeaderFormat`。

**リソース タイムライン**

- 新しいビュー `resourceTimelineDay`、`resourceTimelineWeek`、`resourceTimelineMonth`、`resourceTimelineYear`:
  タイムラインを、リソースごとの行に分けて表示します。
- リソースを入れ子にできます（`ResourceInput.Children`）。子のある行は、開いたり閉じたりできます。新しいオプション
  `ResourcesInitiallyExpanded` と、新しい通知 `ResourceExpandChanged` があります。

**テーマ**

- `CalendarTheme` に、色ごとの `With...` メソッド（`WithEventBackground`、`WithTodayBackground` など）を追加しました。
  C# のどの版でも（C# 7.3 でも）、独自のテーマを作れます。

**ドキュメント**

- 利用者向けのガイドと、公開 API すべての XML ドキュメント コメントを追加しました。説明は IntelliSense に出ます。

**修正**

- WinForms: コントロールを破棄したとき、リソースのコレクションの変更を追うのもやめるようにしました。
- Avalonia: `CalendarTheme` に `null` を設定すると、ライト テーマになるようにしました。
- `SlotDuration` が 0 以下のときは、30 分として扱います。
- `LazyFetching` がオフのとき、イベントソースを呼び直すのは、表示する範囲かソースの一覧が変わったときだけにしました。
- WPF のデザイナー: タイムラインのビューをデザイナーが認識するようにしました。

[チュートリアル: リソース](../tutorial/07-resources.md)、[タイムライン](../examples/timeline.md)、
[リソース タイムライン](../examples/resource-timeline.md)、[テーマと見た目](theming.md) も見てください。

## 1.3

単独では公開していません。パッケージ 1.4.0 に含まれます。

- WPF のデザイナー対応: デザイン画面の右クリックのメニューに「Calendar」（ビュー、テーマ、プレビューの移動）、
  ツールボックスにアイコン付きの項目、プロパティ ウィンドウにプロパティの分類と説明。

[デザイナー](designer.md) も見てください。

## 1.2

パッケージ 1.2.0 として公開しました。

- 新しいパッケージ `CalendarUI.Wpf`: WPF のコントロール（`CalendarUI.Wpf.EventCalendar`、XAML の名前空間は
  `urn:calendarui-wpf`）。ビュー、オプション、通知は、Avalonia・WinForms のコントロールと同じです。

[クイック スタート: WPF](../guide/wpf.md) も見てください。

## 1.1

パッケージ 1.1.0 として公開しました。最初のリリースです（`CalendarUI.Core`、`CalendarUI.Avalonia`、
`CalendarUI.WinForms`）。1.0 の内容をすべて含みます。

- WinForms のデザイナー対応: ツールボックスのコントロール、プロパティ グリッドのオプション、スマート タグ、
  デザイン画面でクリックできるツールバー。
- Avalonia: コントロールのオプションをすべて XAML の属性で書けるようになり、プレビューアーに反映されます。
- ライセンスを MIT にしました。

[デザイナー](designer.md) も見てください。

## 1.0

単独では公開していません。パッケージ 1.1.0 に含まれます。

- .NET Framework 4.8 で動く、Avalonia 11.3 と WinForms のコントロール（共通のコアの上に作られています）。
- ビュー: `dayGridMonth`、`dayGridWeek`、`dayGridDay`、`timeGridWeek`、`timeGridDay`、`listDay`、`listWeek`、
  `listMonth`、`listYear` と、期間を変えた自分のビュー。
- タイトル、移動、ビューのボタンを並べたツールバーと、自分のボタン。
- リスト、関数、複数のソースからのイベント。背景イベント。終日のイベントと時刻のあるイベント。
- 操作: 日付とイベントのクリック、ドラッグでのイベントの移動と長さの変更、範囲の選択。制約と、変更の取り消し。
- ライト テーマとダーク テーマ、独自のテーマ。
- カルチャに合わせた、日本語と英語の文言と日付の書式。
- イベントの文字の差し替え（`EventContent`）と、自分のコードでのイベントの描画（`CustomDrawEvent`）。

## 関連ページ

- [インストール](../guide/installation.md)
- [ビュー](../reference/view-object.md): どのビューがどのバージョンからあるか
- [UI による違い](ui-differences.md)
