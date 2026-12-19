# オプション

カレンダーの表示や動作は「オプション」で変えます。このページでは、オプションの設定方法と、全オプションの一覧（名前・型・既定値）を説明します。

オプションの型（`CalendarOptionKeys`、`CalendarDuration` など）は名前空間 `CalendarUI` にあります。コードの先頭に `using CalendarUI;` を書いてください。

## 最小の例

よく使うオプションは、コントロールのプロパティです。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;       // 週の時間グリッドを表示
calendar.FirstDay = DayOfWeek.Monday;            // 週を月曜から始める
calendar.Editable = true;                        // ドラッグで動かせるようにする
```

プロパティにないオプションは、`calendar.Engine` から設定します。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

## 設定する 3 つの方法

| 方法 | 使いどころ |
|---|---|
| コントロールのプロパティ / XAML の属性 | よく使うオプション。デザイナーや XAML で設定できます |
| `Engine.SetOption` / `Engine.SetOptions` | すべてのオプション。コードから設定します |
| ビュー別のオプション（`Views`） | あるビューのときだけ値を変えたいとき |

どの方法で設定しても、表示はすぐに更新されます。

### 1. コントロールのプロパティ / XAML の属性

下の一覧で「コントロールのプロパティ」が「あり」のオプションは、3 つの UI のコントロールすべてにプロパティがあります。

**Avalonia**

```xml
<!-- MainWindow.axaml: xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = "#0984E3";
```

**WinForms**

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = Color.FromArgb(0x09, 0x84, 0xE3);   // WinForms の色は System.Drawing.Color
```

デザイナーのプロパティ グリッドでも設定できます（[UI デザイナー](designer.md)）。

**WPF**

```xml
<!-- MainWindow.xaml: xmlns:cal="urn:calendarui-wpf" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

```csharp
// コードから設定する場合は Avalonia の例と同じ
```

コントロールのプロパティは、一覧の型と少し違います。

| オプションの型 | コントロールのプロパティの型 |
|---|---|
| `CalendarDuration`（`SlotDuration`、`SlotMinTime`、`SlotMaxTime`、`ScrollTime`） | `TimeSpan`。XAML では `"08:00:00"` |
| 色の `string`（`EventColor`、`EventTextColor`、`SelectBackgroundColor`） | Avalonia・WPF は `string`（`"#0984E3"`）。WinForms は `System.Drawing.Color`（`Color.Empty` で既定に戻る） |
| 文言の `string`（`AllDayContent`、`NoEventsContent`） | `string`。空文字にすると既定の文言 |
| `Events`、`Resources` | `Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）、`CalendarResources`（3 つとも）。[イベント](events.md)、[リソース](resources.md) |

名前や型の違いの一覧は [UI による違い](ui-differences.md) にあります。

テーマ（`CalendarTheme` プロパティ）は、このページのオプションとは別の、コントロールだけのプロパティです。[見た目のカスタマイズ](appearance.md) を見てください。

### 2. Engine.SetOption と Engine.SetOptions

`calendar.Engine`（`CalendarEngine`）は、3 つの UI に共通の本体です。すべてのオプションをここから設定できます。書き方は 3 つの UI で同じです。

`SetOption` は、オプションを 1 つ設定します。どのオプションかは `CalendarOptionKeys` で指定します。値の型が合わないとコンパイル エラーになります。

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

`SetOptions` は、いくつものオプションをまとめて設定します。表示の更新は、最後に 1 回だけ行われます。

```csharp
engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
    o.DayMaxEvents = true;
});
```

`o` は `CalendarOptions` で、オプションと同じ名前のプロパティを持っています。

### 3. ビュー別のオプション（Views）

「週の時間グリッドだけ 15 分刻みにする」のように、あるビューのときだけ値を変えるには、`Views[ビュー名]` に設定します。

```csharp
engine.SetOptions(o =>
{
    // 週の時間グリッドだけ 15 分刻みにする
    o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));
    // 月表示だけ「+N more」を使う
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DayMaxEvents, true);
});
```

