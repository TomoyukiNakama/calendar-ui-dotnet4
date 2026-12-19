# イベントソース

イベントソースは、期間を受け取って、その期間のイベントを返す関数です。表示する期間が変わるたびにカレンダーが呼び出すので、見えている分だけを読み込めます。イベントがデータベースや Web API にあるときに使います。

## コード

イベントソースはコントロールのエンジンから設定するので、コードは 3 つの UI で同じです。`using System.Collections.Generic;`、`System.Diagnostics`、`System.Threading`、`System.Threading.Tasks` が必要です。

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    // ソース 1: 非同期。データベースや Web API 向け
    new DelegateEventSource(async (info, cancellationToken) =>
    {
        // info.Start 以上、info.End 未満のイベントを読み込む
        IReadOnlyList<EventInput> rows = await LoadMeetingsAsync(info.Start, info.End, cancellationToken);
        return rows;
    }),
    // ソース 2: 同期。期間から計算して作る
    new DelegateEventSource(info => ClosedDays(info.Start, info.End)),
});

// 進み具合とエラーを表示する
engine.Loading += (sender, e) => Debug.WriteLine(e.IsLoading ? "読み込み中..." : "完了");
engine.EventSourceFailed += (sender, e) => Debug.WriteLine("失敗: " + e.Exception.Message);
```

イベントを作る 2 つの関数は、アプリ側で用意するものです。ここでは仮の実装にしています。

```csharp
private static async Task<IReadOnlyList<EventInput>> LoadMeetingsAsync(
    DateTime start, DateTime end, CancellationToken cancellationToken)
{
    await Task.Delay(300, cancellationToken);   // 問い合わせの代わり
    DateTime day = start.AddDays(3);
    return new[]
    {
        new EventInput { Id = "m" + day.ToString("yyyyMMdd"), Title = "会議", Start = day.AddHours(10), End = day.AddHours(11) },
    };
}

private static IEnumerable<EventInput> ClosedDays(DateTime start, DateTime end)
{
    for (DateTime day = start; day < end; day = day.AddDays(1))
    {
        if (day.DayOfWeek != DayOfWeek.Sunday) continue;
        yield return new EventInput
        {
            Id = "closed" + day.ToString("yyyyMMdd"), Start = day, AllDay = true,
            Display = EventDisplay.Background,
        };
    }
}
```

データが変わったあとで読み込み直すには（「再読み込み」ボタンなどから）、次のように書きます。

```csharp
await calendar.Engine.RefetchEventsAsync();
```

## しくみ

- [`EventSources`](../options/events.md#eventsources) がソースの一覧です。コントロールのプロパティにはないので、`Engine.SetOption` か `Engine.SetOptions` で設定します。
- `DelegateEventSource` は、関数を包んでソースにします。非同期の形は `FetchInfo` と `CancellationToken` を受け取って `Task<IEnumerable<EventInput>>` を返し、同期の形は `FetchInfo` を受け取って `IEnumerable<EventInput>` を返します。自分のクラスで `IEventSource`（メソッドは `FetchAsync` の 1 つ）を実装することもできます。
- `FetchInfo.Start` と `FetchInfo.End` が読み込む期間です。`End` は含みません。期間は実際に表示している範囲で、月ビューでは前後の月の日も含む週単位の範囲になります。日時は壁時計時刻（`Kind=Unspecified`）で、タイムゾーンの変換はしません。
- ソースが複数あるときは、全部の結果を合わせて表示します。1 つが例外を投げても、ほかの結果は表示されます。例外は、エンジンの `EventSourceFailed`（ソースと例外）で受け取れます。
- 読み込みが始まると `Loading` が `IsLoading = true` で、全部のソースが終わると `false` で通知されます。今の状態は `Engine.IsLoading` で読めます。
- [`RefetchEventsAsync`](../reference/methods.md) は、今の表示範囲を読み込み直します。

## 補足

- イベントソースが 1 つでもあると、`Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）に渡した一覧は**使われません**。
- [`LazyFetching`](../options/events.md#lazyfetching) は既定で `true` です。新しい表示範囲がすでに読み込んだ範囲に収まっていれば（月ビューから、その月の中の週ビューへ切り替えたときなど）、ソースを呼び直しません。表示範囲が変わるたびに読み込むには `false` にします: `engine.SetOptions(o => o.LazyFetching = false);`
- 読み込みの途中で表示範囲が変わると、古い読み込みの `CancellationToken` がキャンセルされ、その結果は捨てられます。トークンは自分の問い合わせに渡してください。
- 関数は UI スレッドから呼ばれます。時間のかかる処理には `await` を使ってください。同期の形の関数の中で待つと、画面が止まります。
- 読み込むと、カレンダーが持っているイベントは読み込んだ結果に入れ替わります。`AddEvent` で加えた変更やドラッグの結果は、読み込み直すと残りません。`EventDrop` / `EventResize` の中で自分のデータに保存してください（[確認して取り消す](./confirm-and-revert.md)）。

## 関連ページ

- [チュートリアル 6: 必要な分だけ読み込む](../tutorial/06-loading.md)
- [イベントの絞り込みと並び順](./event-filter.md)
- [メソッド](../reference/methods.md)
- [イベントのオプション](../options/events.md)
