# クリック

日付のクリック、イベントのクリック、イベントの上でのポインターの出入りに反応する例です。日を開く、イベントの詳細を表示する、ポインターを乗せている間ステータス バーを更新する、といった用途に使います。

## コード

クリックには、オプションの設定は要りません。コントロールが通知（.NET のイベント）で知らせます。コードは 3 つの UI で同じです。`using System.Diagnostics;` が必要です。

```csharp
// 月ビューで日をクリックしたら、その日を開く
calendar.DateClick += (sender, e) =>
{
    Debug.WriteLine("日付: " + e.DateStr + ", allDay=" + e.AllDay + ", view=" + e.View.Type);
    if (e.View.Type == BuiltInViews.DayGridMonth)
    {
        calendar.View = BuiltInViews.TimeGridDay;
        calendar.GotoDate(e.Date);
    }
};

// イベントをクリックしたら、詳細を表示する
calendar.EventClick += (sender, e) =>
{
    Debug.WriteLine("イベント: " + e.Event.Id + " " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
};

// ポインターがイベントに乗った・離れた（この 2 つはエンジンの通知）
calendar.Engine.EventPointerEnter += (sender, e) => Debug.WriteLine("乗った: " + e.Event.Title);
calendar.Engine.EventPointerLeave += (sender, e) => Debug.WriteLine("離れた: " + e.Event.Title);
```

## しくみ

- [`DateClick`](../reference/notifications.md) は、日のマス、終日の段、時間枠の空いている場所をクリックすると通知されます。引数（`DateClickEventArgs`）の内容は次のとおりです。

  | プロパティ | 内容 |
  |---|---|
  | `Date` | クリックした日の 0:00。時間枠では、ポインターの位置を [`SnapDuration`](../options/interaction.md#snapduration) の刻みに合わせた時刻 |
  | `DateStr` | `Date` を `yyyy-MM-ddTHH:mm:ss` の形にした文字列 |
  | `AllDay` | 日を単位とする場所（日のマス、終日の段、1 日 1 列のタイムライン）なら `true` |
  | `View` | 表示中のビュー。`Type` がビュー名 |
  | `Resource` | リソースのビューでは、クリックした列・行のリソース（v1.4 から）。ほかのビューでは `null` |

- [`EventClick`](../reference/notifications.md) は、イベントをクリックすると通知されます。`e.Event` がクリックされたイベント（[`CalendarEvent`](../reference/event-object.md)）で、自分で付けたデータは `e.Event.ExtendedProps` から読めます。
- `EventPointerEnter` と `EventPointerLeave` は、`calendar.Engine` にだけあります。ポインターがあるイベントから別のイベントへ直接移ったときは、前のイベントの「離れた」、次のイベントの「乗った」の順に届きます。
- [`View`](../options/view-toolbar.md#view) と [`GotoDate`](../reference/methods.md) で、ビューと日付を切り替えています。

日時はすべて壁時計時刻（`DateTime`、`Kind=Unspecified`）です。

## 補足

- [`Editable`](../options/interaction.md#editable) や [`Selectable`](../options/interaction.md#selectable) を有効にしていても、[`EventDragMinDistance`](../options/interaction.md#eventdragmindistance) / [`SelectMinDistance`](../options/interaction.md#selectmindistance) より小さい動きで離せば、クリックになります。
- リスト ビューには日付のクリックはありません。リストの行と、「+N more」のポップアップの中のイベントはクリックできます。
- [`ValidRange`](../options/date-navigation.md#validrange) の範囲の外の日をクリックしても、通知されません。
- `DateClick` と `EventClick` は `calendar.Engine` にもあります。コントロールはそれをそのまま伝えているので、どちらで受け取っても同じです。

## 関連ページ

- [チュートリアル 3: クリックに反応する](../tutorial/03-clicks.md)
- [選択して予定を作る](./select-to-create.md)
- [ドラッグとリサイズ](./drag-and-resize.md)
- [通知](../reference/notifications.md)
