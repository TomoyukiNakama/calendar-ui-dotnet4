# 背景イベント

背景イベントは、タイトル付きの枠としてではなく、その期間を塗る色として表示されます。休業日、昼休み、繁忙期など、普通のイベントの下に敷いておきたい期間の目印に使います。

![週ビューの背景イベント](/images/ja/background-events.png)

## コード

イベントを用意します。ここは 3 つの UI で同じです。

```csharp
var events = new[]
{
    // 終日の背景イベント: 12 月 14 日から 18 日まで（End は最後の日の翌日）
    new EventInput
    {
        Id = "focus", AllDay = true,
        Start = new DateTime(2026, 12, 14), End = new DateTime(2026, 12, 19),
        Display = EventDisplay.Background,
        Color = "#00B894",
    },
    // 時刻のある背景イベント: 12 月 16 日の昼休み
    new EventInput
    {
        Id = "lunch",
        Start = new DateTime(2026, 12, 16, 12, 0, 0), End = new DateTime(2026, 12, 16, 13, 0, 0),
        Display = EventDisplay.Background,
        Color = "#FDCB6E",
    },
    // 普通のイベント。背景の上に描かれる
    new EventInput
    {
        Id = "1", Title = "会議",
        Start = new DateTime(2026, 12, 15, 10, 0, 0), End = new DateTime(2026, 12, 15, 11, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
calendar.GotoDate(new DateTime(2026, 12, 16));
```

イベントをコントロールに渡します。

::: code-group

```csharp [Avalonia]
calendar.Events = events;
```

```csharp [WinForms]
calendar.CalendarEvents = events;
```

```csharp [WPF]
calendar.Events = events;
```

:::

## しくみ

- [`EventInput`](../reference/event-object.md) の `Display = EventDisplay.Background` で、イベントが背景イベントになります。カレンダーは、そのイベントの日のマスや時間帯を半透明の色で塗ります。タイトルと時刻は表示しません。
- 背景イベントは、イベントの積み重ねの対象になりません。普通のイベントは位置を変えずに、背景の上に描かれます。
- 色は、ほかのイベントと同じ順で決まります。イベントの `Color`、リソースの色、オプション [`EventBackgroundColor`](../options/events.md#eventbackgroundcolor)、[`EventColor`](../options/events.md#eventcolor) の順です。どれも設定されていないときは、テーマの `BackgroundEvent` の色になります。塗るときの濃さは、テーマの `BackgroundEventOpacity` です。

## 補足

- 背景イベントが表示される場所は、ビューによって違います。

  | ビュー | 終日の背景イベント | 時刻のある背景イベント |
  |---|---|---|
  | 日グリッド（`dayGridMonth` など） | 日のマスを塗る | 表示されない |
  | 時間グリッド（`timeGridWeek` など） | 終日の段と、その日の列全体を塗る | その時間帯を塗る |
  | タイムラインの日・週表示 | その日を塗る | その時間帯を塗る |
  | タイムラインの月・年表示 | その日を塗る | 表示されない |
  | リスト | 表示されない | 表示されない |

- 背景イベントは、ドラッグもリサイズもできません。クリックの対象にもなりません。背景イベントの上をクリックすると、その下の日付のクリック（[`DateClick`](../reference/notifications.md)）になります。
- `EventColor` で設定した既定の色は、背景イベントにも使われます。このオプションを使うときは、背景イベントに自分の `Color` を付けてください。
- `EventDisplay` のほかの値（`Ghost`、`Preview`、`Pointer`）は、ドラッグ中の表示にカレンダーが内部で使うものです。`EventInput` には指定しないでください。
- すべての背景イベントの色と濃さを変えるには、テーマを変えます（`With...` メソッドは v1.4 から）: `calendar.CalendarTheme = CalendarTheme.Light.WithBackgroundEvent("#B2DFDB").WithBackgroundEventOpacity(0.5);`

## 関連ページ

- [イベントの色](./event-colors.md)
- [日付の強調](./highlighted-dates.md)
- [リソースの絞り込み](./filter-resources.md): 背景イベントは、リソースのイベントとして数えません
- [イベント](../reference/event-object.md)
