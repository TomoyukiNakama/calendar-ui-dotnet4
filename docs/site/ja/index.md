---
layout: home

hero:
  name: CalendarUI
  text: .NET Framework 4.8 と .NET 10 で動くイベント カレンダー
  tagline: 月・週・日・リスト・タイムライン・リソースのビューを、Avalonia・WinForms・WPF で同じ API から使えます。
  actions:
    - theme: brand
      text: はじめる
      link: /ja/guide/
    - theme: alt
      text: チュートリアル
      link: /ja/tutorial/
    - theme: alt
      text: 例
      link: /ja/examples/

features:
  - title: 3 つの UI を 1 つの API で
    details: Avalonia 11.3・WinForms・WPF のコントロールは、オプション・メソッド・通知が共通です。1 つの UI で覚えたことが、ほかの UI でもそのまま使えます。
  - title: いろいろなビュー
    details: 日グリッド（月・週・日）、時間グリッド、リスト、タイムラインのほか、会議室や担当者ごとにイベントを分けるリソースのビューがあります。
  - title: ドラッグ・リサイズ・選択
    details: 利用者はイベントを動かし、長さを変え、範囲を選んで新しいイベントを作れます。変更を受け入れるか取り消すかは、コードで決められます。
  - title: デザイナー対応
    details: WinForms と WPF ではプロパティ ウィンドウで、Avalonia と WPF では XAML の属性でオプションを設定できます。
  - title: テーマと言語
    details: ライトとダークのテーマ、独自の配色に対応しています。英語と日本語の文言を内蔵し、日付の書式はカルチャに合わせて変わります。
  - title: .NET Framework 4.8 と .NET 10 で動作
    details: 既存のデスクトップ アプリにも、新しく作るアプリにも組み込めます。同じパッケージが両方のフレームワークに対応しています（.NET 10 は v1.5 から）。このドキュメントの例は、.NET Framework のプロジェクトの既定である C# 7.3 でも、新しい C# でもコンパイルできます。
---

## いちばん小さな例

コントロールをウィンドウかフォームに置き、イベントを渡して、クリックを受け取ります。
ここで 3 つの UI の間で違うのは、イベントを渡すプロパティの名前だけです。

::: code-group

```csharp [Avalonia]
calendar.View = "timeGridWeek";
calendar.Events = new[]
{
    new EventInput { Title = "会議", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("クリック: " + e.Event.Title);
```

```csharp [WinForms]
calendar.View = "timeGridWeek";
calendar.CalendarEvents = new[]
{
    new EventInput { Title = "会議", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("クリック: " + e.Event.Title);
```

```csharp [WPF]
calendar.View = "timeGridWeek";
calendar.Events = new[]
{
    new EventInput { Title = "会議", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("クリック: " + e.Event.Title);
```

:::

空のプロジェクトからこれを作るには、[CalendarUI とは](guide/index.md) と [インストール](guide/installation.md) を読んでから、
使う UI のクイック スタート（[Avalonia](guide/avalonia.md)・[WinForms](guide/winforms.md)・[WPF](guide/wpf.md)）に進んでください。
