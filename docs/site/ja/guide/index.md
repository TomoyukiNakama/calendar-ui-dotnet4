# CalendarUI とは

CalendarUI は、.NET Framework 4.8 または .NET 10 のデスクトップ アプリに予定表（イベント カレンダー）を表示するコントロールです。
Avalonia・WinForms・WPF の 3 つの UI フレームワークそれぞれにコントロールがあります。オプション、メソッド、データの型は
共通なので、どの UI でもほとんど同じコードで使えます。

![イベントを表示した月ビュー](/images/ja/month-view.png)

## パッケージ

| 使う UI | 追加するパッケージ | コントロール | 名前空間 |
|---|---|---|---|
| Avalonia | `CalendarUI.Avalonia` | `EventCalendar` | `CalendarUI.Avalonia` |
| WinForms | `CalendarUI.WinForms` | `EventCalendarControl` | `CalendarUI.WinForms` |
| WPF | `CalendarUI.Wpf`（v1.2 から） | `EventCalendar` | `CalendarUI.Wpf` |

アプリの UI フレームワークに合うパッケージを選びます。プロジェクトに追加するのは、その 1 つだけです。

3 つのパッケージはどれも、4 つ目のパッケージ `CalendarUI.Core` に依存していて、これは自動で一緒に入ります。
`CalendarUI.Core` には UI に関係しないものがすべて入っています。イベントやオプションの型（`EventInput`、`HeaderToolbar`、
`CalendarTheme` など。名前空間は `CalendarUI`）、日付の計算、ドラッグや選択の処理です。

## 必要なもの

