# リソース（会議室・担当者など）

**このページの機能はすべて v1.4 から使えます。**

リソースは、予定が属する「もの」や「人」です（会議室、担当者、設備、車両など）。リソースを登録すると、時間グリッドを
リソースごとの列に、タイムラインをリソースごとの行に分けて表示できます。イベントをドラッグして、別のリソースへ移すこともできます。

日時はすべて壁時計時刻（`DateTime`、`Kind=Unspecified`）で、タイムゾーンの変換はしません。

## 最小の例

1. リソースをコントロールの `CalendarResources` に渡します。
2. イベントの `ResourceIds` に、属するリソースの `Id` を書きます。
3. ビューをリソースのビュー（ここでは `resourceTimeGridDay`）にします。

**Avalonia・WPF**

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "会議室 B" },
};
calendar.Events = new[]
{
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

**WinForms**

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "会議室 B" },
};
calendar.CalendarEvents = new[]      // WinForms では CalendarEvents
{
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

`ResourceInput`・`EventInput`・`BuiltInViews` は名前空間 `CalendarUI` にあります。2026 年 12 月 10 日の表示に「会議室 A」
「会議室 B」の 2 列が並び、「設計レビュー」が会議室 A の列に出ます。

### なぜ `Resources` ではなく `CalendarResources` なのか

Avalonia と WPF のコントロールには、スタイルやブラシを入れておく `Resources` プロパティ（リソース ディクショナリ）が元からあります。
名前がぶつかるので、カレンダーのリソースは `CalendarResources` という名前にしています。WinForms 版も、ほかの 2 つに合わせて
同じ名前です（イベントの `CalendarEvents` と同じ考え方です）。

`Engine` の側では名前がぶつからないので、オプションの名前は `Resources` です（`calendar.Engine.Resources` は、登録されている
リソースの一覧を返します）。

## リソースを用意する（ResourceInput）

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput
    {
        Id = "main", Title = "本館", EventBackgroundColor = "#636E72",
        Children = new[]
        {
            new ResourceInput { Id = "a", Title = "会議室 A", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "b", Title = "会議室 B", EventBackgroundColor = "#00B894", EventTextColor = "#000000" },
        },
    },
    new ResourceInput
    {
        Id = "c", Title = "会議室 C",
        ExtendedProps = new Dictionary<string, object> { ["capacity"] = 12 },
    },
};
```

| プロパティ | 型 | 内容 |
|---|---|---|
| `Id` | `object` | リソースを見分ける値。文字列か数値で指定し、内部では文字列として扱われます（`2` と `"2"` は同じ）。イベントの `ResourceIds` にこの値を書きます |
| `Title` | `string` | 見出しに表示する名前 |
| `EventBackgroundColor` | `string` | このリソースのイベントのうち、自分の色を持たないものの背景色（`"#RRGGBB"` か色の名前） |
| `EventTextColor` | `string` | 同じく文字色 |
| `Children` | `IEnumerable<ResourceInput>` | 子のリソース（入れ子）。何段でも入れられます |
| `Expanded` | `bool?` | リソース タイムラインで、子を最初から開いておくか。`null`（既定）なら `ResourcesInitiallyExpanded` に従います |
| `ExtendedProps` | `IDictionary<string, object>` | 自分のデータ（定員など）。カレンダーは中身を見ません |

- `Id` は必ず指定してください。イベントとリソースを結び付けるのはこの値です。
- 一覧は、渡した順に表示されます。子は親のすぐ後に並びます。
- `CalendarResources` に `ObservableCollection<ResourceInput>` を渡すと、コレクションへの追加・削除が表示に反映されます。
  すでに渡した `ResourceInput` のプロパティを書き換えるだけでは反映されません。変えるときは、新しい一覧を `CalendarResources` に
  入れ直すか、コレクションの要素を入れ替えてください。
- Avalonia と WPF では、`CalendarResources` をバインドすることもできます。

通知の引数などで受け取るリソースは、`ResourceInput` ではなく `CalendarResource` です。上の値（`Id` は文字列）に加えて、
入れ子の位置を表す `Level`（一番上が 0）、`Parent`（親。一番上は `null`）、`Children`（子の一覧）を持っています。

## イベントをリソースに割り当てる（ResourceIds）

`EventInput.ResourceIds` に、属するリソースの `Id` を並べます。複数書くと、そのイベントはそれぞれのリソースに表示されます。

```csharp
var events = new[]
{
    new EventInput
    {
        Id = "review", Title = "設計レビュー",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    new EventInput
    {
        Id = "all-hands", Title = "全体会議",       // 2 つの会議室に出ます
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ResourceIds = new object[] { "a", "b" },
    },
};
```

- リソースのビューでは、列・行のリソースが `ResourceIds` に入っているイベントだけが、その列・行に表示されます。
- `ResourceIds` が空のイベントと、登録されていない `Id` だけを持つイベントは、リソースのビューには表示されません
  （月表示などの普通のビューには表示されます）。
- 親のリソースに割り当てたイベントは、親の列・行にだけ表示されます。子には表示されません。

## リソースのビュー

| ビュー名 | `BuiltInViews` の定数 | 表示 |
|---|---|---|
| `resourceTimeGridDay` | `ResourceTimeGridDay` | 1 日の時間グリッド。リソースごとに 1 列 |
| `resourceTimeGridWeek` | `ResourceTimeGridWeek` | 1 週間の時間グリッド。リソースごとに 7 日分の列（`DatesAboveResources` で日付ごとにリソースの列） |
| `resourceTimelineDay` | `ResourceTimelineDay` | 1 日のタイムライン（時間が横軸）。リソースごとに 1 行 |
| `resourceTimelineWeek` | `ResourceTimelineWeek` | 1 週間のタイムライン。リソースごとに 1 行 |
| `resourceTimelineMonth` | `ResourceTimelineMonth` | 1 か月のタイムライン（1 日が 1 列）。リソースごとに 1 行 |
| `resourceTimelineYear` | `ResourceTimelineYear` | 1 年のタイムライン（1 日が 1 列）。リソースごとに 1 行 |

- 時間グリッド（`resourceTimeGrid…`）では、入れ子のリソースも親・子の区別なく、すべてが列になります。
- タイムライン（`resourceTimeline…`）では、左側にリソース名の欄が付きます。子は字下げされ、親の行のボタンで開閉できます
  （「リソース タイムラインの開閉」）。
- 時間の刻みや表示する時間帯などの設定は、リソースのない時間グリッド・タイムラインと共通です（[ビューとナビゲーション](views.md)）。
- リソースを 1 つも登録していないとき（または絞り込みで 1 つも残らないとき）は、名前のない列・行が 1 つだけ表示されます。

### ツールバーにリソースのビューを並べる

ビューのボタンの文字は、内蔵の文言ではビューの期間の名前（「Day」「Week」、日本語では「日」「週」）です。普通のビューと並べると
区別が付かないので、`ButtonText` で名前を付けます。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title",
    "timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    [BuiltInViews.ResourceTimeGridDay] = "会議室",
    [BuiltInViews.ResourceTimelineWeek] = "会議室（週）",
});
```

## オプション

型と既定値は [オプション](options.md) の一覧にもあります。「コントロール」に ○ があるものは、3 つの UI でコントロールの
プロパティとして設定できます。

| オプション | コントロール | 既定値 | 内容 |
|---|---|---|---|
| `Resources` | ○（`CalendarResources`） | 空 | リソースの一覧 |
| `DatesAboveResources` | ○ | `false` | リソースの時間グリッドで、日付を上の段、リソースを下の段にする |
| `FilterResourcesWithEvents` | ○ | `false` | リソースのビューで、表示中の期間にイベントのないリソースを隠す |
| `FilterEventsWithResources` | ○ | `false` | どのリソースにも属さないイベントを、すべてのビューで隠す |
| `ResourcesInitiallyExpanded` | ○ | `true` | リソース タイムラインで、子を持つリソースを最初から開いておく |
| `ResourceLabelContent` | | `null` | リソース名の表示を作る関数 |

タイムラインに共通の `SlotWidth`（スロットの幅）と `MonthHeaderFormat`（月の段の書式）は、[ビューとナビゲーション](views.md) と
[見た目のカスタマイズ](appearance.md) を見てください。

```csharp
calendar.DatesAboveResources = true;
calendar.FilterResourcesWithEvents = true;
calendar.FilterEventsWithResources = true;
calendar.ResourcesInitiallyExpanded = false;
```

Avalonia と WPF では、XAML の属性でも書けます。

```xml
<cal:EventCalendar View="resourceTimelineWeek" DatesAboveResources="True" ResourcesInitiallyExpanded="False" />
```

`Engine` からまとめて設定することもできます。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.DatesAboveResources = true;           // 時間グリッドの週表示で、日付を上・リソースを下に
    o.FilterResourcesWithEvents = true;     // 表示期間にイベントのないリソースを隠す
    o.FilterEventsWithResources = true;     // どのリソースにも属さないイベントを隠す
    o.ResourcesInitiallyExpanded = false;   // リソース タイムラインで、子を閉じた状態から始める
});
```

### DatesAboveResources

`resourceTimeGridWeek` の列の並びを決めます。

| 値 | 見出しの上の段 | 下の段 | 列の並び |
|---|---|---|---|
| `false`（既定） | リソース | 日付 | 会議室 A の日～土、会議室 B の日～土、… |
| `true` | 日付 | リソース | 日曜の A・B・…、月曜の A・B・…、… |

`resourceTimeGridDay` は 1 日だけなので、見出しは 1 段（リソース名）です。

### FilterResourcesWithEvents

`true` にすると、リソースのビューで、表示中の期間にイベントが 1 つもないリソースの列・行を出しません。前後の期間へ移動すると、
その期間のイベントに合わせて列・行が変わります。

- 背景イベント（`Display = EventDisplay.Background`）は、イベントとして数えません。
- リソース タイムラインでは、**イベントのあるリソースはすべて表示されます。閉じている親の子も表示されます**
  （開閉の状態よりも、この絞り込みが優先されます）。イベントのない親は表示されないので、子だけが並ぶこともあります。

### FilterEventsWithResources

`true` にすると、登録されているリソースのどれにも属さないイベント（`ResourceIds` が空のもの、登録されていない `Id` だけのもの）を
隠します。リソースのビューだけでなく、月表示やリスト表示などすべてのビューに効きます。

### リソース名の表示を変える（ResourceLabelContent）

見出しに出す文字を、リソースごとに作ります。コントロールのプロパティにはないので、`Engine` から設定します。

```csharp
calendar.Engine.SetOptions(o => o.ResourceLabelContent = info =>
    info.Resource.ExtendedProps.ContainsKey("capacity")
        ? $"{info.Resource.Title}（{info.Resource.ExtendedProps["capacity"]} 名）"
        : null);   // null を返したリソースは Title のまま
