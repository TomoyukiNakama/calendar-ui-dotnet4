# ビューとナビゲーション

「ビュー」は、カレンダーの表示の種類です（月の表、週の時間割、予定のリストなど）。
このページでは、組み込みのビューとそれぞれに効くオプション、ビューの切り替え、日付の移動、ツールバーを説明します。

ビュー名の定数（`BuiltInViews`）やオプションの型は名前空間 `CalendarUI` にあります。コードの先頭に `using CalendarUI;` を書いてください。
`calendar` は、Avalonia と WPF では `EventCalendar`、WinForms では `EventCalendarControl` です。
このページのプロパティ・メソッド・通知は、3 つの UI で同じ名前です。

## 最小の例

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // "timeGridWeek" と書いても同じ
```

Avalonia と WPF では、XAML の属性でも指定できます。

```xml
<cal:EventCalendar x:Name="Calendar" View="timeGridWeek" />
```

## 組み込みのビュー

`View` に設定する名前と、表示される内容です。名前は大文字・小文字を区別します。`BuiltInViews` に同じ名前の定数があります
（`"dayGridMonth"` は `BuiltInViews.DayGridMonth`）。

| ビュー名 | 表示 | 期間 | 対応バージョン |
|---|---|---|---|
| `dayGridMonth` | 月の表。1 日が 1 つのセルで、イベントはセルの中に積まれます。前後の月の日も含めて、週単位で表示します | 1 か月 | v1.0 |
| `dayGridWeek` | 1 週間分のセルを横に 1 行で並べます | 1 週間 | v1.0 |
| `dayGridDay` | 1 日分のセル 1 つ | 1 日 | v1.0 |
| `timeGridWeek` | 週の時間割。1 日が 1 列で、時刻が縦に進みます。上に終日イベントの段があります | 1 週間 | v1.0 |
| `timeGridDay` | 1 日の時間割 | 1 日 | v1.0 |
| `listDay` / `listWeek` / `listMonth` / `listYear` | 期間内のイベントを、日ごとの見出しの下にリストで並べます | 1 日 / 1 週間 / 1 か月 / 1 年 | v1.0 |
| `timelineDay` / `timelineWeek` | 時刻が横に進むタイムライン。横にスクロールします | 1 日 / 1 週間 | v1.4 |
| `timelineMonth` / `timelineYear` | 1 日が 1 列のタイムライン。年表示には月の段が付きます | 1 か月 / 1 年 | v1.4 |
| `resourceTimeGridDay` / `resourceTimeGridWeek` | リソース（会議室・担当者など）ごとに列を分けた時間割 | 1 日 / 1 週間 | v1.4 |
| `resourceTimelineDay` / `resourceTimelineWeek` / `resourceTimelineMonth` / `resourceTimelineYear` | リソースごとに行を分けたタイムライン | 1 日 / 1 週間 / 1 か月 / 1 年 | v1.4 |

何も設定しないときのビューは `dayGridMonth` です。

以下、ビューの種類ごとに、よく使うオプションを挙げます。型と既定値は [オプション](options.md) の一覧にあります。
「プロパティ」と書いたものはコントロールのプロパティで、それ以外は `calendar.Engine.SetOption` / `SetOptions` で設定します。

### 日グリッド（dayGridMonth / dayGridWeek / dayGridDay）

- イベントの行は、中のイベントの数に合わせて高くなります。表示しきれないときは、全体が縦にスクロールします。
- `DayMaxEvents`（プロパティ）を `true` にすると、セルの高さをそろえ、入りきらないイベントを「+N more」にまとめます（下の「入りきらないイベント」）。
- `WeekNumbers`（プロパティ）で週番号を表示します。文字は `WeekNumberContent` で変えられます。
- イベントの時刻は、始まりだけが表示されます（`DisplayEventEnd` の既定値が `false`）。
- 月表示では、ほかの月の日は薄く表示されます。
- 書式: `DayHeaderFormat`（曜日の見出し）、`DayCellFormat`（セルの日付）。

### 時間グリッド（timeGridWeek / timeGridDay）

時刻のあるイベントは時刻の位置に、終日イベントは上の「終日」の段に表示されます。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
calendar.SlotDuration = TimeSpan.FromMinutes(15);   // 15 分刻み
calendar.SlotMinTime = TimeSpan.FromHours(8);       // 8:00 から
calendar.SlotMaxTime = TimeSpan.FromHours(20);      // 20:00 まで
calendar.ScrollTime = TimeSpan.FromHours(9);        // 最初は 9:00 の位置までスクロール
calendar.NowIndicator = true;                       // 現在時刻の線
```

