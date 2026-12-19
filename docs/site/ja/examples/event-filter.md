# イベントの絞り込みと並び順

イベントをカレンダーから取り除かずに一部だけを隠す方法と、イベントを配置する順序を変える方法を示します。絞り込みはチームの切り替えや検索に、並び順は重要なイベントを前に出したいときに使います。

## コード

`ExtendedProps` に自分のデータを持たせたイベントを用意します。ここは 3 つの UI で同じです。`using System.Collections.Generic;` が必要です。

```csharp
var events = new[]
{
    new EventInput
    {
        Id = "1", Title = "営業会議",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "sales" },
    },
    new EventInput
    {
        Id = "2", Title = "スプリント計画",
        Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "dev" },
    },
    new EventInput
    {
        Id = "3", Title = "リリース",
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "dev", ["important"] = true },
    },
};
calendar.GotoDate(new DateTime(2026, 12, 10));
```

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

絞り込みと並び順を設定します。どちらのオプションもエンジンから設定するので、ここも 3 つの UI で同じです。

```csharp
// 1 つのチームのイベントだけを表示する。null なら全チーム
void ShowTeam(string team)
{
    calendar.Engine.SetOptions(o => o.EventFilter = info =>
    {
        object value;
        return team == null
            || (info.Event.ExtendedProps.TryGetValue("team", out value) && Equals(value, team));
    });
}

bool IsImportant(CalendarEvent ev) => ev.ExtendedProps.ContainsKey("important");

// 重要なイベントを先に、その中では始まりの早い順に
calendar.Engine.SetOptions(o => o.EventOrder = (a, b) =>
{
    int byImportance = IsImportant(b).CompareTo(IsImportant(a));
    return byImportance != 0 ? byImportance : a.Start.CompareTo(b.Start);
});

ShowTeam("dev");
```

「スプリント計画」と「リリース」だけが表示され、日のマスでは「リリース」が先に並びます。利用者が別のチームを選んだときなどに、`ShowTeam("sales")` や `ShowTeam(null)` を呼びます。

## しくみ

- [`EventFilter`](../options/events.md#eventfilter) は、イベントごとに呼ばれる関数です。`false` を返したイベントは表示されません。引数（`EventFilterInfo`）には、`Event`（そのイベント）、`View`（今のビュー）、`Events`（カレンダーの全イベント）、`Index`（その一覧の中での位置）があります。
- [`EventOrder`](../options/events.md#eventorder) は `Comparison<CalendarEvent>` です。イベントはこの順に配置されるので、先に来るイベントが日のマスの上の段に入ります。設定しないときは、始まりの早い順で、始まりが同じなら終日イベントが先です。
- どちらもコントロールのプロパティにはありません。`Engine.SetOptions` か `Engine.SetOption` で設定します。
- [`EventInput`](../reference/event-object.md) の `ExtendedProps` には、自分のデータを入れられます。中身はイベントにコピーされ、カレンダーは中を見ません。

## 補足

- 絞り込みは表示だけに効きます。`GetEvents()` は、絞り込む前の全イベントを返します。絞り込みを通ったイベントは、`calendar.Engine.FilteredEvents` で並び順どおりに取得できます。
- 関数の外の条件が変わったことは、カレンダーには分かりません。条件（検索語やチーム）が変わったときは、`ShowTeam` のようにオプションを設定し直します。
- 独自の並び順は、既定の並び順をまるごと置き換えます。時刻に関係なく配置したいのでなければ、例のように最後の条件を始まりの時刻にしてください。
- 絞り込みや並び順をやめるには、オプションに `null` を設定します。
- どのリソースにも属さないイベントを隠すのは、別のオプション [`FilterEventsWithResources`](../options/resources.md#filtereventswithresources) です（[リソースの絞り込み](./filter-resources.md)）。

## 関連ページ

- [イベントソース](./event-sources.md)
- [イベントの表示を変える](./custom-event-content.md)
- [イベントのオプション](../options/events.md)
- [イベント](../reference/event-object.md)
