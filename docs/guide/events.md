# イベント（予定）

カレンダーに表示する予定を「イベント」と呼びます。イベントは `EventInput` で作り、コントロールに渡します。
このページでは、イベントの作り方、渡し方、追加・更新・削除、データを後から読み込む方法（イベントソース）、日時の扱いを説明します。

このページの型は名前空間 `CalendarUI`（パッケージ `CalendarUI.Core`）にあります。コードの先頭に `using CalendarUI;` を書いてください。

## 最小の例

```csharp
using System;
using CalendarUI;

var events = new[]
{
    // 時刻のあるイベント: 12 月 10 日 9:00〜10:00
    new EventInput
    {
        Id = "1", Title = "会議",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
    // 終日のイベント: 12 月 24 日
    new EventInput { Id = "2", Title = "休日", Start = new DateTime(2026, 12, 24), AllDay = true },
};
```

作った一覧を、コントロールのプロパティに代入します。プロパティの名前は UI によって違います。

**Avalonia**

```csharp
calendar.Events = events;
```

**WinForms**

```csharp
calendar.CalendarEvents = events;   // WinForms には Control.Events が元からあるため、名前が違います
```

**WPF**

```csharp
calendar.Events = events;
```

`calendar` は、Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl` です。
以降の例で `calendar.` と書いてあるメソッドや通知は、特に断りがなければ 3 つの UI で同じ名前です。

## EventInput のプロパティ

`Start` だけが必須です。ほかは省略できます。

| プロパティ | 型 | 省略したとき | 説明 |
|---|---|---|---|
| `Id` | `object` | 自動で付く | イベントを見分ける値です。文字列か数値を渡します（内部では文字列になります）。更新・削除で使うので、自分で付けてください |
| `Title` | `string` | 空文字 | 表示する文字です |
| `Start` | `DateTime?` | （必須） | 始まりの日時です。`Start` のない `EventInput` は無視されます |
| `End` | `DateTime?` | 長さなし（終日なら 1 日） | 終わりの日時です。**この時刻は含みません**（9:00〜10:00 のイベントは `End` が 10:00） |
| `AllDay` | `bool?` | 時刻のあるイベント | `true` で終日イベントになります |
| `Display` | `EventDisplay?` | 普通のイベント | `EventDisplay.Background` で背景イベントになります |
| `Color` | `string` | — | `BackgroundColor` の短い書き方です。両方あるときは `BackgroundColor` が使われます |
| `BackgroundColor` | `string` | リソース、オプション、テーマの順で決まる | 背景色です。`"#RRGGBB"` か色の名前（`"red"`）で書きます |
| `TextColor` | `string` | リソース、オプション、テーマの順で決まる | 文字色です |
| `Editable` | `bool?` | オプション `Editable` に従う | このイベントをドラッグ・リサイズできるかどうかです |
| `StartEditable` | `bool?` | オプション `EventStartEditable`、`Editable` の順に従う | このイベントをドラッグで動かせるかどうかです |
| `DurationEditable` | `bool?` | オプション `EventDurationEditable`、`Editable` の順に従う | このイベントの長さを変えられるかどうかです |
| `ResourceIds` | `IEnumerable<object>` | どのリソースにも属さない | 属するリソース（会議室・担当者など）の `Id` です。[リソース](resources.md) を見てください（v1.4 から） |
| `LayoutGroup` | `object` | グループなし | タイムライン ビューで、同じ値を持つ同じ行のイベントを 1 つのまとまりとして配置します（v1.4 から） |
| `ClassNames` | `IEnumerable<string>` | 空 | イベントに付けておける名前の一覧です。組み込みの描画では使いません。自分で描くときの目印に使えます |
| `ExtendedProps` | `IDictionary<string, object>` | 空 | アプリ独自のデータです。カレンダーは中身を見ません |

ドラッグ・リサイズに関するプロパティの詳しい説明は [操作](interaction.md) にあります。

### 終日イベントと時刻のあるイベント

- `AllDay` を省略すると、**時刻のあるイベント**になります。`Start` が 0:00 ちょうどでも終日にはなりません。終日にするには `AllDay = true` を書きます。
- 終日イベントの `Start` と `End` は、日付だけが使われます（時刻は切り捨てられます）。
- `End` は最後の日の**翌日**を書きます。12 月 28 日から 30 日までの 3 日間なら、`End` は 12 月 31 日です。
- 終日イベントで `End` を省略するか、`Start` と同じ日にすると、1 日のイベントになります。`End` に時刻が付いているときは、その日までを含みます。
- 時刻のあるイベントで `End` を省略すると、長さのないイベントになります。時間グリッドでは 1 枠分の高さで表示されます。

```csharp
var events = new[]
{
    // 12 月 24 日だけ（End を省くと 1 日）
    new EventInput { Id = "a", Title = "休日", Start = new DateTime(2026, 12, 24), AllDay = true },
    // 12 月 28 日から 30 日までの 3 日間（End は最後の日の翌日）
    new EventInput
    {
        Id = "b", Title = "出張", AllDay = true,
        Start = new DateTime(2026, 12, 28), End = new DateTime(2026, 12, 31),
    },
    // 22:00 から翌日 2:00 まで（日をまたぐ、時刻のあるイベント）
    new EventInput
    {
        Id = "c", Title = "リリース作業",
        Start = new DateTime(2026, 12, 10, 22, 0, 0), End = new DateTime(2026, 12, 11, 2, 0, 0),
    },
};
```

### 文字列から作る（EventInput.FromIso）

`EventInput.FromIso(start, end, title)` は、ISO 8601 形式の文字列から `EventInput` を作ります。
`end` と `title` は省略できます。

- `start` と `end` が**どちらも日付だけ**（`"2026-12-24"`）なら、終日イベントになります。
- 時刻が付いていれば（`"2026-12-10T09:00:00"`）、時刻のあるイベントになります。
- `Id` や色は、返ってきた `EventInput` に後から設定します。

```csharp
// 日付だけの文字列 → 終日イベント（12 月 24 日〜25 日の 2 日間）
EventInput holiday = EventInput.FromIso("2026-12-24", "2026-12-26", "冬休み");
holiday.Id = "holiday";