プロパティにないオプションも含めて、`Engine` からまとめて設定することもできます。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);        // 15 分刻み
    o.SlotLabelInterval = TimeSpan.FromHours(1);      // 時刻のラベルは 1 時間ごと
    o.SlotMinTime = TimeSpan.FromHours(8);            // 8:00 から
    o.SlotMaxTime = TimeSpan.FromHours(20);           // 20:00 まで
    o.ScrollTime = TimeSpan.FromHours(9);             // 最初は 9:00 の位置までスクロール
    o.NowIndicator = true;                            // 現在時刻の線
    o.AllDaySlot = false;                             // 終日の段を出さない
});
```

| オプション | 効果 |
|---|---|
| `SlotDuration`（プロパティ） | 時間の枠 1 つの長さ（既定 30 分） |
| `SlotHeight`（プロパティ） | 枠 1 つの高さ（既定 24） |
| `SlotLabelInterval` | 時刻のラベルを出す間隔 |
| `SlotMinTime` / `SlotMaxTime`（プロパティ） | 表示する時間帯（既定 0:00〜24:00）。`SlotMaxTime` を 24 時間より大きくすると（`TimeSpan.FromHours(26)`）、翌日の 2:00 までを同じ列に表示します |
| `FlexibleSlotTimeLimits` | 時間帯の外にイベントがあるとき、そのイベントが見えるように時間帯を自動で広げます |
| `ScrollTime`（プロパティ） | 最初にスクロールしておく時刻（既定 6:00） |
| `NowIndicator`（プロパティ） | 現在時刻の線 |
| `AllDaySlot` / `AllDayContent`（プロパティ） | 終日の段を表示するかどうか / その見出しの文字 |
| `SlotEventOverlap`（プロパティ） | 時間が重なるイベントを、少し重ねて表示するか（既定）、重ねずに幅を分けるか |
| `DisplayEventEnd` | イベントの時刻に終わりも表示するか（既定 `true`） |

- `ScrollTime` は、ビューを切り替えたとき、表示する期間が変わったとき、`ScrollTime` を変えたときに適用されます。
- 終日の段には `DayMaxEvents` は効きません。イベントの数に合わせて段が高くなります。
- 書式: `DayHeaderFormat`（日付の見出し）、`SlotLabelFormat`（時刻のラベル）、`EventTimeFormat`（イベントの時刻）。

### リスト（listDay / listWeek / listMonth / listYear）

- イベントのある日だけ、日付の見出しとイベントの行が表示されます。行には、色の印、時刻、タイトルが並びます。
- 日をまたぐイベントは、それぞれの日に表示されます。
- 期間内にイベントが 1 つもないときは、中央に文字が表示されます。文字は `NoEventsContent`（プロパティ）で変えられます。
  クリックされたときの処理は `NoEventsClick` で受け取ります。

  ```csharp
  calendar.Engine.SetOptions(o =>
  {
      o.NoEventsContent = "この期間の予定はありません";
      o.NoEventsClick = view => Debug.WriteLine(view.Title + " には予定がありません");
  });
  ```

- リストでは、範囲選択（`Selectable`）はできません。
- 書式: `ListDayFormat`（見出しの左側）、`ListDaySideFormat`（見出しの右側）、`EventTimeFormat`。

### タイムライン（timelineDay / timelineWeek / timelineMonth / timelineYear）

v1.4 から使えます。時間を横に並べ、イベントを横長の帯で表示します。

```csharp
calendar.View = BuiltInViews.TimelineWeek;
calendar.SlotWidth = 40;   // 時間の枠 1 つの幅（既定 32）
```

- **日・週表示**: 時間の枠（`SlotDuration`、既定 30 分）が、`SlotWidth`（プロパティ）の幅で横に並びます。入りきらない分は横にスクロールします。
  最初は `ScrollTime`（既定 6:00）の位置まで横にスクロールします。表示する時間帯は `SlotMinTime` / `SlotMaxTime` で絞れます。
  `SlotLabelInterval`、`FlexibleSlotTimeLimits`、`NowIndicator` も時間グリッドと同じように効きます。
- **月・年表示**: 1 日が 1 列で、表示幅に合わせて広がります（幅が足りないときは横にスクロールします）。年表示には、月の段が付きます
  （書式は `MonthHeaderFormat`）。現在時刻の線は表示されません。
- 時間が重なるイベントは下に積まれ、行が高くなります。
- `WeekNumbers` を `true` にすると、見出しに週の段が付きます（表示がちょうど 1 週間のときは付きません）。
- イベントの時刻は、始まりだけが表示されます（`DisplayEventEnd` の既定値が `false`）。
- WinForms では、Shift キーを押しながらホイールを回すと横にスクロールします。

### リソースのビュー（resourceTimeGrid… / resourceTimeline…）

v1.4 から使えます。イベントを、属するリソース（会議室・担当者など）ごとの列や行に分けて表示します。
リソースを使うビューなので、先にリソースを渡しておきます。リソースの渡し方と、リソースに関するオプションは [リソース](resources.md) を見てください。

時間に関するオプションは、`resourceTimeGrid…` では時間グリッドと、`resourceTimeline…` ではタイムラインと同じです。

## ビューを切り替える

`View` プロパティに名前を設定します。利用者は、ツールバーに置いたビューのボタンで切り替えられます（下の「ツールバー」）。

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // "timeGridWeek" と書いても同じ
```

