# 言語と地域

カレンダーの言語と地域を設定します。はじめに、文言を内蔵している日本語にします。次に、文言を自分で用意してドイツ語にします。
カレンダーをアプリのカルチャとは別の言語にしたいときや、英語と日本語以外の言語が必要なときに使います。

![日本語の月ビュー](/images/ja/month-view.png)

## コード

### 内蔵している言語

3 つの UI で同じコードです。`using System.Globalization;` が必要です。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
calendar.FirstDay = DayOfWeek.Monday;   // 週の始まりの曜日は、カルチャからは決まらない
```

Avalonia と WPF では、XAML で書けます。

```xml
<cal:EventCalendar x:Name="calendar" Culture="ja-JP" FirstDay="Monday" />
```

### ほかの言語

日付と時刻は、どのカルチャにも従います。ボタンや見出しの文言は英語と日本語だけを内蔵しているので、ほかの言語では
文言を置き換えます。`using System.Collections.Generic;` も必要です。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("de-DE");
calendar.FirstDay = DayOfWeek.Monday;
calendar.AllDayContent = "Ganztägig";
calendar.NoEventsContent = "Keine Termine";
calendar.Engine.SetOptions(o =>
{
    o.ButtonText = new Dictionary<string, string>
    {
        ["today"] = "Heute",
        [BuiltInViews.DayGridMonth] = "Monat",
        [BuiltInViews.TimeGridWeek] = "Woche",
        [BuiltInViews.TimeGridDay] = "Tag",
        ["prev"] = "Zurück",       // 2 つのボタンのツールチップ
        ["next"] = "Weiter",
        ["close"] = "Schließen",   // 「他 N 件」のポップアップを閉じるボタン
    };
    o.MoreLinkContent = count => "+" + count + " weitere";
});
```

## しくみ

- [`Culture`](../options/locale-formats.md#culture): 文言と日付の書式に使うカルチャです。設定しないときは、アプリの現在のカルチャ
  （`CultureInfo.CurrentCulture`）が使われます。
- **文言**: カルチャの言語が日本語（`ja`）なら日本語、それ以外のカルチャでは英語になります。
- **日付と時刻**: 曜日や月の名前、月と日の順序、12 時間制か 24 時間制かは、言語に関係なく、カルチャから決まります。
- [`FirstDay`](../options/date-navigation.md#firstday) は、カルチャとは別に設定します。既定は日曜です。
- 文言は、[`ButtonText`](../options/view-toolbar.md#buttontext)、[`AllDayContent`](../options/time-grid.md#alldaycontent)、
  [`NoEventsContent`](../options/list.md#noeventscontent)、[`MoreLinkContent`](../options/day-grid.md#morelinkcontent) で置き換えます。
  最初と最後のものはコントロールのプロパティにないので、`calendar.Engine.SetOptions` で設定します。

## 内蔵の文言

| 文言 | 英語 | 日本語 |
|---|---|---|
| `today` ボタン | Today | 今日 |
| ビューのボタン | Day, Week, Month, Year | 日, 週, 月, 年 |
| 終日の段の見出し | All-day | 終日 |
| リスト ビューで予定がないとき | No events | 予定はありません |
| その日の隠れているイベント | +N more | 他 N 件 |

## 注意

- `ButtonText` には、ツールバーに置くビューごとに項目が必要です。書かなかった名前は、内蔵の（英語の）文言のままです。
- 日本語の環境で英語の文言が出る、またはその逆のときは、アプリのカルチャが思っているものと違っています。`Culture` を明示して
  ください（[困ったときは](../more/troubleshooting.md)）。
- リソース タイムライン（v1.4 から）には、`ButtonText` のキーがあと 2 つあります。リソースを開閉するボタンのツールチップの
  `expand` と `collapse` です。
- 日付の書き方をカルチャのものから変えるには、[日付の書式](date-formats.md) を見てください。

## 関連ページ

- [日付の書式](date-formats.md)
- [ツールバーのボタン](toolbar-buttons.md)
- [ロケールと書式のオプション](../options/locale-formats.md)