// 時刻のある文字列 → 時刻のあるイベント
EventInput meeting = EventInput.FromIso("2026-12-10T09:00:00", "2026-12-10T10:00:00", "会議");
meeting.Id = "meeting";
meeting.Color = "#6C5CE7";
```

`"2026-12-10T09:00:00Z"` や `"...+09:00"` のようにオフセットが付いた文字列の扱いは、下の「日時の扱い（壁時計時刻）」を見てください。

### 背景イベント

`Display = EventDisplay.Background` にすると、イベントは枠ではなく、その期間のセルを塗る帯として表示されます。
ほかのイベントと重なっても、積み重ねの対象になりません。休業日や集中期間などの目印に使えます。

```csharp
var focus = new EventInput
{
    Id = "focus", Title = "集中週間", AllDay = true,
    Start = new DateTime(2026, 12, 14), End = new DateTime(2026, 12, 19),
    Display = EventDisplay.Background,
    Color = "#00B894",
};
```

- `EventDisplay` のほかの値（`Ghost`、`Preview`、`Pointer`）は、ドラッグ中の表示などにカレンダーが内部で使うものです。`EventInput` には指定しないでください。
- タイムラインの月・年表示（`timelineMonth` など）には、終日の背景イベントだけが表示されます。

### 色

イベントごとの色は `BackgroundColor`（または `Color`）と `TextColor` に、`"#RRGGBB"` 形式か色の名前で書きます。

色は次の順で決まります。上にあるものが優先されます。

1. イベントの `BackgroundColor`（なければ `Color`） / `TextColor`
2. イベントが属するリソースの `EventBackgroundColor` / `EventTextColor`（v1.4 から）
3. オプション `EventBackgroundColor`（なければ `EventColor`） / `EventTextColor`
4. テーマの色

全体の色やテーマの変え方は [見た目のカスタマイズ](appearance.md) を見てください。

### アプリ独自のデータ（ExtendedProps）

`ExtendedProps` には、イベントと一緒に持ち回りたいデータ（データベースのキーなど）を入れられます。
中身はイベントにコピーされ、クリックなどの通知で受け取るイベントから読めます。

```csharp
var review = new EventInput
{
    Id = "review", Title = "設計レビュー",
    Start = new DateTime(2026, 12, 10, 13, 30, 0), End = new DateTime(2026, 12, 10, 15, 0, 0),
    BackgroundColor = "#FDCB6E",   // 背景色（Color と書いても同じ）
    TextColor = "#2D3436",         // 文字色
    ExtendedProps = new Dictionary<string, object>
    {
        ["room"] = "会議室 A",
        ["customerId"] = 1024,
    },
};
```

```csharp
calendar.EventClick += (sender, e) =>
{
    if (e.Event.ExtendedProps.TryGetValue("room", out var room))
    {
        Debug.WriteLine(e.Event.Title + ": " + room);
    }
};
```

上の例は `using System.Collections.Generic;` と `using System.Diagnostics;` が必要です。

## コントロールにイベントを渡す

イベントの一覧は、`Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）に代入します。渡す一覧の種類で動きが変わります。