- 知らない名前を設定すると `InvalidOperationException` になります。
- ツールバーのボタンで切り替わったときも、`View` プロパティは新しい名前になります。
- ビューを切り替えても、基準の日付は変わりません。月表示で 12 月を見ているときに週表示に切り替えると、基準の日付を含む週が表示されます。

今の表示の状態は `calendar.Engine` から読めます。

```csharp
DateTime date = engine.Date;                 // 基準の日付（0 時）
CalendarView view = engine.View;             // 今のビュー
Debug.WriteLine(view.Type);                  // "dayGridMonth"
Debug.WriteLine(view.Title);                 // "December 2026"
Debug.WriteLine(view.CurrentStart + " - " + view.CurrentEnd);   // その月（終わりは翌月 1 日）
Debug.WriteLine(view.ActiveStart + " - " + view.ActiveEnd);     // 実際に表示している範囲（前後の月の日を含む）
```

`engine` は `calendar.Engine` です。終わりの日時（`CurrentEnd`、`ActiveEnd`）は、その日時を含みません。

## 日付を移動する

カレンダーは「基準の日付」を 1 つ持っていて、その日を含む期間（月表示ならその月）を表示します。最初の基準の日付は今日です。

```csharp
calendar.Next();                              // 次の期間へ（月表示なら翌月）
calendar.Prev();                              // 前の期間へ
calendar.GotoToday();                         // 今日へ
calendar.GotoDate(new DateTime(2027, 4, 1));  // 指定した日を含む期間へ

DateTime current = calendar.Engine.Date;      // 今の基準の日付
```

