# 日ビュー

1 日を 15 分刻みの時間グリッドで表示します。最初は朝の時刻までスクロールし、現在時刻に線を引き、マウス ポインターの下の時刻に
目印を出します。診察や面談の予約のように、1 日の細かい予定を扱う画面に使います。

![日ビュー](/images/ja/day-view.png)

## コード

3 つの UI で同じコードです。

```csharp
calendar.View = BuiltInViews.TimeGridDay;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "");
calendar.SlotDuration = TimeSpan.FromMinutes(15);   // 15 分刻み
calendar.ScrollTime = TimeSpan.FromHours(8);        // 最初は 8:00 までスクロール
calendar.NowIndicator = true;                       // 現在時刻の線
calendar.Pointer = true;                            // ポインターの下の時刻に目印
calendar.Engine.SetOptions(o =>
{
    o.SlotLabelInterval = TimeSpan.FromMinutes(30); // 時刻のラベルは 30 分ごと
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "checkup", Title = "健康診断",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(45),
});
calendar.AddEvent(new EventInput
{
    Id = "call", Title = "仕入先と電話", Color = "#00897B",
    Start = today.AddHours(10).AddMinutes(15), End = today.AddHours(10).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "lunch", Title = "昼食",
    Start = today.AddHours(12), End = today.AddHours(13),
});
```

## しくみ

- [`View`](../options/view-toolbar.md#view): `timeGridDay` は、カレンダーの基準の日付（最初は今日）を表示します。
  `prev` と `next` のボタンで 1 日ずつ動きます。
- [`SlotDuration`](../options/time-grid.md#slotduration): 時間の枠 1 つの長さです（既定は 30 分）。
- [`ScrollTime`](../options/time-grid.md#scrolltime): 最初にスクロールしておく時刻です（既定は 6:00）。ビューや表示する期間が
  変わったときにも適用されます。
- [`NowIndicator`](../options/time-grid.md#nowindicator) と [`Pointer`](../options/interaction.md#pointer): 現在時刻の線と、
  ポインターの下の目印です。
- [`SlotLabelInterval`](../options/time-grid.md#slotlabelinterval): 時刻のラベルを出す間隔です。コントロールのプロパティにはないので、
  `calendar.Engine.SetOptions` で設定します。設定しないと、1 時間より短い枠では 1 時間ごとにラベルが出ます。

## バリエーション

- **別の日から始める**: `calendar.GotoDate(new DateTime(2027, 4, 1));`（[メソッド](../reference/methods.md)）。
  日時は壁時計時刻です。タイムゾーンの変換はしません。
- **日付をまたいで終わる 1 日**: `calendar.SlotMaxTime = TimeSpan.FromHours(26);` とすると、翌日の 2:00 までを同じ列に表示します
  （[`SlotMaxTime`](../options/time-grid.md#slotmaxtime)）。
- **1 週間ずつ動かす**: `calendar.Engine.SetOptions(o => o.DateIncrement = CalendarDuration.FromWeeks(1));` とすると、`prev` と `next` で
  同じ曜日へ動きます（[`DateIncrement`](../options/date-navigation.md#dateincrement)）。
- `dayGridDay` は 1 日をセル 1 つで、`listDay` はリストで、`timelineDay` はタイムラインで表示します。

## 関連ページ

- [週ビュー](week-view.md)
- [独自のビュー](custom-view.md): 4 日分の時間グリッド
- [時間グリッドのオプション](../options/time-grid.md)