```

| 引数（`ResourceLabelInfo`） | 内容 |
|---|---|
| `Resource` | 見出しを作るリソース（`CalendarResource`） |
| `Date` | 日付の下にリソースが並ぶ表示（`DatesAboveResources = true` の週表示）では、その列の日。それ以外は `null` |
| `View` | 表示中のビュー |

## リソース タイムラインの開閉

リソース タイムライン（`resourceTimeline…`）では、子を持つリソースの行に「−」「+」のボタンが付きます。「−」を押すと子の行が
隠れ、「+」を押すとまた表示されます。

- 最初に開いているかどうかは、リソースの `Expanded` で決まります。`Expanded` が `null` のリソースは
  `ResourcesInitiallyExpanded`（既定 `true` = 開いている）に従います。
- リソースの一覧を入れ直すと（`ObservableCollection` の変更も含みます）、開閉の状態は最初の状態に戻ります。
- ボタンの記号は `Icons` の `expand` / `collapse`、ツールチップは `ButtonText` の `expand` / `collapse` で変えられます
  （[見た目のカスタマイズ](appearance.md)）。
- 時間グリッドのリソースのビューには開閉はありません。

### コードから開閉する

開閉の操作は `Engine` のメソッドです。リソースは `Engine.GetResourceById` で取り出します。

```csharp
var engine = calendar.Engine;
var building = engine.GetResourceById("main");
if (building != null)
{
    engine.SetResourceExpanded(building, false);              // 閉じる
    var expanded = engine.IsResourceExpanded(building);       // false
    Console.WriteLine(expanded);
}
```

### 開閉の通知（ResourceExpandChanged）

開閉すると `ResourceExpandChanged` が通知されます。3 つの UI のコントロールに同じ名前であります（`Engine` にもあります）。
ボタンで開閉したときも、`SetResourceExpanded` で状態が変わったときも通知されます。

```csharp
calendar.ResourceExpandChanged += (sender, e) =>
    Console.WriteLine($"{e.Resource.Title}: {(e.Expanded ? "開いた" : "閉じた")}");
