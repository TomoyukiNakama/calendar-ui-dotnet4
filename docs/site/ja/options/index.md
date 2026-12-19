# オプションの設定方法

カレンダーの表示と動作は、すべて **オプション** で決まります。どのビューを表示するか、週を何曜日から始めるか、イベントをドラッグできるか、日付をどう書くか、といったことです。このページでは、オプションの設定方法、値が決まる順序、そしてすべてのオプションの一覧を説明します。

オプションの型（`CalendarOptionKeys`、`CalendarDuration`、`DateFormat` など）は名前空間 `CalendarUI` にあります。ファイルの先頭に `using CalendarUI;` を書いてください。この章の例では、`calendar` はコントロール（Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl`）、`engine` は `calendar.Engine` です。

## 設定する 3 つの方法

| 方法 | 使いどころ |
|---|---|
| コントロールのプロパティ、または XAML の属性 | よく使うオプション。XAML やデザイナーで設定できます |
| `Engine.SetOption` / `Engine.SetOptions` | すべてのオプション。コードから設定します |
| ビュー別のオプション（`Views`） | あるビューのときだけ使う値 |

どの方法で設定しても、表示はすぐに更新されます。

### コントロールのプロパティと XAML の属性

オプションのおよそ半分は、コントロールのプロパティにもなっています。名前は 3 つの UI で同じです。プロパティがあるかどうかは、各オプションの節に書いてあります。

::: code-group

```csharp [Avalonia]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = "#0984E3";
```

```csharp [WinForms]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = Color.FromArgb(0x09, 0x84, 0xE3);   // System.Drawing.Color
```

```csharp [WPF]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = "#0984E3";
```

:::

Avalonia と WPF では、同じプロパティを XAML の属性として書けます。WinForms では、デザイナーのプロパティ グリッドに表示されます（[デザイナー](../more/designer.md)）。

::: code-group

```xml [Avalonia (.axaml)]
<!-- xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

```xml [WPF (.xaml)]
<!-- xmlns:cal="urn:calendarui-wpf" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

:::

コントロールのプロパティの型は、オプションの型より簡単なものになっていることがあります。

| オプションの型 | コントロールのプロパティの型 |
|---|---|
| `CalendarDuration`（`SlotDuration`、`SlotMinTime`、`SlotMaxTime`、`ScrollTime`） | `TimeSpan`。XAML では `"08:00:00"` |
| 色の `string`（`EventColor`、`EventTextColor`、`SelectBackgroundColor`） | Avalonia・WPF は `string`（`"#0984E3"`）。WinForms は `System.Drawing.Color`（`Color.Empty` は「指定なし」） |
| 文言の `string`（`AllDayContent`、`NoEventsContent`） | `string`。空文字は内蔵の文言 |
| `HeaderToolbar` | `HeaderToolbar`。XAML とデザイナーでは `"左 \| 中央 \| 右"` の文字列 |
| `CultureInfo`（`Culture`） | `CultureInfo`。XAML とデザイナーでは `"ja-JP"` のようなカルチャ名 |
| `Events`、`Resources` | `Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）と、`CalendarResources`（3 つとも）。任意の `IEnumerable<T>` を渡せ、`ObservableCollection<T>` なら変更に追従します |

UI による名前や型の違いは、[UI による違い](../more/ui-differences.md) にまとめてあります。

### Engine.SetOption と Engine.SetOptions

`calendar.Engine`（`CalendarEngine`）は、3 つの UI に共通の本体です。すべてのオプションをここから設定でき、書き方は 3 つの UI で同じです。

`SetOption` は、オプションを 1 つ設定します。どのオプションかは `CalendarOptionKeys` のフィールドで指定するので、値の型が合わないとコンパイル エラーになります。

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

`SetOptions` は、いくつかのオプションをまとめて設定します。表示の更新は、最後に 1 回だけ行われます。

```csharp
engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
    o.DayMaxEvents = true;
});
```

`o` は `CalendarOptions` です。オプションごとに、`CalendarOptionKeys` のフィールドと同じ名前のプロパティを持っています。

### ビュー別のオプション（Views）

「週の時間グリッドだけ 15 分刻みにする」のように、あるビューのときだけ値を使うには、`Views[ビュー名]` に設定します。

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

