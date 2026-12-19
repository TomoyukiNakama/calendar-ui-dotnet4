# リスト

リストのビュー（`listDay`、`listWeek`、`listMonth`、`listYear`）のオプションです。リストは、期間内のイベントを日付の見出しの下に行として並べます。2 つのオプションはどちらも、リストだけが特別に扱う場合、つまり期間にイベントが 1 つもない場合のものです。

例の `calendar` はコントロール、`engine` は `calendar.Engine` です。オプションの設定方法は [オプションの設定方法](index.md) を見てください。

| オプション | 既定値 | 説明 |
|---|---|---|
| [`NoEventsContent`](#noeventscontent) | `null`（内蔵の文言） | イベントがないリストに表示する文字 |
| [`NoEventsClick`](#noeventsclick) | `null` | 「予定はありません」の文字がクリックされたときの処理 |

リストの日付見出しの書式は [`ListDayFormat`](locale-formats.md#listdayformat)（左側）と [`ListDaySideFormat`](locale-formats.md#listdaysideformat)（右側）、行の時刻の書式は [`EventTimeFormat`](locale-formats.md#eventtimeformat) で決まります。例の [リスト ビュー](../examples/list-view.md) も見てください。

## NoEventsContent

表示している期間にイベントが 1 つもないときに、リストに表示する文字です。

- **型**: `string`
- **既定値**: `null`（内蔵の文言。「No events」、[`Culture`](locale-formats.md#culture) の言語が日本語なら「予定はありません」）
- **コントロールのプロパティ**: Avalonia `NoEventsContent`、WinForms `NoEventsContent`、WPF `NoEventsContent`（空文字は内蔵の文言）。v1.1 から
- **EventCalendar（JavaScript）での名前**: `noEventsContent`

文字は、ビューの中央に表示されます。

```csharp
calendar.NoEventsContent = "この期間の予定はありません";
```

```csharp
engine.SetOption(CalendarOptionKeys.NoEventsContent, "この期間の予定はありません");
engine.SetOption(CalendarOptionKeys.NoEventsClick,
    view => Debug.WriteLine(view.Title + " には予定がありません"));
```

`Debug` には `using System.Diagnostics;` が必要です。

## NoEventsClick

利用者が [`NoEventsContent`](#noeventscontent) の文字をクリックしたときに呼ばれる関数です。

- **型**: `Action<CalendarView>`
- **既定値**: `null`（クリックしても何も起きません）
- **コントロールのプロパティ**: なし。`Engine.SetOption` で設定します
- **EventCalendar（JavaScript）での名前**: `noEventsClick`

引数は今のビューです（[ビュー](../reference/view-object.md)）。`Title` と、期間を表す `CurrentStart` / `CurrentEnd` を使えば、「この期間の最初の予定を作る」といった操作を用意できます。

ほかのクリックと違い、これはコントロールの通知ではなくオプションです。[`NoEventsContent`](#noeventscontent) の例で、2 つのオプションを一緒に設定しています。