- 起動時に表示する日を決めるには、`GotoDate` を呼ぶか、オプション `Date` を設定します。

  ```csharp
  calendar.Engine.SetOption(CalendarOptionKeys.Date, new DateTime(2026, 12, 1));
  ```

- 最初の基準の日付は、カレンダーを作った時点の今日です。アプリを日をまたいで動かし続けても、基準の日付は自動では進みません。
- 日時は壁時計時刻です。タイムゾーンの変換はしません（[イベント](events.md) の「日時の扱い」）。

### 移動に関するオプション

```csharp
calendar.Engine.SetOptions(o =>
{
    o.FirstDay = DayOfWeek.Monday;                                       // 週を月曜から始める
    o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };       // 土日を表示しない
    o.DateIncrement = CalendarDuration.FromDays(1);                      // 前後ボタンで 1 日ずつ動かす
    o.ValidRange = new ValidRange(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31));   // 2026 年の中だけ
});
```

| オプション | 効果 |
|---|---|
| `FirstDay`（プロパティ） | 週の最初の曜日です（既定は日曜）。月表示の列の並びと、週表示の始まりが変わります |
| `HiddenDays` | 表示しない曜日です。その曜日の列がなくなり、`Next()` / `Prev()` もその曜日を飛ばします |
| `DateIncrement` | `Next()` / `Prev()` と前後ボタンで動く長さです。設定しないと、ビューの期間（月表示なら 1 か月）だけ動きます |
| `ValidRange` | 移動と操作ができる日付の範囲です。開始・終了のどちらかを `null` にすると、その側は制限なしです。終了の日は範囲に含みます |
| `HighlightedDates` | 強調して表示する日付です（祝日など） |

`ValidRange` を設定すると、次のようになります。

- 範囲の外の日は、無効の表示になります。クリック・選択・ドラッグの対象になりません。
- 移動先に表示される日がすべて範囲の外になるとき、ツールバーの前後ボタンと今日ボタンは押せなくなります。
- `Next()`、`Prev()`、`GotoDate()` をコードから呼んだ場合は制限されません。必要なら呼ぶ側で確かめてください。

## 表示期間が変わったことを知る（DatesSet）

表示している期間が変わると、`DatesSet` が通知されます。その期間のデータを読み込む、タイトルを別の場所に表示する、といった処理に使えます。

```csharp
calendar.DatesSet += (sender, e) =>
{
    // e.Start 以上、e.End 未満が表示されている
    Debug.WriteLine(e.View.Type + ": " + e.Start + " - " + e.End + " / " + e.View.Title);
};
```

| プロパティ | 内容 |
|---|---|
| `Start` | 表示している最初の日 |
| `End` | 表示している最後の日の翌日（この日時は含みません） |
| `StartStr` / `EndStr` | `Start` / `End` を `"2026-11-29T00:00:00"` の形にした文字列 |
| `View` | 今のビュー（`Type`、`Title`、`CurrentStart`、`CurrentEnd`、`ActiveStart`、`ActiveEnd`） |

- 最初の通知は、コントロールが画面に表示されたときです。その後は、表示している範囲が変わるたびに通知されます。
- **表示している範囲が同じなら通知されません。** たとえば `timeGridWeek` から `listWeek` に切り替えても、同じ週なら通知されません。
- 月表示の `Start` / `End` は、前後の月の日を含みます（2026 年 12 月を日曜始まりで表示すると、`Start` は 11 月 29 日、`End` は 1 月 3 日）。
  その月だけの範囲は `e.View.CurrentStart` / `e.View.CurrentEnd` で分かります。
- 表示期間ごとにイベントを読み込む場合は、イベントソースを使うと、この通知を使わずに済みます（[イベント](events.md)）。

## ツールバー

カレンダーの上に、タイトルとボタンを並べたツールバーが表示されます。並べるものは `HeaderToolbar` で決めます。

