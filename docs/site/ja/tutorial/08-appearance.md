# 8. テーマと言語

予定表は動くようになりました。最後のステップでは、見た目と文言を好みに合わせます。ダーク テーマや独自の色、
カルチャに合わせた言語と日付の書式、ボタンの文字、日付の書式を扱います。

[7. リソース](07-resources.md) の最後のコードから始めます。

## ダーク テーマ

ツールバー、ビュー、「+N more」のポップアップなど、カレンダー全体の色は、1 つのオブジェクト `CalendarTheme` で決まります。
`CalendarTheme.Light`（既定）と `CalendarTheme.Dark` の 2 つが用意されています。コンストラクターの `SetOptions` の上に、
次の行を足してください。

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
```

テーマが色を付けるのは、カレンダーの中だけです。まわりのウィンドウの色は変わりません。ダーク テーマを使うときは、
ウィンドウの背景を自分で合わせてください。UI ごとの方法は [テーマと見た目](../more/theming.md) にあります。

## 独自のテーマ

テーマは書き換えられませんが、`Light` か `Dark` をもとに新しいテーマを作れます。色ごとに、名前が `With` で始まるメソッドが
あります。その色だけを変えたテーマの写しを返すので、続けて書けます。ダーク テーマの行を、次のように置き換えてください。

```csharp
calendar.CalendarTheme = CalendarTheme.Light
    .WithTodayBackground("#E8F5E9")              // 今日の背景
    .WithButtonActiveBackground("#C8E6C9")       // 押された状態のボタン（表示中のビュー）
    .WithNowIndicator("#2E7D32");                // 現在時刻の線