ビュー別の値を消すには `Clear` を呼びます。

```csharp
engine.Options.Views[BuiltInViews.DayGridMonth].Clear(CalendarOptionKeys.DayMaxEvents);
```

`Views` に新しい名前を使うと、自分のビューを定義できます。[ビューとナビゲーション](views.md) を見てください。

### 値が決まる順序

あるオプションの値は、次の順で探し、最初に見つかったものが使われます。

1. 今のビューのビュー別の値（`Views[ビュー名]` に設定したもの）
2. 全体の値（コントロールのプロパティ、`SetOption`、`SetOptions` で設定したもの）
3. そのビューの既定値（一覧の既定値欄に「ビュー別」と書いてあるもの）
4. オプションの既定値

知っておくとよい点が 3 つあります。

- **`SetOption` とコントロールのプロパティは、そのオプションのビュー別の値を消します。** 「全ビューにこの値を使う」という意味になるためです。
  ビュー別の値は、全体の値を設定した後で設定してください。`SetOptions` の中で `o.Editable = true` のように代入した場合は、ビュー別の値は残ります。
- ビューごとに既定値が違うオプション（`TitleFormat`、`DayHeaderFormat`、`DisplayEventEnd`、`Duration` など）を全体に設定すると、
  **すべてのビューでその値になります**。特定のビューだけ変えたいときは、ビュー別に設定してください。
- `View`（表示するビュー）はビュー別には設定できません。

## 値を読む・既定値に戻す

今のビューで実際に使われている値は `GetOption` で読みます。

```csharp
// 今のビューで実際に使われている値
CalendarDuration slot = engine.GetOption(CalendarOptionKeys.SlotDuration);
bool editable = engine.GetOption(CalendarOptionKeys.Editable);

// 既定値に戻す（ビュー別の値も消える）
engine.ResetOption(CalendarOptionKeys.SlotDuration);
```

- `engine.Options.SlotDuration` のように `Options` のプロパティを読むと、全体の値（設定していなければオプションの既定値）が返ります。
  ビュー別の値とビューの既定値は反映されません。表示に使われている値を知りたいときは `GetOption` を使ってください。
- Avalonia と WPF では、`Engine` から設定した値はコントロールのプロパティには反映されません（`View` だけは反映されます）。
  `Engine` から設定したオプションは、`GetOption` で読んでください。WinForms のプロパティは、常に今の値を返します。

## 値の型

### CalendarDuration（時間の長さ）

時刻（`SlotMinTime`）や長さ（`SlotDuration`、`DateIncrement`）は `CalendarDuration` です。

```csharp
engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);           // TimeSpan からそのまま代入できる
    o.SlotMinTime = CalendarDuration.Parse("08:00");      // "hh:mm" または "hh:mm:ss"
    o.SlotMaxTime = CalendarDuration.Parse("26:00");      // 24 時間を超える値（翌日 2:00 まで）
    o.DateIncrement = CalendarDuration.FromDays(1);       // 日・週・月・年は From... で作る
});
```

| 作り方 | 意味 |
|---|---|
| `TimeSpan` を代入、`CalendarDuration.FromTimeSpan(t)` | 時間（秒に直されます） |
| `CalendarDuration.Parse("hh:mm:ss")` | 時間。`"hh"`、`"hh:mm"` も書けます。時は 24 以上でも構いません |
| `CalendarDuration.FromSeconds(n)` | 秒 |
| `CalendarDuration.FromDays(n)` / `FromWeeks(n)` / `FromMonths(n)` / `FromYears(n)` | 日 / 週 / 月 / 年 |
| `CalendarDuration.Create(years, months, weeks, days, hours, minutes, seconds)` | 組み合わせ（名前付き引数で必要なものだけ書けます） |

月や年は `TimeSpan` では表せないので、`FromMonths` / `FromYears` を使います。

### DateFormat（日付の書式）

書式のオプションは `DateFormat` です。.NET の書式文字列をそのまま代入できます。関数で作ることもできます。