### 配列や List を渡す

代入した時点の内容が表示されます。**代入した後で一覧に追加・削除しても、表示は変わりません。**
内容を変えたいときは、新しい一覧を代入し直します。

### ObservableCollection を渡す

`ObservableCollection<EventInput>` を渡すと、コレクションへの追加・削除・置き換えが、そのまま表示に反映されます。

**Avalonia**

```csharp
var events = new ObservableCollection<EventInput>();
calendar.Events = events;

// 追加・削除・置き換えは、そのまま表示に反映される
events.Add(new EventInput
{
    Id = "1", Title = "会議",
    Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
});
events[0] = new EventInput
{
    Id = "1", Title = "会議（変更）",
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
};
events.RemoveAt(0);
```

**WinForms**

```csharp
var events = new ObservableCollection<EventInput>();
calendar.CalendarEvents = events;
// 以降は Avalonia の例と同じ
```

**WPF**

```csharp
var events = new ObservableCollection<EventInput>();
calendar.Events = events;
// 以降は Avalonia の例と同じ
```

`ObservableCollection<T>` は `using System.Collections.ObjectModel;` にあります。

注意する点が 3 つあります。

- **`EventInput` のプロパティを書き換えただけでは、表示は変わりません。** `events[0].Title = "..."` ではなく、上の例のように要素を新しい `EventInput` に置き換えてください。
- コレクションが変わるたびに、カレンダーは全部のイベントをコレクションから作り直します。`Id` を省略したイベントは、そのたびに自動の `Id` が変わります。`Id` は自分で付けてください。
- ドラッグやリサイズでイベントが動いても、**渡したコレクションの中身は書き換わりません**。下の「ドラッグの結果を自分のデータに反映する」を見てください。

Avalonia と WPF では、`Events` に XAML のバインディングを書くこともできます（`Events="{Binding Events}"`）。

## 追加・更新・削除

一覧を渡し直す代わりに、メソッドで 1 件ずつ変えることもできます。メソッドはコントロールにあり、3 つの UI で同じ名前です。

| メソッド | 動作 |
|---|---|
| `AddEvent(EventInput)` | イベントを 1 件追加します。追加されたイベント（`CalendarEvent`）を返します。`Start` がないときは追加せずに `null` を返します |
| `UpdateEvent(EventInput)` | `Id` が同じイベントを、渡した内容で**まるごと置き換えます**。置き換えた後のイベントを返します。同じ `Id` のイベントがないときは `null` を返します |
| `RemoveEventById(string)` | その `Id` のイベントを削除します。なければ何もしません |
| `GetEvents()` | カレンダーが持っている全イベントの一覧（コピー）を返します |
| `GetEventById(string)` | その `Id` のイベントを返します。なければ `null` です |

```csharp
// 追加: 正規化されたイベントが返る（Start がないと null）
CalendarEvent added = calendar.AddEvent(new EventInput
{
    Id = "42", Title = "面談",
    Start = new DateTime(2026, 12, 11, 15, 0, 0), End = new DateTime(2026, 12, 11, 16, 0, 0),
});

// 更新: 今の内容を EventInput に戻し、変えたいところだけ書き換えて渡す
CalendarEvent current = calendar.GetEventById("42");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "面談（延長）";
    input.End = current.End.AddMinutes(30);
    calendar.UpdateEvent(input);
}

// 一覧
foreach (CalendarEvent ev in calendar.GetEvents())
{
    Debug.WriteLine(ev.Id + ": " + ev.Title + " " + ev.Start + " - " + ev.End);
}

// 削除
calendar.RemoveEventById("42");
```