```

| 引数（`ResourceExpandEventArgs`） | 内容 |
|---|---|
| `Resource` | 開閉したリソース |
| `Expanded` | 開いたなら `true`、閉じたなら `false` |
| `View` | 表示中のビュー |

## リソースの間をドラッグする

`Editable` を `true` にすると、リソースのビューでイベントを別のリソースの列・行へドラッグできます。時刻も同時に変えられます。

```csharp
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    if (e.NewResource != null)
    {
        Console.WriteLine($"{e.Event.Title}: {e.OldResource.Title} → {e.NewResource.Title}");
        Console.WriteLine("新しい ResourceIds: " + string.Join(", ", e.Event.ResourceIds));
    }
};
```

- 別のリソースへ移すと、イベントの `ResourceIds` から移動元のリソースが外れ、移動先のリソースが加わります。
  複数のリソースに属するイベントでは、ほかのリソースはそのまま残ります（`a` と `b` に属するイベントを `a` の列から `c` へ移すと、
  `b` と `c` になります）。
- `EventDrop` の `OldResource` が移動元、`NewResource` が移動先のリソースです。同じリソースの中で時刻だけを変えたときは、
  両方とも `null` です。
- `e.Revert()` を呼ぶと、日時もリソースも元に戻ります。
- リサイズと範囲選択は、始めたリソースの中だけで動きます。ほかのリソースの上へポインターを動かしても、そちらへは広がりません。

特定のリソースへは移させたくないときは、`DragConstraint` で断ります。関数に渡されるイベントの `ResourceIds` は、移動先のものに
なっています。

```csharp
// using System.Linq; が必要です。「本館」（Id = "main"）の行へは移させない
calendar.Engine.SetOptions(o => o.DragConstraint = info => !info.Event.ResourceIds.Contains("main"));
```

ドラッグ、`Revert()`、制約の詳しい説明は [操作](interaction.md) にあります。

### クリックと選択でリソースを受け取る

リソースのビューでは、`DateClick` と `Select`（WinForms は `DatesSelected`）の引数の `Resource` に、クリック・選択した
列・行のリソースが入ります。ほかのビューでは `null` です。

```csharp
var engine = calendar.Engine;
engine.DateClick += (sender, e) =>
    Console.WriteLine($"{e.Date:M/d HH:mm} {(e.Resource != null ? e.Resource.Title : "")}");