```csharp
engine.SetOptions(o =>
{
    o.EventTimeFormat = "H:mm";                                             // .NET の書式文字列
    // 週の時間グリッドの日付見出しだけ変える
    o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("M/d (ddd)"));
    o.SlotLabelFormat = DateFormat.FromFunc(time => time.Hour + " 時");      // 関数
});
```

既定値の書式（一覧に「短い曜日」などと書いてあるもの）は、`Culture` に合わせて変わります。
書式とロケールの詳しい説明は [見た目のカスタマイズ](appearance.md) にあります。

### 色

色は文字列で、`"#RRGGBB"` 形式か色の名前（`"red"`）で書きます。`null` にすると既定の色に戻ります。

## オプション一覧

表の見方:

- **名前**: C# の名前です。`CalendarOptionKeys.名前` と `CalendarOptions` のプロパティで同じ名前を使います。かっこ内は、参考にした EventCalendar のオプション名です。
- **既定値**: 何も設定しないときの値です。「ビュー別」は、ビューごとに既定値が違うことを表します。
- **コントロールのプロパティ**: 「あり」は、3 つの UI のコントロールすべてにプロパティがあります。「なし」は `Engine.SetOption` / `Engine.SetOptions` で設定します。
  「あり（v1.1 から）」は、プロパティが v1.1 で追加されたものです（オプション自体は対応バージョンの版から `Engine` で設定できます）。
- **対応バージョン**: そのオプションが入った版です。WPF 版は v1.2 からあります。

### 日付と移動

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `Date`（date） | `DateTime?` | 今日 | 表示の基準になる日付です。この日を含む期間が表示されます。時刻は切り捨てられます。`null` を設定すると今日になります | なし（`GotoDate` メソッドで移動できます） | v1.0 |
| `Duration`（duration） | `CalendarDuration` | ビュー別（月表示は 1 か月、週表示は 1 週など） | 1 つの画面に表示する期間の長さです。自分のビューを定義するときにビュー別に設定します。全体に設定すると、すべてのビューの期間が変わります | なし | v1.0 |
| `DateIncrement`（dateIncrement） | `CalendarDuration?` | `null`（`Duration` と同じ） | 前後ボタン、`Next()`、`Prev()` で動く長さです | なし | v1.0 |
| `FirstDay`（firstDay） | `DayOfWeek` | `Sunday` | 週の最初の曜日です | あり | v1.0 |
| `HiddenDays`（hiddenDays） | `IReadOnlyList<DayOfWeek>` | 空 | 表示しない曜日です | なし | v1.0 |
| `HighlightedDates`（highlightedDates） | `IReadOnlyList<DateTime>` | 空 | 強調して表示する日付です（背景が変わります）。時刻は切り捨てられます | なし | v1.0 |
| `ValidRange`（validRange） | `ValidRange` | 制限なし | 移動と操作ができる日付の範囲です。`new ValidRange(開始, 終了)` で作り、どちらも `null` にできます。終了の日も範囲に含みます。範囲の外の日は無効の表示になります | なし | v1.0 |

### ビューとツールバー

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `View`（view） | `string` | `"dayGridMonth"` | 表示するビューの名前です。組み込みのビュー（`BuiltInViews` の定数）か、`Views` で定義した名前を指定します。知らない名前を設定すると `InvalidOperationException` になります | あり | v1.0 |
| `HeaderToolbar`（headerToolbar） | `HeaderToolbar` | 左 `title`、中央なし、右 `today prev,next` | ツールバーに並べるものです。[ビューとナビゲーション](views.md) を見てください | あり（XAML とデザイナーでは `"左 \| 中央 \| 右"` の文字列） | v1.0 |
| `ButtonText`（buttonText） | `IReadOnlyDictionary<string, string>` | 空（組み込みの文言） | ツールバーのボタンなどの文字を、名前ごとに置き換えます。キーは `today`、`prev`、`next`、`close`、ビュー名、`expand`、`collapse`（最後の 2 つは v1.4 から）です | なし | v1.0 |
| `CustomButtons`（customButtons） | `IReadOnlyDictionary<string, CustomButton>` | 空 | ツールバーに置ける自分のボタンです。キーが `HeaderToolbar` に書く名前になります | なし | v1.0 |
| `Icons`（icons） | `IReadOnlyDictionary<string, string>` | 空（`prev` は「‹」、`next` は「›」） | 前後ボタンに表示する文字です。キーは `prev`、`next` です。v1.4 からは、リソースの開閉ボタンの `expand`（既定「+」）、`collapse`（既定「−」）も指定できます | なし | v1.0 |