```

色は `"#RRGGBB"` の形で書きます。テーマの色の一部です。

| メソッド | 何の色か |
|---|---|
| `WithBackground`、`WithText`、`WithBorder` | 背景、文字、格子の線 |
| `WithTodayBackground` | 今日のマスや列 |
| `WithEventBackground`、`WithEventText` | 自分の色もリソースの色も持たないイベント |
| `WithButtonBackground`、`WithButtonActiveBackground` | ツールバーのボタンと、押された状態のボタン |
| `WithNowIndicator` | 現在時刻の線 |

このアプリでは、どのイベントも担当者から色をもらっているので、`WithEventBackground` を使っても見た目は変わりません。
色は、イベントの色、リソースの色、オプション `EventBackgroundColor` と `EventColor`、テーマの順に決まります。

::: info バージョン
`With...` メソッドは、v1.4 から使えます。C# 9 以降を使っているプロジェクトでは、
`CalendarTheme.Light with { TodayBackground = "#E8F5E9" }` とも書けます。
:::

色の一覧と、Avalonia・WPF でツールバーにスタイルを付ける方法は、[テーマと見た目](../more/theming.md) にあります。

## 言語と書式: Culture

`Culture` で、組み込みの文言の言語と、日付・時刻の書き方が決まります。設定しなければ、アプリの現在のカルチャ
（`CultureInfo.CurrentCulture`）が使われます。テーマの下に次の行を足し、ファイルの先頭に `using System.Globalization;` を
足してください。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

- **日付と時刻**は、そのカルチャの書き方になります。曜日や月の名前、日と月の順序、12 時間制か 24 時間制か、などです。
- **組み込みの文言**は、英語と日本語があります。日本語のカルチャ（`ja`）なら日本語（「今日」「月」「週」など）、
  それ以外のカルチャでは英語になります。ほかの言語にしたいときは、次の節のように自分で文言を置き換えます。
- **週の最初の曜日は、カルチャでは決まりません。** `FirstDay` を設定しなければ日曜です。このアプリでは、ステップ 2 で
  設定しました。

## ボタンの文字を変える

ステップ 7 で、チームの 2 つのビューに名前を付けるために `ButtonText` を使いました。同じ辞書に、ツールバーのすべての
ボタンの文字を入れられます。キーは、`HeaderToolbar` に書く名前です。`SetOptions` の中の辞書を、次のように広げてください。

```csharp
// ツールバーのボタンの文字
o.ButtonText = new Dictionary<string, string>
{
    ["today"] = "今日へ",
    [BuiltInViews.ResourceTimeGridDay] = "チーム",
    [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
};
```

書かなかった名前は、組み込みの文言のままです。

::: warning 文字は 1 つの辞書にまとめる
`ButtonText` をもう一度設定すると、前に設定した辞書は丸ごと置き換わります。文字は 1 か所にまとめてください。
:::

ほかの文言には、それぞれのオプションがあります。`AllDayContent`（終日の段の見出し）や `NoEventsContent`
（リストのビューに予定がないときの文字）などです。[ロケールと書式](../options/locale-formats.md) を見てください。

## 日付の書式

カレンダーが書く日付には、それぞれ `DateFormat` 型のオプションがあります。ツールバーのタイトルは `TitleFormat`、
日の見出しは `DayHeaderFormat`、イベントの時刻は `EventTimeFormat`、などです。いちばん簡単な `DateFormat` は
.NET の書式文字列で、文字列を代入すれば自動で変換されます。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.EventTimeFormat = "H:mm";    // イベントの時刻: "9:00"
    o.SlotLabelFormat = "H:mm";    // 時刻の目盛り
});
```

この 2 つは、すべてのビューに効きます。アプリでは別のもの、週のビューの日の見出しを変えます。週に合う書式は、
見出しが曜日の名前だけの月のビューには合いません。そこで、`Views[...]` を使って、1 つのビューにだけ設定します。
`SetOptions` の最後に、次の行を足してください。

```csharp
// 週のビューの日の列の見出し: "14 (月)"
o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
```

アプリを実行して「週」を押します。列の見出しが、たとえば「14 (月)」「15 (火)」のようになります。曜日の名前は
`Culture` の言語です。

![独自の配色にした完成形](/images/ja/tutorial-8.png)

パターンで書けない書式は、関数で作ることもできます。[日付の書式（オブジェクト）](../reference/date-format-object.md) と、
例の [日付の書式](../examples/date-formats.md) を見てください。

## 試してみよう

- ダーク テーマをもとにします: `CalendarTheme.Dark.WithTodayBackground("#1B3A2F")`。
- カルチャを `"de-DE"` にします。日付はドイツ語になります。ボタンの文字は、自分で設定したもの以外は英語です。
- タイトルを変えます。`SetOptions` の中に `o.TitleFormat = "yyyy-MM";` を足して、月のビューを見てください。

## ここまでのコード全体

このステップで変わったのは、コンストラクターだけです。ウィンドウのほかのメソッドと `Schedule.cs` は、
[ステップ 7](07-resources.md) の最後と同じです。ファイルには、`using System.Globalization;` を足します。

::: code-group

```csharp [Avalonia]
public MainWindow()
{
    InitializeComponent();

    DateTime today = DateTime.Today;
    schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
    schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
    schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
    schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
    for (int week = -8; week <= 8; week++)
    {
        DateTime day = today.AddDays(7 * week);
        schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
    }

    // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
    calendar.CalendarResources = new[]
    {
        new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
        new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
        new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
    };

    // 独自のテーマ: Light をもとに、いくつかの色を変える
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");

    calendar.Engine.SetOptions(o =>
    {
        // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
        o.EventSources = new IEventSource[]
        {
            new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
        };
        // 表示中の期間を読み込み直す、ツールバーのボタン
        o.CustomButtons = new Dictionary<string, CustomButton>
        {
            ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
        };
        // ツールバーのボタンの文字
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "今日へ",
            [BuiltInViews.ResourceTimeGridDay] = "チーム",
            [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
        };
        // 週のビューの日の列の見出し: "14 (月)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
    });

    calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
        "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
    calendar.View = BuiltInViews.ResourceTimeGridDay;
    calendar.GotoDate(today);
    calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
    calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
    calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
    calendar.NowIndicator = true;                     // 現在時刻の線

    calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
    calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

    calendar.EventClick += Calendar_EventClick;
    calendar.DateClick += Calendar_DateClick;
    calendar.EventDrop += Calendar_EventChanged;
    calendar.EventResize += Calendar_EventChanged;
    calendar.Select += Calendar_Select;
    calendar.DatesSet += Calendar_DatesSet;
    calendar.Engine.Loading += Engine_Loading;
}
```

```csharp [WinForms]
public MainForm()
{
    InitializeComponent();

    DateTime today = DateTime.Today;
    schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
    schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
    schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
    schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
    for (int week = -8; week <= 8; week++)
    {
        DateTime day = today.AddDays(7 * week);
        schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
    }

    // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
    calendar.CalendarResources = new[]
    {
        new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
        new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
        new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
    };

    // 独自のテーマ: Light をもとに、いくつかの色を変える
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");

    calendar.Engine.SetOptions(o =>
    {
        // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
        o.EventSources = new IEventSource[]
        {
            new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
        };
        // 表示中の期間を読み込み直す、ツールバーのボタン
        o.CustomButtons = new Dictionary<string, CustomButton>
        {
            ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
        };
        // ツールバーのボタンの文字
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "今日へ",
            [BuiltInViews.ResourceTimeGridDay] = "チーム",
            [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
        };
        // 週のビューの日の列の見出し: "14 (月)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
    });

    calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
        "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
    calendar.View = BuiltInViews.ResourceTimeGridDay;
    calendar.GotoDate(today);
    calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
    calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
    calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
    calendar.NowIndicator = true;                     // 現在時刻の線

    calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
    calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

    calendar.EventClick += Calendar_EventClick;
    calendar.DateClick += Calendar_DateClick;
    calendar.EventDrop += Calendar_EventChanged;
    calendar.EventResize += Calendar_EventChanged;
    calendar.DatesSelected += Calendar_DatesSelected;
    calendar.DatesSet += Calendar_DatesSet;
    calendar.Engine.Loading += Engine_Loading;
}
```

```csharp [WPF]
public MainWindow()
{
    InitializeComponent();

    DateTime today = DateTime.Today;
    schedule.Add("朝会", today.AddHours(9), today.AddHours(9.5), false, "会議室 A", "sato");
    schedule.Add("顧客との電話", today.AddHours(10), today.AddHours(11), false, "会議室 B", "suzuki");
    schedule.Add("設計レビュー", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "会議室 B", "suzuki");
    schedule.Add("出張", today.AddDays(2), today.AddDays(4), true, "大阪", "tanaka");
    for (int week = -8; week <= 8; week++)
    {
        DateTime day = today.AddDays(7 * week);
        schedule.Add("週次ミーティング", day.AddHours(16), day.AddHours(17), false, "会議室 A", "sato");
    }

    // チームのメンバー。自分の色を持たないイベントは、担当者の色になる
    calendar.CalendarResources = new[]
    {
        new ResourceInput { Id = "sato", Title = "佐藤", EventBackgroundColor = "#0984E3" },
        new ResourceInput { Id = "suzuki", Title = "鈴木", EventBackgroundColor = "#00B894" },
        new ResourceInput { Id = "tanaka", Title = "田中", EventBackgroundColor = "#E17055" },
    };

    // 独自のテーマ: Light をもとに、いくつかの色を変える
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");

    calendar.Engine.SetOptions(o =>
    {
        // ある期間のイベントが必要になるたびに、カレンダーがこれを呼ぶ
        o.EventSources = new IEventSource[]
        {
            new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
        };
        // 表示中の期間を読み込み直す、ツールバーのボタン
        o.CustomButtons = new Dictionary<string, CustomButton>
        {
            ["reload"] = new CustomButton("再読み込み", () => calendar.Engine.RefetchEventsAsync()),
        };
        // ツールバーのボタンの文字
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "今日へ",
            [BuiltInViews.ResourceTimeGridDay] = "チーム",
            [BuiltInViews.ResourceTimelineWeek] = "チーム（タイムライン）",
        };
        // 週のビューの日の列の見出し: "14 (月)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
    });

    calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
        "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
    calendar.View = BuiltInViews.ResourceTimeGridDay;
    calendar.GotoDate(today);
    calendar.FirstDay = DayOfWeek.Monday;             // 週を月曜から始める
    calendar.SlotMinTime = TimeSpan.FromHours(7);     // 時間グリッドは 7:00 から
    calendar.SlotMaxTime = TimeSpan.FromHours(20);    // 20:00 まで
    calendar.NowIndicator = true;                     // 現在時刻の線

    calendar.Editable = true;      // イベントをドラッグで移動・リサイズ
    calendar.Selectable = true;    // 空いている場所をドラッグして範囲選択

    calendar.EventClick += Calendar_EventClick;
    calendar.DateClick += Calendar_DateClick;
    calendar.EventDrop += Calendar_EventChanged;
    calendar.EventResize += Calendar_EventChanged;
    calendar.Select += Calendar_Select;
    calendar.DatesSet += Calendar_DatesSet;
    calendar.Engine.Loading += Engine_Loading;
}
```

:::

## 学んだこと

- `CalendarTheme.Light` と `CalendarTheme.Dark` が用意されています。`With...` メソッドで、色を変えたテーマを作れます。
- テーマは、イベントの色が決まる順序の最後です。イベント、リソース、オプションの次です。
- `Culture` で、組み込みの文言の言語（英語か日本語）と、日付・時刻の書式が決まります。
- `ButtonText` で、ツールバーのボタンの文字を決めます。1 つの辞書にまとめます。
- 日付の書式は `DateFormat` 型のオプションです。`Views[...]` で、1 つのビューにだけオプションを設定できます。

## 次に読むもの

小さいながら、ひととおりのアプリができました。ここから先は、必要になったときに必要なページを読んでください。

- **[例](../examples/index.md)**: 1 ページに 1 つのテーマで、コピーして使えるコードが載っています。次に読むなら、
  [イベントの表示を変える](../examples/custom-event-content.md)、[背景イベント](../examples/background-events.md)、
  [イベントの絞り込みと並び順](../examples/event-filter.md) がおすすめです。
- **[オプション](../options/index.md)**: 全オプションの型、既定値、コントロールのプロパティの有無。
- **[メソッド](../reference/methods.md)** と **[通知](../reference/notifications.md)**: コントロールと `calendar.Engine` で
  使えるものすべて。
- **[UI による違い](../more/ui-differences.md)**: コードを別の UI へ移すときに読んでください。
- **[デザイナー](../more/designer.md)**: Visual Studio のデザイナーでオプションを設定する方法。
- **[困ったときは](../more/troubleshooting.md)**: カレンダーに何も表示されない、イベントが出ない、といったとき。