組み込みのビューにない名前を使うと、独自のビューを定義できます。[`Duration`](date-navigation.md#duration) と、例の [独自のビュー](../examples/custom-view.md) を見てください。

## 値が決まる順序

カレンダーは、オプションごとに次の順で値を探し、最初に見つかったものを使います。

1. 今のビューのビュー別の値（`Views[ビュー名]` に設定したもの）
2. 全体の値（コントロールのプロパティ、`SetOption`、`SetOptions` で設定したもの）
3. 今のビューの既定値（節に「ビューごとの既定値」が書いてあるオプション）
4. オプションの既定値

知っておくとよい点が 3 つあります。

- **`SetOption` とコントロールのプロパティは、そのオプションのビュー別の値を消します。** 「すべてのビューでこの値を使う」という意味になるためです。ビュー別の値は、全体の値を設定した後で設定してください。`SetOptions` の中の代入（`o.Editable = true`）では、ビュー別の値は残ります。
- ビューごとに既定値が違うオプション（`TitleFormat`、`DayHeaderFormat`、`DisplayEventEnd`、`Duration`、`SlotDuration`）を全体に設定すると、**すべてのビューがその値になります**。特定のビューだけ変えたいときは、ビュー別に設定してください。
- `View` そのものは、ビュー別には設定できません。

## 値を読む・既定値に戻す

`GetOption` は、今のビューで実際に使われている値を返します。

```csharp
// 今のビューで実際に使われている値
CalendarDuration slot = engine.GetOption(CalendarOptionKeys.SlotDuration);
bool editable = engine.GetOption(CalendarOptionKeys.Editable);

// 既定値に戻す（そのオプションのビュー別の値も消える）
engine.ResetOption(CalendarOptionKeys.SlotDuration);
```

- `engine.Options` のプロパティ（`engine.Options.SlotDuration`）は、全体の値（設定していなければオプションの既定値）を返します。ビュー別の値とビューの既定値は含まれません。表示に使われている値を知りたいときは `GetOption` を使ってください。
- Avalonia と WPF では、`Engine` から設定した値は、同じ名前のコントロールのプロパティには反映されません（`View` だけは反映されます）。そうしたオプションは `GetOption` で読んでください。WinForms のプロパティは、常に今の値を返します。

## 値の型

### 時間の長さ

時刻（`SlotMinTime`）や長さ（`SlotDuration`、`DateIncrement`）は `CalendarDuration` です。`TimeSpan` はそのまま代入できます。`TimeSpan` では表せない月や年は、`CalendarDuration.FromMonths` / `FromYears` で作ります。詳しくは [時間の長さ](../reference/duration-object.md) を見てください。

### 日付の書式

書式のオプションは `DateFormat` です。.NET の書式文字列はそのまま代入でき、関数で作ることもできます。内蔵の書式は [`Culture`](locale-formats.md#culture) に合わせて変わります。詳しくは [日付の書式](../reference/date-format-object.md) を見てください。

### 色

色は文字列で、`"#RRGGBB"` の形か、`"red"` のような色の名前で書きます。`null` は「指定なし」で、次の候補（最後はテーマ）の色になります。色として読み取れない文字列も同じ扱いです。WinForms のコントロールのプロパティだけは `System.Drawing.Color` で、透明度（アルファ）は使われません。

```csharp
engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);        // TimeSpan はそのまま代入できる
    o.SlotMaxTime = CalendarDuration.Parse("26:00");   // "hh:mm"。24 時間を超えてもよい
    o.DateIncrement = CalendarDuration.FromDays(1);    // 日・週・月・年は From... で作る
    o.EventTimeFormat = "H:mm";                        // .NET の書式文字列はそのまま代入できる
    o.EventColor = "#0984E3";                          // 色は文字列
});
```

### 日時

日時は壁時計時刻（`Kind=Unspecified` の `DateTime`）で、タイムゾーンの変換はしません。例外として、`Kind=Utc` の `DateTime` と、`Z` やオフセットの付いた ISO 文字列は、PC のローカル時刻に変換されます。

## すべてのオプション

72 個のオプションを、アルファベット順に並べています。名前は、`CalendarOptionKeys` のフィールドと `CalendarOptions` のプロパティの名前です。

| オプション | グループ | 説明 |
|---|---|---|
| [`AllDayContent`](time-grid.md#alldaycontent) | 時間グリッド | 終日の段の見出しの文字 |
| [`AllDaySlot`](time-grid.md#alldayslot) | 時間グリッド | 終日の段を表示するかどうか |
| [`ButtonText`](view-toolbar.md#buttontext) | ビューとツールバー | ツールバーのボタンの文字 |
| [`Culture`](locale-formats.md#culture) | ロケールと書式 | 文言と日付の書式に使うカルチャ |
| [`CustomButtons`](view-toolbar.md#custombuttons) | ビューとツールバー | ツールバーに置く独自のボタン |
| [`Date`](date-navigation.md#date) | 日付と移動 | 表示する期間の基準になる日付 |
| [`DateIncrement`](date-navigation.md#dateincrement) | 日付と移動 | 前後ボタンで動く長さ |
| [`DatesAboveResources`](resources.md#datesaboveresources) | リソース | リソースの時間グリッドで、日付をリソースの上に並べる |
| [`DayCellFormat`](locale-formats.md#daycellformat) | ロケールと書式 | 日のセルの日付 |
| [`DayHeaderFormat`](locale-formats.md#dayheaderformat) | ロケールと書式 | 日付の見出し |
| [`DayMaxEvents`](day-grid.md#daymaxevents) | 日グリッド | セルに入る分だけ表示し、残りを「+N more」にまとめる |
| [`DayPopoverFormat`](locale-formats.md#daypopoverformat) | ロケールと書式 | 「+N more」のポップアップのタイトル |
| [`DisplayEventEnd`](events.md#displayeventend) | イベント | イベントの終わりの時刻を表示するかどうか |
| [`DragConstraint`](interaction.md#dragconstraint) | 操作 | ドラッグ中の位置を断る関数 |
| [`DragScroll`](interaction.md#dragscroll) | 操作 | ドラッグ中、端の近くで自動スクロールする |
| [`Duration`](date-navigation.md#duration) | 日付と移動 | 表示する期間の長さ |
| [`Editable`](interaction.md#editable) | 操作 | イベントをドラッグ・リサイズできる |
| [`EventBackgroundColor`](events.md#eventbackgroundcolor) | イベント | イベントの既定の背景色 |
| [`EventColor`](events.md#eventcolor) | イベント | イベントの既定の色 |
| [`EventContent`](events.md#eventcontent) | イベント | イベントに表示する文字を返す関数 |
| [`EventDragMinDistance`](interaction.md#eventdragmindistance) | 操作 | ドラッグが始まるまでに動かす距離 |
| [`EventDurationEditable`](interaction.md#eventdurationeditable) | 操作 | イベントをリサイズできる |
| [`EventFilter`](events.md#eventfilter) | イベント | イベントを隠す関数 |
| [`EventGap`](day-grid.md#eventgap) | 日グリッド | 積んだイベントの縦の間隔 |
| [`EventOrder`](events.md#eventorder) | イベント | イベントの並び順 |
| [`EventResizableFromStart`](interaction.md#eventresizablefromstart) | 操作 | 始まりの側からもリサイズできる |
| [`Events`](events.md#events) | イベント | 表示するイベント |
| [`EventSources`](events.md#eventsources) | イベント | 表示する期間のイベントを読み込むイベントソース |
| [`EventStartEditable`](interaction.md#eventstarteditable) | 操作 | イベントをドラッグで動かせる |
| [`EventTextColor`](events.md#eventtextcolor) | イベント | イベントの既定の文字色 |
| [`EventTimeFormat`](locale-formats.md#eventtimeformat) | ロケールと書式 | イベントの時刻 |
| [`FilterEventsWithResources`](resources.md#filtereventswithresources) | リソース | どのリソースにも属さないイベントを隠す |
| [`FilterResourcesWithEvents`](resources.md#filterresourceswithevents) | リソース | イベントのないリソースを隠す |
| [`FirstDay`](date-navigation.md#firstday) | 日付と移動 | 週の最初の曜日 |
| [`FlexibleSlotTimeLimits`](time-grid.md#flexibleslottimelimits) | 時間グリッド | 表示する時間帯を、イベントに合わせて広げる |
| [`HeaderToolbar`](view-toolbar.md#headertoolbar) | ビューとツールバー | ツールバーに並べるもの |
| [`HiddenDays`](date-navigation.md#hiddendays) | 日付と移動 | 表示しない曜日 |
| [`HighlightedDates`](date-navigation.md#highlighteddates) | 日付と移動 | 背景を強調する日付 |
| [`Icons`](view-toolbar.md#icons) | ビューとツールバー | 前後ボタンと開閉ボタンの記号 |
| [`LazyFetching`](events.md#lazyfetching) | イベント | 読み込み済みの範囲を読み込み直さない |
| [`ListDayFormat`](locale-formats.md#listdayformat) | ロケールと書式 | リストの日付見出しの左側の文字 |
| [`ListDaySideFormat`](locale-formats.md#listdaysideformat) | ロケールと書式 | リストの日付見出しの右側の文字 |
| [`MonthHeaderFormat`](locale-formats.md#monthheaderformat) | ロケールと書式 | タイムラインの見出しの月の段 |
| [`MoreLinkContent`](day-grid.md#morelinkcontent) | 日グリッド | 「+N more」の文字 |
| [`NoEventsClick`](list.md#noeventsclick) | リスト | 「予定はありません」の文字がクリックされたときの処理 |
| [`NoEventsContent`](list.md#noeventscontent) | リスト | イベントがないリストに表示する文字 |
| [`NowIndicator`](time-grid.md#nowindicator) | 時間グリッド | 現在時刻の線 |
| [`Pointer`](interaction.md#pointer) | 操作 | ポインターの下の時刻を示す目印 |
| [`ResizeConstraint`](interaction.md#resizeconstraint) | 操作 | リサイズ中の長さを断る関数 |
| [`ResourceLabelContent`](resources.md#resourcelabelcontent) | リソース | リソースの見出しの文字を返す関数 |
| [`Resources`](resources.md#resources) | リソース | リソースの一覧 |
| [`ResourcesInitiallyExpanded`](resources.md#resourcesinitiallyexpanded) | リソース | 子を持つリソースを最初から開いておく |
| [`ScrollTime`](time-grid.md#scrolltime) | 時間グリッド | 最初にスクロールしておく時刻 |
| [`Selectable`](interaction.md#selectable) | 操作 | 日や時間をドラッグで選択できる |
| [`SelectBackgroundColor`](interaction.md#selectbackgroundcolor) | 操作 | 選択範囲の色 |
| [`SelectConstraint`](interaction.md#selectconstraint) | 操作 | 選択中の範囲を断る関数 |
| [`SelectMinDistance`](interaction.md#selectmindistance) | 操作 | 範囲選択が始まるまでに動かす距離 |
| [`SlotDuration`](time-grid.md#slotduration) | 時間グリッド | 時間の枠 1 つの長さ |
| [`SlotEventOverlap`](time-grid.md#sloteventoverlap) | 時間グリッド | 時間が重なるイベントを重ねて表示する |
| [`SlotHeight`](time-grid.md#slotheight) | 時間グリッド | 時間の枠 1 つの高さ |
| [`SlotLabelFormat`](locale-formats.md#slotlabelformat) | ロケールと書式 | 時刻のラベル |
| [`SlotLabelInterval`](time-grid.md#slotlabelinterval) | 時間グリッド | 時刻のラベルを出す間隔 |
| [`SlotMaxTime`](time-grid.md#slotmaxtime) | 時間グリッド | 1 日のうち表示する最後の時刻 |
| [`SlotMinTime`](time-grid.md#slotmintime) | 時間グリッド | 1 日のうち表示する最初の時刻 |
| [`SlotWidth`](timeline.md#slotwidth) | タイムライン | タイムラインの時間の枠 1 つの幅 |
| [`SnapDuration`](interaction.md#snapduration) | 操作 | ドラッグ・リサイズ・選択が動く時間の刻み |
| [`TitleFormat`](locale-formats.md#titleformat) | ロケールと書式 | ツールバーのタイトル |
| [`UnselectAuto`](interaction.md#unselectauto) | 操作 | ほかの場所のクリックで選択を解除する |
| [`ValidRange`](date-navigation.md#validrange) | 日付と移動 | 移動と操作ができる日付の範囲 |
| [`View`](view-toolbar.md#view) | ビューとツールバー | 表示するビュー |
| [`WeekNumberContent`](day-grid.md#weeknumbercontent) | 日グリッド | 週番号の文字を返す関数 |
| [`WeekNumbers`](day-grid.md#weeknumbers) | 日グリッド | 週番号を表示する |

各節には、このライブラリが手本にした JavaScript のライブラリ EventCalendar での対応するオプション名も書いてあります。そちらを知っている方は参考にしてください。

## オプションではないもの

- **通知**: JavaScript のライブラリがコールバックのオプションとして受け取るもの（`eventClick`、`dateClick`、`datesSet`、`select`、`eventDrop` など）は、ここではコントロールと `Engine` の .NET のイベントです。このドキュメントでは「通知」と呼びます。[通知](../reference/notifications.md) を見てください。
- **メソッド**: 日付の移動、イベントの追加や変更などは [メソッド](../reference/methods.md) にあります。
- **テーマ**: カレンダーそのものの配色は、コントロールの `CalendarTheme` プロパティで設定します。オプションではありません。[テーマと見た目](../more/theming.md) を見てください。イベントを自分で描く方法（`CustomDrawEvent`）もそちらにあります。
- **大きさ**: カレンダーの高さと幅は、ほかのコントロールと同じく、それぞれの UI のレイアウト（`Height`、`Dock` など）で決まります。
- **フォント**: コントロールのフォントのプロパティ（Avalonia・WPF は `FontFamily` / `FontSize`、WinForms は `Font`）を使います。