- `UpdateEvent` は差分の更新ではありません。渡した `EventInput` に書いていないプロパティは、省略したときの値に戻ります。
  一部だけ変えたいときは、上の例のように `ToInput()` で今の内容を取り出してから書き換えます。
- `GetEvents()` は、絞り込み（`EventFilter`）の前の全イベントを、追加された順で返します。
- 同じメソッドは `calendar.Engine` にもあります。`Engine` には、`CalendarEvent` をそのまま受け取る `UpdateEvent(CalendarEvent)` もあります。

### メソッドと一覧のどちらを使うか

`AddEvent` / `UpdateEvent` / `RemoveEventById` は、カレンダーが内部に持っているイベントを変えます。`Events` / `CalendarEvents` に渡した一覧は変えません。
そして、**一覧を代入し直したとき、または渡した `ObservableCollection` が変わったとき、カレンダーはその一覧から全イベントを作り直します。**
このとき、メソッドで加えた変更は消えます。

そのため、どちらか一方に決めて使ってください。

- **自分の一覧を正とする**: `ObservableCollection<EventInput>` を渡し、変更はすべてコレクションに対して行います。
- **カレンダーを正とする**: 最初の一覧を渡した後は、メソッドだけで変更します。保存するときは `GetEvents()` で取り出します。

## CalendarEvent（受け取るイベント）

`GetEvents()` や通知（`EventClick` など）で受け取るイベントは `CalendarEvent` です。`EventInput` を整えたもので、次の点が違います。

| | `EventInput`（渡す） | `CalendarEvent`（受け取る） |
|---|---|---|
| `Id` | `object`。省略できる | `string`。省略していた場合は `{generated-1}` のような値が入っている |
| `Start` / `End` | `DateTime?` | `DateTime`。`End` は必ず入っている（含まない終わり）。終日イベントは両方 0:00 |
| `AllDay` | `bool?` | `bool` |
| `Title` | `null` のこともある | `null` にはならない（空文字） |
| 色 | `Color` と `BackgroundColor` | `BackgroundColor` だけ（`Color` はここに入る） |
| `ResourceIds` | `IEnumerable<object>` | `IReadOnlyList<string>` |
| `ExtendedProps` | `IDictionary<string, object>` | `IReadOnlyDictionary<string, object>`（コピー） |

- `CalendarEvent` は書き換えられません。変更するときは `ToInput()` で `EventInput` に戻し、書き換えて `UpdateEvent` に渡します。
- C# 9 以降を使っているプロジェクトでは、`with` 式で写しを作り `calendar.Engine.UpdateEvent(ev with { Title = "..." })` と書くこともできます。
  .NET Framework 4.8 のプロジェクトの既定は C# 7.3 なので、既定のままなら `ToInput()` を使ってください。
- `Intersects(start, end)` で、イベントがその期間（`start` 以上 `end` 未満）に重なるかどうかを調べられます。

### ドラッグの結果を自分のデータに反映する

利用者がイベントをドラッグ・リサイズすると（[操作](interaction.md)）、カレンダーが持っているイベントが変わり、`EventDrop` / `EventResize` が通知されます。
渡した一覧は変わらないので、自分のデータへの反映はこの通知の中で行います。`ObservableCollection` を正とする場合の例です。

**Avalonia**

```csharp
private readonly ObservableCollection<EventInput> _events = new ObservableCollection<EventInput>();

public void WriteBack(EventCalendar calendar)
{
    calendar.Events = _events;
    calendar.Editable = true;
    calendar.EventDrop += (sender, e) => Replace(e.Event);
    calendar.EventResize += (sender, e) => Replace(e.Event);
}

private void Replace(CalendarEvent changed)
{
    for (var i = 0; i < _events.Count; i++)
    {
        if (Convert.ToString(_events[i].Id) == changed.Id)
        {
            _events[i] = changed.ToInput();
            return;
        }
    }
}
```

**WinForms**

