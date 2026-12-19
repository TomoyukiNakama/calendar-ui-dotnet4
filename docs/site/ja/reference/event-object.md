# イベント

イベントは、カレンダーに表示する予定です（会議、休日、予約など）。2 つの型で表します。

- **`EventInput`** は、カレンダーに渡すものです。自分で作って、プロパティを設定します。
- **`CalendarEvent`** は、カレンダーから受け取るものです。`GetEvents()` や、`EventClick` などの通知で受け取ります。
  渡したイベントをカレンダーが整えたもので、id は文字列になり、終わりの日時は必ず入っています。

どちらも名前空間 `CalendarUI`（パッケージ `CalendarUI.Core`）にあり、Avalonia・WinForms・WPF で共通です。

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

作った一覧は、コントロールに渡します。プロパティの名前は UI によって違います。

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

## EventInput

`Start` だけが必須です。ほかは省略できます。

| プロパティ | 型 | 省略したとき | 内容 |
|---|---|---|---|
| `Id` | `object` | 自動で付く | イベントを見分ける値です。文字列か数値を渡します（文字列に変換されます）。更新・削除で使うので、自分で付けてください |
| `Title` | `string` | 空文字 | 表示する文字です |
| `Start` | `DateTime?` | （必須） | 始まりの日時です。`Start` のない `EventInput` は無視されます |
| `End` | `DateTime?` | 長さなし（終日なら 1 日） | 終わりの日時です。**この日時は含みません**（9:00〜10:00 のイベントは `End` が 10:00） |
| `AllDay` | `bool?` | 時刻のあるイベント | `true` で終日のイベントになります |
| `Display` | `EventDisplay?` | 普通のイベント | `EventDisplay.Background` で背景イベントになります（下の節） |
| `Color` | `string` | — | `BackgroundColor` の短い書き方です。両方あるときは `BackgroundColor` が使われます |
| `BackgroundColor` | `string` | リソース、オプション、テーマの順で決まる | 背景色です。`"#RRGGBB"` か、`"red"` のような色の名前で書きます |
| `TextColor` | `string` | リソース、オプション、テーマの順で決まる | 文字色です |
| `Editable` | `bool?` | オプション `Editable` に従う | このイベントをドラッグ・リサイズできるかどうかです |
| `StartEditable` | `bool?` | オプション `EventStartEditable`、`Editable` の順に従う | このイベントをドラッグで動かせるかどうかです |
| `DurationEditable` | `bool?` | オプション `EventDurationEditable`、`Editable` の順に従う | このイベントの長さを変えられるかどうかです |
| `ResourceIds` | `IEnumerable<object>` | どのリソースにも属さない | 属するリソース（会議室・担当者など）の id です（v1.4 から）。[リソース](resource-object.md) |
| `LayoutGroup` | `object` | グループなし | タイムラインのビューで、同じ行の同じ値を持つイベントを 1 つのまとまりとして配置します（v1.4 から） |
| `ClassNames` | `IEnumerable<string>` | 空 | イベントに付けておける名前です。組み込みの描画では使いません。自分で描くときの目印に使えます |
| `ExtendedProps` | `IDictionary<string, object>` | 空 | アプリ独自のデータです。カレンダーは中身を見ません |