ツールバーは「左」「中央」「右」の 3 つの部分に分かれています。それぞれに、置くものの名前を書きます。

**Avalonia**

```xml
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

**WinForms**

デザイナーのプロパティ グリッドで、`HeaderToolbar` に `prev,next today | title | dayGridMonth,timeGridWeek,listWeek` と入力します。

**WPF**

```xml
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

コードからは、3 つの UI とも同じ書き方です。

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listWeek");

// 文字列形式から作る
calendar.HeaderToolbar = HeaderToolbar.Parse("prev,next today | title | dayGridMonth,timeGridWeek,listWeek");

// ツールバーを出さない
calendar.HeaderToolbar = HeaderToolbar.None;
```

### 書き方

- 文字列形式は `"左 | 中央 | 右"` です。`|` で 3 つの部分を区切ります。後ろの部分は省略できます（`"title"` は左にタイトルだけ）。
- 1 つの部分の中では、**空白**で区切ると離れて並び、**コンマ**で区切るとつながったボタンのグループになります。
  `"prev,next today"` は、「前」「次」がつながったグループと、少し離れた「今日」ボタンです。
- 既定値は、左が `title`、中央がなし、右が `today prev,next` です。

置けるものの名前です。

| 名前 | 内容 |
|---|---|
| `title` | タイトル（表示している期間。「December 2026」など）。ボタンではなく文字です |
| `prev` / `next` | 前 / 次の期間へ移動するボタン |
| `today` | 今日へ移動するボタン。今日がすでに表示されているときは押せません |
| ビュー名（`dayGridMonth` など） | そのビューに切り替えるボタン。今のビューのボタンは押された状態で表示されます |
| `CustomButtons` に登録した名前 | 自分で追加したボタン（下の「ボタンを追加する」） |

どれにも当てはまらない名前は、無視されます。

ツールバーを使わず、自分のボタンから操作することもできます。`HeaderToolbar.None` を設定し、`Next()`、`Prev()`、`GotoToday()`、`View` を自分のボタンから呼びます。
タイトルの文字は `calendar.Engine.View.Title` で取れます。

### ボタンの文字を変える（ButtonText）

ビューのボタンの文字は、既定ではそのビューの期間の名前です（「Month」「Week」「Day」「Year」。日本語では「月」「週」「日」「年」）。
そのため、`timeGridWeek` と `listWeek` と `timelineWeek` のように期間が同じビューを並べると、どれも「Week」になります。
`ButtonText` で、名前ごとに文字を付けてください。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    [BuiltInViews.DayGridMonth] = "月",
    [BuiltInViews.TimeGridWeek] = "週",
    [BuiltInViews.ListWeek] = "リスト",
    [BuiltInViews.TimelineWeek] = "タイムライン",
    ["today"] = "今日へ",
});
```

- キーは、ビュー名のほかに `today`、`prev`、`next`（前後ボタンのツールチップ）、`close`（「+N more」の一覧を閉じるボタン）があります。
- 書かなかった名前は、組み込みの文言のままです。
- `ButtonText` を設定し直すと、前に設定した辞書は丸ごと置き換わります。変えたい文字は、1 つの辞書にまとめて設定してください。
- `Dictionary<string, string>` は `using System.Collections.Generic;` にあります。

前後ボタンの「‹」「›」は `Icons` で変えられます。言語の切り替え（`Culture`）とあわせて、[見た目のカスタマイズ](appearance.md) を見てください。

### ボタンを追加する（CustomButtons）

`CustomButtons` に名前を付けてボタンを登録し、その名前を `HeaderToolbar` に書きます。

```csharp
calendar.Engine.SetOptions(o =>
{
    o.CustomButtons = new Dictionary<string, CustomButton>
    {
        ["add"] = new CustomButton("追加", () => Debug.WriteLine("追加ボタンが押されました")),
    };
    o.HeaderToolbar = new HeaderToolbar("prev,next today add", "title", "dayGridMonth,timeGridWeek");
});
```