`EventCalendar` を `EventCalendarControl` に、`calendar.Events` を `calendar.CalendarEvents` に変えます。ほかは同じです。

**WPF**

Avalonia の例と同じです。

## 後から読み込む（イベントソース）

表示している期間の分だけをデータベースや Web API から読み込みたいときは、イベントソースを使います。
イベントソースは「期間を受け取って、その期間のイベントを返す」処理です。カレンダーは、表示する期間が変わると自動で呼び出します。

イベントソースはオプション `EventSources` に設定します。コントロールのプロパティにはないので、`calendar.Engine` から設定します（3 つの UI で同じです）。

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using CalendarUI;

CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    new DelegateEventSource(async (info, cancellationToken) =>
    {
        // info.Start 以上、info.End 未満の範囲を読み込む
        IReadOnlyList<EventInput> rows = await LoadEventsAsync(info.Start, info.End, cancellationToken);
        return rows;
    }),
});

// 読み込み中の表示
engine.Loading += (sender, e) => Debug.WriteLine(e.IsLoading ? "読み込み中..." : "完了");

// 読み込みの失敗
engine.EventSourceFailed += (sender, e) => Debug.WriteLine("読み込みに失敗: " + e.Exception.Message);
```

`LoadEventsAsync` は、アプリ側で用意する読み込み処理です（`Task<IReadOnlyList<EventInput>>` を返すメソッドを想定しています）。

### イベントソースの作り方

- **`DelegateEventSource`**: 関数を渡して作ります。上の例の非同期の形（`FetchInfo` と `CancellationToken` を受け取り `Task<IEnumerable<EventInput>>` を返す）と、
  同期の形（`FetchInfo` を受け取り `IEnumerable<EventInput>` を返す）があります。

  ```csharp
  engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
  {
      new DelegateEventSource(info => new[]
      {
          new EventInput { Id = "first", Title = "表示範囲の最初の日", Start = info.Start, AllDay = true },
      }),
  });
  ```

- **`IEventSource` を実装する**: メソッドは `FetchAsync` の 1 つだけです。

  ```csharp
  public sealed class MyEventSource : IEventSource
  {
      public async Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken)
      {
          IReadOnlyList<EventInput> rows = await LoadEventsAsync(info.Start, info.End, cancellationToken);
          return rows;
      }
  }
  ```

受け取る `FetchInfo` の内容です。

| プロパティ | 内容 |
|---|---|
| `Start` | 読み込む期間の始まり（表示している範囲の最初の日） |
| `End` | 読み込む期間の終わり。この日時は含みません |
| `StartStr` / `EndStr` | `Start` / `End` を `"2026-11-29T00:00:00"` の形にした文字列（オフセットなし） |
| `TimeZone` | 常に `"local"` です |

### 動きの決まり

- `EventSources` が 1 つでもあると、`Events` / `CalendarEvents` に渡した一覧は**使われません**。
- 最初の読み込みは、コントロールが画面に表示されたときに始まります。
- 読み込む期間は、実際に表示している範囲です。月表示では、前後の月の日も含む週単位の範囲になります。
- 既定（`LazyFetching` が `true`）では、新しい表示範囲がすでに読み込んだ範囲に収まっていれば、読み込み直しません
  （月表示で読み込んだ後に、その月の中の週表示へ切り替えた場合など）。`LazyFetching` を `false` にすると、
  表示範囲が変わるたびに読み込みます（範囲が同じなら、ほかのオプションを変えても読み込み直しません）。
  `EventSources` に新しい一覧を設定したときも読み込みます。
- 読み込みの途中で表示範囲が変わると、古い読み込みの `CancellationToken` がキャンセルされ、その結果は捨てられます。
- 複数のイベントソースがあるときは、全部の結果を合わせて表示します。1 つが例外を投げても、ほかの結果は表示されます。
  例外は `Engine.EventSourceFailed` で受け取れます（`Source` と `Exception`）。
- 読み込みが始まると `Engine.Loading` が `IsLoading = true` で、全部終わると `false` で通知されます。今の状態は `Engine.IsLoading` で読めます。
- 関数は UI スレッドから呼ばれます。時間のかかる処理は `await` を使って非同期にしてください（同期の形の関数の中で待つと、画面が止まります）。
  結果の反映は UI スレッドで行われます。
- 読み込み直すと、カレンダーが持っているイベントは読み込んだ結果に入れ替わります。`AddEvent` などで加えた変更や、
  ドラッグの結果は残りません。変更は、通知の中で自分のデータに保存してください。

### 読み込み直す

データが変わったときなどに、今の表示範囲を読み込み直すには `RefetchEventsAsync` を呼びます。

```csharp
await calendar.Engine.RefetchEventsAsync();
```

## 絞り込みと並び順

渡したイベントの一部だけを表示したいときは `EventFilter`、並び順を変えたいときは `EventOrder` を設定します。
どちらもコントロールのプロパティにはないので、`calendar.Engine` から設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    // タイトルが空のイベントを隠す
    o.EventFilter = info => info.Event.Title.Length > 0;
    // タイトル順に並べる
    o.EventOrder = (a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCulture);
});
```