`EventInput` には、静的メソッド [`FromIso`](#fromiso) が 1 つあります。

## 日時

日時は壁時計時刻です。画面に出したい「年月日・時分」そのもので、カレンダーはタイムゾーンの変換をしません。
`new DateTime(2026, 12, 10, 9, 0, 0)` は、どの PC でも 12 月 10 日の 9:00 に表示されます。

例外が 2 つあり、どちらも PC のローカル時刻に変換されます。

- `Kind=Utc` の `DateTime`（`DateTime.UtcNow` など）
- `FromIso` に渡した、`Z` やオフセットの付いた ISO 形式の文字列（`"2026-12-10T09:00:00Z"`、`"...+09:00"`）

UTC で保存しているデータを、PC のタイムゾーンとは別のタイムゾーンで表示したいときは、渡す前に自分で変換します。

```csharp
DateTime utc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);
TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
DateTime wall = TimeZoneInfo.ConvertTimeFromUtc(utc, tokyo);   // 2026/12/10 9:00

var input = new EventInput { Id = "1", Title = "会議", Start = wall, End = wall.AddHours(1) };
```

カレンダーから受け取る日時は、常に `Kind=Unspecified` です。

## 終日のイベントと時刻のあるイベント

- `AllDay` を省略すると、**時刻のあるイベント**になります。`Start` が 0:00 ちょうどでも同じです。終日にするには
  `AllDay = true` を書きます。
- 終日のイベントでは、`Start` と `End` の日付だけが使われます（時刻は切り捨てられます）。
- `End` は最後の日の**翌日**です。12 月 28 日から 30 日までの 3 日間なら、`End` は 12 月 31 日です。
- 終日のイベントで `End` を省略するか、`Start` と同じ日にすると、1 日のイベントになります。`End` に時刻が付いているときは、
  その日までを含みます。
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

## FromIso

```csharp
public static EventInput FromIso(string start, string end = null, string title = null)
```

ISO 8601 形式の文字列から `EventInput` を作ります。

- `start` と `end` が**どちらも時刻のない日付**（`"2026-12-24"`）なら、終日のイベントになります。
- 時刻が付いていれば（`"2026-12-10T09:00:00"`）、時刻のあるイベントになります。
- `Id` や色などは、返ってきたオブジェクトに設定します。

```csharp
// 日付だけの文字列 → 終日のイベント（12 月 24 日・25 日の 2 日間）
EventInput holiday = EventInput.FromIso("2026-12-24", "2026-12-26", "冬休み");
holiday.Id = "holiday";

// 時刻のある文字列 → 時刻のあるイベント
EventInput meeting = EventInput.FromIso("2026-12-10T09:00:00", "2026-12-10T10:00:00", "会議");
meeting.Id = "meeting";
meeting.Color = "#6C5CE7";
```

オフセットのない文字列は、書いてある時刻のまま使われます。`Z` やオフセットの付いた文字列は、PC のローカル時刻に
変換されます（上の「日時」）。

## 背景イベント

`Display = EventDisplay.Background` にすると、イベントは箱ではなく、その期間のマスを塗る帯として表示されます。
ほかのイベントとの積み重ねの対象にならず、ドラッグもできません。休業日や集中期間などの目印に使えます。

```csharp
var focus = new EventInput
{
    Id = "focus", Title = "集中週間", AllDay = true,
    Start = new DateTime(2026, 12, 14), End = new DateTime(2026, 12, 19),
    Display = EventDisplay.Background,
    Color = "#00B894",
};
```

`EventDisplay` の値は次のとおりです。

| 値 | 内容 |
|---|---|
| `Auto` | 普通のイベント（既定） |
| `Background` | 背景イベント |
| `Ghost`、`Preview`、`Pointer` | ドラッグ中の表示やポインターの目印に、カレンダーが自分で使う値です。`EventInput` には指定しないでください |

タイムラインの月・年のビュー（`timelineMonth` など）には、終日の背景イベントだけが表示されます。

## 色

イベントの色は、次の順に探して最初に見つかったものになります。

1. イベントの `BackgroundColor`（または `Color`）/ `TextColor`
2. イベントが属するリソースの `EventBackgroundColor` / `EventTextColor`（v1.4 から）
3. オプション `EventBackgroundColor`、`EventColor` の順 / `EventTextColor`
4. テーマ

色は `"#RRGGBB"` の形か、色の名前で書きます。色として読み取れない文字列のときは、テーマの色で表示されます。
[イベントの色](../examples/event-colors.md) と [テーマと見た目](../more/theming.md) を見てください。

## ExtendedProps

`ExtendedProps` には、イベントと一緒に持ち回りたい自分のデータ（データベースのキーなど）を入れます。中身はイベントに
コピーされ、通知で受け取るイベントから読めます。

```csharp
var review = new EventInput
{
    Id = "review", Title = "設計レビュー",
    Start = new DateTime(2026, 12, 10, 13, 30, 0), End = new DateTime(2026, 12, 10, 15, 0, 0),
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

これらの例には `using System.Collections.Generic;` と `using System.Diagnostics;` が必要です。

## ドラッグとリサイズの可否

イベントをドラッグできるかどうかは、次の順に見て、最初に値が設定されているもので決まります（リサイズは `Start` を
`Duration` に読み替えます）。

1. イベントの `StartEditable`
2. オプション `EventStartEditable`
3. イベントの `Editable`
4. オプション `Editable`

```csharp
calendar.Editable = true;

// このイベントは、移動もリサイズもできない
calendar.AddEvent(new EventInput
{
    Id = "fixed", Title = "定例会議", Editable = false,
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
});

// このイベントは移動できるが、長さは変えられない
calendar.AddEvent(new EventInput
{
    Id = "lunch", Title = "昼休み", DurationEditable = false,
    Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
});
```

オプション `EventStartEditable` を設定すると、イベントの `Editable` より優先されることに注意してください。イベントごとに
決めたいときは、オプションは `Editable` だけを使うか、イベントの `StartEditable` / `DurationEditable` で指定します。

## ResourceIds

`ResourceIds` には、イベントが属するリソースの id を並べます（v1.4 から）。複数書くと、イベントはそれぞれのリソースに
表示されます。リソースのビューでは、`ResourceIds` のないイベントと、登録されていない id だけを持つイベントは表示されません。
ほかのビューには、いつもどおり表示されます。

```csharp
var allHands = new EventInput
{
    Id = "all-hands", Title = "全体会議",       // 2 つの会議室に出ます
    Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
    ResourceIds = new object[] { "a", "b" },
};
```

## CalendarEvent

`GetEvents()`、`GetEventById()`、通知で受け取るイベントは `CalendarEvent` です。`EventInput` と同じプロパティを持ち、
次の点が違います。

| | `EventInput`（渡す） | `CalendarEvent`（受け取る） |
|---|---|---|
| `Id` | `object`。省略できる | `string`。省略していた場合は `{generated-1}` のような値が入っている |
| `Start` / `End` | `DateTime?` | `DateTime`。`End` は必ず入っている（含まない終わり）。終日のイベントは両方 0 時 |
| `AllDay` | `bool?` | `bool` |
| `Title` | `null` のこともある | `null` にはならない（空文字） |
| `Display` | `EventDisplay?` | `EventDisplay`（普通のイベントは `Auto`） |
| 色 | `Color` と `BackgroundColor` | `BackgroundColor` だけ（`Color` はここに入る） |
| `ResourceIds` | `IEnumerable<object>` | `IReadOnlyList<string>` |
| `LayoutGroup` | `object` | `string` |
| `ClassNames` | `IEnumerable<string>` | `IReadOnlyList<string>` |
| `ExtendedProps` | `IDictionary<string, object>` | `IReadOnlyDictionary<string, object>`（コピー） |
| `Editable`、`StartEditable`、`DurationEditable`、`TextColor` | 同じ | 同じ |

`CalendarEvent` にはメソッドが 2 つあります。

| メソッド | 内容 |
|---|---|
| `ToInput()` | 同じ内容の `EventInput` を返します。書き換えて `UpdateEvent` に渡せます |
| `Intersects(start, end, resourceId = null)` | イベントが `start` 以上 `end` 未満の期間に重なるかどうか。`resourceId` を渡すと、そのリソースに属するかどうかも見ます |

`CalendarEvent` は書き換えられません。イベントを変えるときは、`ToInput()` を使います。

```csharp
CalendarEvent current = calendar.GetEventById("review");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "設計レビュー（変更）";
    input.Start = current.Start.AddHours(1);
    input.End = current.End.AddHours(1);
    calendar.UpdateEvent(input);
}
```

C# 9 以降を使っているプロジェクトでは、`with` 式で書き換えた写しを作り、`calendar.Engine.UpdateEvent(...)` に渡すことも
できます。

## 関連ページ

- [メソッド](methods.md): `AddEvent`、`UpdateEvent`、`RemoveEventById`、`GetEvents`
- [通知](notifications.md): `CalendarEvent` を受け取る場所
- [オプション: イベント](../options/events.md)
- [チュートリアル: イベントを表示する](../tutorial/01-events.md) と [データと同期する](../tutorial/05-data.md)