### イベント

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `Events`（events） | `IReadOnlyList<EventInput>` | 空 | 表示するイベントです。内容を変えるときは新しい一覧を設定します。[イベント](events.md) を見てください | あり（`Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）。`ObservableCollection` の変更に追従します） | v1.0 |
| `EventSources`（eventSources） | `IReadOnlyList<IEventSource>` | 空 | 表示する期間のイベントを読み込む処理です。1 つでもあると `Events` は使われません | なし | v1.0 |
| `LazyFetching`（lazyFetching） | `bool` | `true` | `true` のとき、新しい表示範囲が読み込み済みの範囲に収まっていれば、イベントソースを呼び直しません | なし | v1.0 |
| `EventFilter`（eventFilter） | `Func<EventFilterInfo, bool>` | `null`（全部表示） | イベントごとに呼ばれ、`false` を返したイベントを隠します | なし | v1.0 |
| `EventOrder`（eventOrder） | `Comparison<CalendarEvent>` | `null`（始まりの早い順。同じなら終日が先） | イベントの並び順を決める比較です | なし | v1.0 |
| `EventColor`（eventColor） | `string` | `null`（テーマの色） | イベントの既定の背景色です | あり（v1.1 から。WinForms は `Color`） | v1.0 |
| `EventBackgroundColor`（eventBackgroundColor） | `string` | `null` | イベントの既定の背景色です。`EventColor` と両方あるときは、こちらが使われます | なし | v1.0 |
| `EventTextColor`（eventTextColor） | `string` | `null`（テーマの色） | イベントの既定の文字色です | あり（v1.1 から。WinForms は `Color`） | v1.0 |
| `EventContent`（eventContent） | `Func<EventContentInfo, string>` | `null` | イベントに表示する文字を返す関数です。時刻とタイトルの代わりに表示されます。`null` を返したイベントは既定の表示になります。[見た目のカスタマイズ](appearance.md) | なし | v1.0 |
| `DisplayEventEnd`（displayEventEnd） | `bool` | ビュー別（時間グリッドとリストは `true`、日グリッドとタイムラインは `false`） | イベントの時刻に、終わりの時刻も表示します | なし | v1.0 |

### 日グリッド（dayGridMonth / dayGridWeek / dayGridDay）

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `DayMaxEvents`（dayMaxEvents） | `bool` | `false` | `true` にすると、セルの高さに入りきらないイベントを隠し、「+N more」を表示します。押すとその日のイベントの一覧が開きます | あり | v1.0 |
| `MoreLinkContent`（moreLinkContent） | `Func<int, string>` | `null`（「+N more」、日本語は「他 N 件」） | 隠れているイベントの数から、「+N more」の文字を返す関数です | なし | v1.0 |
| `EventGap`（eventGap） | `double` | `1` | 縦に積んだイベントの間隔です（96 DPI でのピクセル）。時間グリッドの終日の段とタイムラインにも使われます | なし | v1.0 |
| `WeekNumbers`（weekNumbers） | `bool` | `false` | 週番号を表示します。タイムライン（v1.4 から）では、見出しに週の段が付きます | あり | v1.0 |
| `WeekNumberContent`（weekNumberContent） | `Func<int, DateTime, string>` | `null`（「W」と 2 桁の数字） | 週番号と、その週の日付から、表示する文字を返す関数です | なし | v1.0 |

### 時間グリッド（timeGridWeek / timeGridDay / resourceTimeGrid…）

`SlotDuration`、`SlotLabelInterval`、`SlotMinTime`、`SlotMaxTime`、`FlexibleSlotTimeLimits`、`ScrollTime`、`NowIndicator` は、
タイムラインの日・週表示（v1.4 から）にも使われます。

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `SlotDuration`（slotDuration） | `CalendarDuration` | 30 分（タイムラインの月・年表示は 1 日） | 時間の枠 1 つの長さです。0 以下の値は 30 分として扱われます | あり（v1.1 から。`TimeSpan`） | v1.0 |
| `SlotHeight`（slotHeight） | `double` | `24` | 時間グリッドの枠 1 つの高さです（96 DPI でのピクセル）。0 以下の値は 24 として扱われます | あり（v1.1 から） | v1.0 |
| `SlotLabelInterval`（slotLabelInterval） | `CalendarDuration?` | `null`（自動） | 時刻のラベルを出す間隔です。自動のとき、時間グリッドでは枠が 1 時間未満なら 1 時間ごと、それ以外は枠ごとです | なし | v1.0 |
| `SlotMinTime`（slotMinTime） | `CalendarDuration` | `00:00:00` | 1 日のうち、表示する最初の時刻です | あり（v1.1 から。`TimeSpan`） | v1.0 |
| `SlotMaxTime`（slotMaxTime） | `CalendarDuration` | `24:00:00` | 1 日のうち、表示する最後の時刻です。24 時間を超える値にすると、翌日の朝までを同じ列に表示します | あり（v1.1 から。`TimeSpan`） | v1.0 |
| `FlexibleSlotTimeLimits`（flexibleSlotTimeLimits） | `bool` | `false` | `true` にすると、表示中の時刻のあるイベントが収まるように、`SlotMinTime` と `SlotMaxTime` を 24 時間の範囲内で自動的に広げます | なし | v1.0 |
| `ScrollTime`（scrollTime） | `CalendarDuration` | `06:00:00` | ビューを開いたときに、最初にスクロールしておく時刻です | あり（v1.1 から。`TimeSpan`） | v1.0 |
| `NowIndicator`（nowIndicator） | `bool` | `false` | 現在時刻の位置に線を表示します | あり（v1.1 から） | v1.0 |
| `AllDaySlot`（allDaySlot） | `bool` | `true` | 時間グリッドの上に、終日イベントの段を表示します | あり（v1.1 から） | v1.0 |
| `AllDayContent`（allDayContent） | `string` | `null`（「All-day」、日本語は「終日」） | 終日の段の見出しの文字です | あり（v1.1 から。空文字は既定の文言） | v1.0 |
| `SlotEventOverlap`（slotEventOverlap） | `bool` | `true` | 時間が重なるイベントを、少し重ねて幅を広く表示します。`false` にすると、重ねずに幅を分け合います | あり（v1.1 から） | v1.0 |

### リスト（listDay / listWeek / listMonth / listYear）

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `NoEventsContent`（noEventsContent） | `string` | `null`（「No events」、日本語は「予定はありません」） | 表示するイベントが 1 つもないときの文字です | あり（v1.1 から。空文字は既定の文言） | v1.0 |
| `NoEventsClick`（noEventsClick） | `Action<CalendarView>` | `null` | 上の文字がクリックされたときに呼ばれる処理です | なし | v1.0 |

リストの日付見出しの書式（`ListDayFormat`、`ListDaySideFormat`）は「ロケールと書式」の表にあります。

### タイムライン（timeline… / resourceTimeline…）

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `SlotWidth`（slotWidth） | `double` | `32` | タイムラインの日・週表示で、時間の枠 1 つの幅です（96 DPI でのピクセル）。0 以下の値は 32 として扱われます | あり | v1.4 |

月の段の書式（`MonthHeaderFormat`）は「ロケールと書式」の表にあります。

### リソース

リソース（会議室・担当者など）の使い方は [リソース](resources.md) を見てください。

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `Resources`（resources） | `IReadOnlyList<ResourceInput>` | 空 | リソースの一覧です。内容を変えるときは新しい一覧を設定します | あり（名前は `CalendarResources`。`ObservableCollection` の変更に追従します） | v1.4 |
| `DatesAboveResources`（datesAboveResources） | `bool` | `false` | リソースの時間グリッドで、日付を上の段に、リソースをその下に並べます（既定はリソースが上） | あり | v1.4 |
| `FilterEventsWithResources`（filterEventsWithResources） | `bool` | `false` | どのリソースにも属さないイベントを、すべてのビューで隠します | あり | v1.4 |
| `FilterResourcesWithEvents`（filterResourcesWithEvents） | `bool` | `false` | リソースのビューで、表示している期間にイベントのないリソースを隠します | あり | v1.4 |
| `ResourceLabelContent`（resourceLabelContent） | `Func<ResourceLabelInfo, string>` | `null`（リソースの `Title`） | リソースの見出しの文字を返す関数です。`null` を返すと `Title` が使われます | なし | v1.4 |
| `ResourcesInitiallyExpanded`（resourcesInitiallyExpanded） | `bool` | `true` | リソースのタイムラインで、子を持つリソースを最初から開いておきます。リソースごとの `Expanded` があれば、そちらが優先されます | あり | v1.4 |

### 操作

クリック、ドラッグ、リサイズ、範囲選択の使い方は [操作](interaction.md) を見てください。

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `Editable`（editable） | `bool` | `false` | イベントをドラッグで動かし、端をドラッグして長さを変えられるようにします | あり（v1.1 から） | v1.0 |
| `EventStartEditable`（eventStartEditable） | `bool?` | `null`（`Editable` に従う） | イベントをドラッグで動かせるかどうかです | なし | v1.0 |
| `EventDurationEditable`（eventDurationEditable） | `bool?` | `null`（`Editable` に従う） | イベントの長さを変えられるかどうかです | なし | v1.0 |
| `EventResizableFromStart`（eventResizableFromStart） | `bool` | `false` | イベントの始まりの側からも長さを変えられるようにします | あり（v1.1 から） | v1.0 |
| `EventDragMinDistance`（eventDragMinDistance） | `double` | `5` | イベントの上でボタンを押してから、この距離（ピクセル）を動かすとドラッグになります。それより短ければクリックです | なし | v1.0 |
| `Selectable`（selectable） | `bool` | `false` | 日や時間をドラッグして範囲を選択できるようにします。リストでは選択できません | あり（v1.1 から） | v1.0 |
| `SelectMinDistance`（selectMinDistance） | `double` | `5` | この距離（ピクセル）を動かすと範囲選択になります | なし | v1.0 |
| `SelectBackgroundColor`（selectBackgroundColor） | `string` | `null`（テーマのイベントの色） | 選択した範囲の色です | あり（v1.1 から。WinForms は `Color`） | v1.0 |
| `SnapDuration`（snapDuration） | `CalendarDuration?` | `null`（`SlotDuration` と同じ） | 時刻のあるビューで、ドラッグ・リサイズ・選択が動く時間の刻みです | なし | v1.0 |
| `DragConstraint`（dragConstraint） | `Func<EventChangeEventArgs, bool>` | `null` | ドラッグ中の位置ごとに呼ばれ、`false` を返すとその位置には動かせません | なし | v1.0 |
| `ResizeConstraint`（resizeConstraint） | `Func<EventChangeEventArgs, bool>` | `null` | リサイズ中の長さごとに呼ばれ、`false` を返すとその長さにはできません | なし | v1.0 |
| `SelectConstraint`（selectConstraint） | `Func<SelectEventArgs, bool>` | `null` | 選択中の範囲ごとに呼ばれ、`false` を返すとその範囲は選択できません | なし | v1.0 |
| `UnselectAuto`（unselectAuto） | `bool` | `true` | カレンダーのほかの場所をクリックしたときに、選択を解除します | あり（v1.1 から） | v1.0 |
| `DragScroll`（dragScroll） | `bool` | `true` | ドラッグ中にポインターが端に近づいたら、自動でスクロールします | あり（v1.1 から） | v1.0 |
| `Pointer`（pointer） | `bool` | `false` | 時刻のあるビューで、ポインターの下の時刻に目印を表示します | あり（v1.1 から） | v1.0 |

### ロケールと書式

書式の変え方は [見た目のカスタマイズ](appearance.md) を見てください。既定値の例は、英語（en-US）と日本語（ja-JP）のものです。

| 名前 | 型 | 既定値 | 説明 | コントロールのプロパティ | 対応バージョン |
|---|---|---|---|---|---|
| `Culture`（locale） | `CultureInfo` | `null`（アプリの現在のカルチャ） | 文言と日付の書式に使うカルチャです。文言は英語と日本語を内蔵しています | あり（XAML とデザイナーでは `"ja-JP"` のような名前） | v1.0 |
| `TitleFormat`（titleFormat） | `DateFormat` | ビュー別。月は年月（「December 2026」「2026年12月」）、週は期間（「Dec 6 – 12, 2026」「2026年12月6日～12日」）、日は年月日、年は年 | ツールバーのタイトルの書式です。表示している期間の最初の日と最後の日に適用されます | なし | v1.0 |
| `DayHeaderFormat`（dayHeaderFormat） | `DateFormat` | ビュー別。週は短い曜日と月日（「Thu, 12/10」「12/10(木)」）、月表示は短い曜日、日表示は長い曜日、タイムラインの月・年表示は日と短い曜日 | 日グリッド、時間グリッド、タイムラインの日付見出しの書式です | なし | v1.0 |
| `DayCellFormat`（dayCellFormat） | `DateFormat` | 日（「10」「10日」） | 日グリッドのセルの日付の書式です | なし | v1.0 |
| `DayPopoverFormat`（dayPopoverFormat） | `DateFormat` | 年月日（「December 10, 2026」「2026年12月10日」） | 「+N more」で開く一覧のタイトルの書式です | なし | v1.0 |
| `EventTimeFormat`（eventTimeFormat） | `DateFormat` | 時刻（「10:00 AM」「10:00」） | イベントの時刻の書式です。終わりの時刻も表示するときは、期間として適用されます | なし | v1.0 |
| `SlotLabelFormat`（slotLabelFormat） | `DateFormat` | 時刻（「10:00 AM」「10:00」） | 時間グリッドとタイムラインの時刻のラベルの書式です | なし | v1.0 |
| `ListDayFormat`（listDayFormat） | `DateFormat` | 長い曜日（「Thursday」「木曜日」） | リストの日付見出しの、左側の文字の書式です | なし | v1.0 |
| `ListDaySideFormat`（listDaySideFormat） | `DateFormat` | 年月日（「December 10, 2026」「2026年12月10日」） | リストの日付見出しの、右側の文字の書式です | なし | v1.0 |
| `MonthHeaderFormat`（monthHeaderFormat） | `DateFormat` | 月（「December」「12月」） | タイムラインの月・年表示の、月の段の書式です | なし | v1.4 |

### 一覧にないもの

- **テーマ**: 色の組み合わせは、コントロールの `CalendarTheme` プロパティで設定します。オプションではありません。[見た目のカスタマイズ](appearance.md)
- **通知**: `EventClick`、`DateClick`、`DatesSet` などは、コントロールと `Engine` の通知（.NET のイベント）です。[操作](interaction.md)、[ビューとナビゲーション](views.md)
- **大きさ**: カレンダーの高さや幅は、ほかのコントロールと同じく、各 UI のレイアウト（`Height`、`Dock` など）で決めます。

参考にした EventCalendar のオプションのうち、どれに対応しているかは
[オプション対応表](../spec/02-api.md) の「6. オプション対応表」にまとめてあります。

## 関連ページ

- [イベント（予定）](events.md)
- [ビューとナビゲーション](views.md)
- [操作](interaction.md)
- [見た目のカスタマイズ](appearance.md)
- [リソース](resources.md)
- [UI デザイナー](designer.md)
- [UI による違い](ui-differences.md)