- `EventFilter` の関数は、イベントごとに呼ばれます。`false` を返したイベントは表示されません。引数の `Event` がそのイベント、`View` が今のビューです。
- `EventOrder` を設定しないときは、始まりの早い順で、始まりが同じなら終日イベントが先です。
- 関数の外の条件（検索語など）が変わったときは、同じオプションをもう一度設定すると表示が更新されます。

## 日時の扱い（壁時計時刻）

CalendarUI は、日時を **壁時計時刻** として扱います。壁の時計に見えている「年月日・時分秒」そのもので、タイムゾーンを持ちません。
`new DateTime(2026, 12, 10, 9, 0, 0)` を渡せば、どの PC でも 12 月 10 日の 9:00 に表示されます。

- 渡す `DateTime` は、`Kind` が `Unspecified`（`new DateTime(...)` で作ったもの）か `Local` のものにしてください。年月日・時分秒がそのまま使われます。
- カレンダーから受け取る日時（`CalendarEvent.Start`、クリックした日時、表示範囲など）は、すべて `Kind=Unspecified` です。
- タイムゾーンを指定するオプションはありません。夏時間の切り替えも考慮しません（1 日は常に 24 時間として配置されます）。

ただし、次の 2 つの場合だけは、**PC のローカル時刻に変換されます**。

| 渡したもの | 扱い |
|---|---|
| `Kind=Utc` の `DateTime`（`DateTime.UtcNow` など） | PC のタイムゾーンのローカル時刻に変換してから使います |
| オフセット付きの ISO 文字列を `EventInput.FromIso` に渡す（`"...T09:00:00Z"`、`"...+09:00"`、`"...+0900"`） | その瞬間を、PC のタイムゾーンのローカル時刻に変換して使います |

オフセットのない文字列（`"2026-12-10T09:00:00"`）は、書いてある時刻のまま使われます。

PC のタイムゾーンとは別のタイムゾーンで表示したいとき、または UTC で保存しているデータを決まったタイムゾーンで表示したいときは、
渡す前に自分で変換してください。

```csharp
DateTime utc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);

// 表示したいタイムゾーンの時刻に自分で直してから渡す
DateTime wall = TimeZoneInfo.ConvertTimeFromUtc(utc, tokyo);
var ev = new EventInput { Id = "utc", Title = "定例", Start = wall, End = wall.AddHours(1) };
```

`tokyo` は `TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time")` などで取得した `TimeZoneInfo` です。
`ConvertTimeFromUtc` の結果は `Kind` が `Utc` ではなくなるので、そのまま渡せます。

「今日」と「現在時刻」（今日の強調、現在時刻の線）には、PC のローカル時刻が使われます。

## 関連ページ

- [オプション](options.md): `Events`、`EventSources`、`LazyFetching`、`EventFilter`、`EventOrder`、色のオプションの一覧
- [操作](interaction.md): クリック、ドラッグ、リサイズ、`Revert()`
- [リソース](resources.md): `ResourceIds` と、リソースごとの表示
- [見た目のカスタマイズ](appearance.md): 色、イベントの文字（`EventContent`）、自分で描く（`CustomDrawEvent`）
- [UI による違い](ui-differences.md): `Events` と `CalendarEvents` など、名前の違いの一覧