- Windows 上の **.NET Framework 4.8** または **.NET 10** のプロジェクト（.NET 10 は v1.5 から）。同じパッケージで両方に対応しています。
  どのプロジェクトを作ればよいかは [インストール](installation.md#対象のフレームワーク) にあります。.NET 8 と .NET 9 には対応していません。
- Avalonia 版では **Avalonia 11.3.x**（.NET 10 でも同じ）。Avalonia 12 以降は .NET Framework に対応しておらず、.NET 10 でも
  CalendarUI はまだ対応していないため、使えません。
- WinForms 版と WPF 版には、ほかに必要なものはありません。

パッケージは [nuget.org](https://www.nuget.org/packages?q=CalendarUI) にあります。プロジェクトへの入れ方は
[インストール](installation.md) で説明します。

## できること

**ビュー**

| 種類 | ビュー名 | 表示 |
|---|---|---|
| 日グリッド | `dayGridMonth`、`dayGridWeek`、`dayGridDay` | 1 日が 1 つのセルで、イベントはセルの中に積まれます |
| 時間グリッド | `timeGridWeek`、`timeGridDay` | 1 日が 1 列で、時刻が縦に進みます。上に終日の段があります |
| リスト | `listDay`、`listWeek`、`listMonth`、`listYear` | 期間内のイベントを、日ごとの見出しの下にリストで並べます |
| タイムライン（v1.4 から） | `timelineDay`、`timelineWeek`、`timelineMonth`、`timelineYear` | 時間が左から右へ進み、イベントは横長の帯になります |
| リソースの時間グリッド（v1.4 から） | `resourceTimeGridDay`、`resourceTimeGridWeek` | リソース（会議室・担当者など）ごとに列を分けた時間グリッド |
| リソース タイムライン（v1.4 から） | `resourceTimelineDay`、`resourceTimelineWeek`、`resourceTimelineMonth`、`resourceTimelineYear` | リソースごとに行を分けたタイムライン |

組み込みのビューを元にして、独自のビュー（たとえば 4 日分の時間グリッド）を定義することもできます。

**機能**

- タイトル、移動のボタン、ビューのボタン、独自のボタンを並べたツールバー。何をどこに置くかを決められます。
- イベントは、配列・リスト・`ObservableCollection` で渡すか、表示している期間の分だけ後から読み込みます。
- 終日のイベント、時刻のあるイベント、背景イベント。イベントごとの色。
- イベントや日付のクリックの通知。
- ドラッグでのイベントの移動、長さの変更、日付や時間の範囲の選択。操作できる場所を制限する決まりと、変更を取り消す方法があります。
- リソース: 会議室や担当者などでイベントを分けて表示します。リソース タイムラインでは入れ子のリソースも使えます（v1.4 から）。
- イベントの多い日の「+N more」、現在時刻の線、週番号、日付の強調、利用者が移動できる日付の範囲。
- ライトとダークのテーマ、独自の配色。英語と日本語の文言を内蔵。カルチャに合わせた日付の書式。
- イベントを自分で描くこと。
- デザイナー対応: WinForms と WPF のプロパティ ウィンドウ、Avalonia と WPF の XAML の属性。

## JavaScript の EventCalendar との関係

CalendarUI は、JavaScript のライブラリ [EventCalendar](https://github.com/vkurko/calendar) を .NET に移植したものです。
API はそのライブラリにならっていて、ビュー、オプション、コールバックが対応しています。名前は .NET の書き方にしてあります。

| EventCalendar（JavaScript） | CalendarUI |
|---|---|
| オプション `slotDuration` | プロパティ `SlotDuration` |
| メソッド `getEventById()` | メソッド `GetEventById()` |
| コールバック `eventClick` | 通知（.NET のイベント）`EventClick` |
| ビュー名 `'timeGridWeek'` | 同じ文字列 `"timeGridWeek"`、または定数 `BuiltInViews.TimeGridWeek` |

CalendarUI を使うのに、JavaScript のライブラリを知っている必要はありません。知っている場合は、その知識のほとんどが
そのまま役に立ちます。ただし、JavaScript のライブラリにあるものがすべてあるわけではありません。このドキュメントには、
CalendarUI にあるものだけを書いています。

## このドキュメントの構成

| 部分 | 内容 |
|---|---|
| はじめに | パッケージを入れて、最初のカレンダーを表示するまで |
| チュートリアル | イベントの表示からテーマまで、前の回に積み重ねていく 8 つの短い回 |
| 例 | やりたいこと 1 つにつき 1 ページ（「選択して予定を作る」「ダーク テーマと独自のテーマ」など）。それぞれ完全なコード付き |
| オプション、メソッドと通知、オブジェクト | リファレンス。すべての設定、メソッド、通知、型 |
| そのほか | テーマと見た目、デザイナー、UI による違い、困ったときは、変更履歴 |

### おすすめの読む順序

1. [インストール](installation.md) — パッケージを入手して、プロジェクトに追加します。
2. 使う UI のクイック スタート（[Avalonia](avalonia.md)・[WinForms](winforms.md)・[WPF](wpf.md)） — 空のプロジェクトから始めて、
   イベントを表示し、クリックに反応するカレンダーを作ります。
3. [チュートリアル](../tutorial/index.md) — クイック スタートで作ったプロジェクトの続きから進めます。
4. [例](../examples/index.md) — 今やりたいことを探して読みます。
5. [オプションのリファレンス](../options/index.md) — 設定の正確な名前、型、既定値が必要になったときに使います。

## このドキュメントの決まり

**イベントと通知。** このドキュメントの「イベント」は、いつもカレンダーに表示する予定（会議、出張など）のことです
（渡すときは `EventInput`、受け取るときは `CalendarEvent`）。`EventClick` や `DatesSet` のようなコントロールの .NET のイベントは、
区別のために「通知」と呼びます。

**日時は壁時計時刻です。** `DateTime` は、入っている年月日と時分がそのまま表示されます。タイムゾーンの変換はしません。
例外として、`Kind=Utc` の値と、`Z` やオフセットで終わる ISO 文字列は、PC のローカル時刻に変換されます。

**3 つの UI。** 3 つの UI でコードが同じときは、1 回だけ示します。変数 `calendar` が、お使いのコントロールです。
違うときは、Avalonia・WinForms・WPF の順のタブで 3 つとも示します。名前が違うものが少しあります。たとえばイベントを渡す
プロパティは、Avalonia と WPF では `Events`、WinForms では `CalendarEvents` です。すべての違いは
[UI による違い](../more/ui-differences.md) にまとめてあります。

**C# 7.3。** .NET Framework のプロジェクトは既定で C# 7.3 なので、C# の例はすべて C# 7.3 でコンパイルできるように書いてあります。
新しい C# を使う .NET 10 のプロジェクトでも、そのままコンパイルできます。
新しい C# でもっと短く書けるところでは、1 行で触れています。

**バージョンの注記。** v1.0 より後に入った機能には「v1.4 から」のような注記があります。注記のないものは v1.0 から使えます。
版の一覧は [変更履歴](../more/changelog.md) にあります。

**IntelliSense。** 公開されている型とメンバーにはすべて説明（英語）が付いていて、Visual Studio で入力中に表示されます。
