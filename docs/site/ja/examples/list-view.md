# リスト ビュー

期間内のイベントを、日ごとの見出しの下にリストで並べます。ツールバーのボタンで、日・週・月を切り替えられるようにします。
期間内にイベントがないときは文字を表示し、その文字をクリックすると今日へ戻ります。予定表（アジェンダ）に使います。

![1 週間のリスト ビュー](/images/ja/list-view.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.ListWeek;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "listDay,listWeek,listMonth");
calendar.NoEventsContent = "予定はありません。クリックすると今日へ移動します。";
calendar.Engine.SetOptions(o =>
{
    o.NoEventsClick = view => calendar.GotoToday();   // 上の文字がクリックされたとき
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "standup", Title = "朝会",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(15),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "設計レビュー", Color = "#6C5CE7",
    Start = today.AddHours(13), End = today.AddHours(14).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "holiday", Title = "休み", AllDay = true,
    Start = today.AddDays(1),
});
calendar.AddEvent(new EventInput
{
    Id = "release", Title = "リリース（夜間）", Color = "#D63031",   // 2 日とも表示される
    Start = today.AddDays(2).AddHours(22), End = today.AddDays(3).AddHours(2),
});
```

## しくみ

- [`View`](../options/view-toolbar.md#view): `listWeek` は 1 週間のイベントを並べます。イベントのある日だけに見出しが付き、
  その下に、色の印・時刻・タイトルの行がイベントごとに並びます。
- [`HeaderToolbar`](../options/view-toolbar.md#headertoolbar): 右の部分に、3 つのリスト ビューのボタンを置いています。
- [`NoEventsContent`](../options/list.md#noeventscontent): 期間内にイベントがないときに、ビューの中央に表示する文字です
  （内蔵の文言は「予定はありません」）。
- [`NoEventsClick`](../options/list.md#noeventsclick): その文字がクリックされたときに呼ばれます。引数は今の
  [ビュー](../reference/view-object.md) です。コントロールのプロパティにはないので、`calendar.Engine.SetOptions` で設定します。
- 日をまたぐイベントは、それぞれの日に表示されます。

## 注意

- リスト ビューは `listDay`、`listWeek`、`listMonth`、`listYear` の 4 つです。
- リスト ビューでは範囲選択はできません（[`Selectable`](../options/interaction.md#selectable) は効きません）。
- 日の見出しには左と右の文字があります。[`ListDayFormat`](../options/locale-formats.md#listdayformat)（既定は曜日）と
  [`ListDaySideFormat`](../options/locale-formats.md#listdaysideformat)（日付）です。イベントの時刻は
  [`EventTimeFormat`](../options/locale-formats.md#eventtimeformat) に従います。
- `timeGridWeek` と `listWeek` を一緒にツールバーに置くと、どちらのボタンも「週」になります。
  [ツールバーのボタン](toolbar-buttons.md) のように、`ButtonText` で名前を付けてください。

## 関連ページ

- [独自のビュー](custom-view.md): 2 週間分のリスト
- [日付の書式](date-formats.md)
- [リストのオプション](../options/list.md)