- `new CustomButton(文字, 押されたときの処理, 押された状態で表示するか)` です。2 番目と 3 番目は省略できます。
- ボタンの文字や状態を後から変えるときは、新しい辞書で `CustomButtons` を設定し直します。
- ビュー名と同じ名前で登録すると、自分のボタンが優先されます。

## 自分のビューを定義する

組み込みのビューを元に、期間やオプションを変えたビューを、別の名前で定義できます。
`Views[新しい名前]` の `Type` に元にするビューを設定し、変えたいオプションを設定します。

```csharp
calendar.Engine.SetOptions(o =>
{
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;            // 元にする組み込みビュー
    fourDays.Duration = CalendarDuration.FromDays(4);    // 4 日分を表示
    o.ButtonText = new Dictionary<string, string> { ["fourDays"] = "4 日" };
    o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays");
});
calendar.View = "fourDays";
```

- 定義したビューは、組み込みのビューと同じように、`View` に設定したり、ツールバーに置いたりできます。
- 元にしたビューの既定値（書式など）を引き継ぎます。`Duration` 以外のオプションは `fourDays.Set(CalendarOptionKeys.…, 値)` で設定します。
- `View` に設定するのは、**定義した後**にしてください。定義する前の名前を設定すると `InvalidOperationException` になります。
  XAML の `View` 属性には書かず、上の例のようにコードから設定します。
- 表示の種類（日グリッド、時間グリッド、リスト、タイムライン）は、元にしたビューで決まります。新しい種類の表示を作ることはできません。

組み込みのビューのオプションをそのビューだけ変える方法（`Views[BuiltInViews.TimeGridWeek]` に設定する）は、[オプション](options.md) の「ビュー別のオプション」を見てください。

## 入りきらないイベント（+N more）

日グリッドで `DayMaxEvents`（プロパティ）を `true` にすると、セルに入りきらないイベントが隠れ、セルの下に「+N more」（日本語では「他 N 件」）が表示されます。
利用者がそれを押すと、その日のイベントの一覧が小さなポップアップで開きます。

```csharp
calendar.DayMaxEvents = true;

calendar.OpenPopup(new DateTime(2026, 12, 17));   // その日のポップアップを開く
DateTime? open = calendar.PopupDate;              // 開いている日（なければ null）
calendar.ClosePopup();
```

- `OpenPopup` は、その日が表示されていないときは何もしません。
- 「+N more」の文字は `MoreLinkContent` で変えられます。

  ```csharp
  calendar.Engine.SetOptions(o =>
  {
      o.DayMaxEvents = true;
      o.MoreLinkContent = count => "ほか " + count + " 件";
  });
  ```

- ポップアップのタイトルの書式は `DayPopoverFormat`、閉じるボタンの文言は `ButtonText` の `close` です。
- `DayMaxEvents` が `false`（既定）のときは、イベントは隠れず、行が高くなります。

## 現在時刻の線（NowIndicator）

`NowIndicator`（プロパティ）を `true` にすると、現在時刻の位置に線が表示されます。

- 時間グリッドでは、今日の列に横線が引かれます。
- タイムラインの日・週表示では、縦線が引かれます。
- 日グリッド、リスト、タイムラインの月・年表示には表示されません。
- 線の位置は、時間の経過に合わせて自動で更新されます。
- 時刻は PC のローカル時刻です。

## 関連ページ

- [オプション](options.md): 全オプションの型と既定値、ビュー別のオプション
- [イベント（予定）](events.md): イベントの渡し方、イベントソース
- [リソース](resources.md): リソースのビュー
- [操作](interaction.md): クリック、ドラッグ、範囲選択
- [見た目のカスタマイズ](appearance.md): 書式、言語、文言、テーマ
- [UI デザイナー](designer.md): デザイナーでの `View` や `HeaderToolbar` の設定