engine.Select += (sender, e) =>
    Console.WriteLine($"{e.Start:M/d HH:mm} - {e.End:HH:mm} {(e.Resource != null ? e.Resource.Title : "")}");
```

## リソースの色

リソースの `EventBackgroundColor` と `EventTextColor` は、そのリソースのイベントのうち、自分の色（`EventInput.Color` /
`BackgroundColor` / `TextColor`）を持たないものに使われます。会議室ごとに色を分ける、といった使い方ができます。

色は次の順に探して、最初に見つかったものになります。

1. イベント自身の色
2. リソースの色
3. オプション `EventBackgroundColor`、`EventColor`（文字色は `EventTextColor`）
4. テーマの色

「リソースの色」は、ビューによって次のように決まります。

| ビュー | 使われるリソース |
|---|---|
| リソースのビュー | そのイベントを表示している列・行のリソース。複数のリソースに属するイベントは、列・行ごとにそのリソースの色になります |
| それ以外のビュー（月表示など） | イベントが属するリソースのうち、リソースの一覧で最初にあるもの |

子のリソースは、親の色を引き継ぎません。子にも色を付けたいときは、子の `EventBackgroundColor` を指定してください。

## 関連ページ

- [ビューとナビゲーション](views.md): 時間グリッドとタイムラインの設定、ツールバー
- [操作](interaction.md): ドラッグ、リサイズ、範囲選択、`Revert()`、制約
- [イベント（予定）](events.md): `EventInput` の全プロパティ
- [見た目のカスタマイズ](appearance.md): 色、文言、書式
- [オプション](options.md): 全オプションの型・既定値
- [UI による違い](ui-differences.md): `Events` と `CalendarEvents` など、UI で名前が違うもの
