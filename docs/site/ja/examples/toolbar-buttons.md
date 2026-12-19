# ツールバーのボタン

カレンダーの上のツールバーを組み立てます。タイトルとボタンの並び、ボタンの文字、イベントを追加する自分のボタンを設定します。
ツールバーをアプリに合わせたいときに使います。

![ビューのボタンを並べたツールバー](/images/ja/toolbar-buttons.png)

## コード

3 つの UI で同じコードです。`using System.Collections.Generic;` が必要です。

```csharp
int added = 0;
calendar.Engine.SetOptions(o =>
{
    // 左 | 中央 | 右。空白で区切ると離れ、コンマで区切るとつながったグループになる
    o.HeaderToolbar = new HeaderToolbar("prev,next today add", "title", "dayGridMonth,timeGridWeek,listWeek");

    o.ButtonText = new Dictionary<string, string>
    {
        ["today"] = "今日へ",
        [BuiltInViews.DayGridMonth] = "月",
        [BuiltInViews.TimeGridWeek] = "週",
        [BuiltInViews.ListWeek] = "予定表",
    };
    o.Icons = new Dictionary<string, string> { ["prev"] = "◀", ["next"] = "▶" };

    o.CustomButtons = new Dictionary<string, CustomButton>
    {
        ["add"] = new CustomButton("追加", () =>
        {
            added++;
            calendar.AddEvent(new EventInput
            {
                Id = "new" + added, Title = "新しい予定 " + added,
                Start = calendar.Engine.Date.AddHours(9 + added), End = calendar.Engine.Date.AddHours(10 + added),
            });
        }),
    };
});
```

`HeaderToolbar` はコントロールのプロパティでもあります。XAML と WinForms のデザイナーでは、1 つの文字列で書きます。

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar x:Name="calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

```csharp [WinForms]
// コードで同じ文字列を使う場合。デザイナーでは、HeaderToolbar プロパティにこの文字列を入力します。
calendar.HeaderToolbar = HeaderToolbar.Parse("prev,next today | title | dayGridMonth,timeGridWeek,listWeek");
```

```xml [WPF (.xaml)]
<cal:EventCalendar x:Name="calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

:::

## しくみ

- [`HeaderToolbar`](../options/view-toolbar.md#headertoolbar): ツールバーの 3 つの部分です。書ける名前は、`title`、`prev`、`next`、`today`、
  ビュー名、自分のボタンの名前です。どれにも当てはまらない名前は無視されます。既定は、左がタイトル、右が `today prev,next` です。
- [`ButtonText`](../options/view-toolbar.md#buttontext): 名前ごとの文字です。ビューのボタンの文字は、既定ではそのビューの期間の名前
  （「月」「週」「日」「年」）なので、`timeGridWeek` と `listWeek` はどちらも「週」になります。書かなかった名前は、内蔵の文言のままです。
- [`Icons`](../options/view-toolbar.md#icons): `prev` と `next` に表示する記号です（既定は「‹」と「›」）。
- [`CustomButtons`](../options/view-toolbar.md#custombuttons): 名前を付けた自分のボタンです。`new CustomButton(文字, 押されたときの処理, 押された状態か)` で、
  2 番目と 3 番目は省略できます。`calendar.Engine.Date` は、カレンダーの基準の日付です。

## 注意

- `ButtonText`、`Icons`、`CustomButtons` は、設定し直すと丸ごと置き換わります。変えたいものは 1 つの辞書にまとめてください。
- 自分のボタンの文字や、押された状態（`active`）を後から変えるときは、新しい辞書で `CustomButtons` を設定し直します。
- ビュー名と同じ名前で登録した自分のボタンは、そのビューのボタンの代わりになります。
- **ツールバーを出さない**: `calendar.HeaderToolbar = HeaderToolbar.None;`。自分のボタンから `calendar.Prev()`、`calendar.Next()`、
  `calendar.GotoToday()` を呼び、`calendar.View` を設定します。タイトルの文字は `calendar.Engine.View.Title` で取れます。
- `ButtonText` のキーには、`prev` と `next`（2 つのボタンのツールチップ）、`close`（「他 N 件」のポップアップを閉じるボタン）もあります。

## 関連ページ

- [独自のビュー](custom-view.md): 自分のビューのボタン
- [言語と地域](locale.md): 内蔵の文言（英語と日本語）
- [ビューとツールバーのオプション](../options/view-toolbar.md)
