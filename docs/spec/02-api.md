# 02. 公開 API

参照: `refs/calendar/packages/core/types/index.d.ts`, `refs/calendar/docs/src/content/docs/{options,methods}/`

## 1. 命名・変換規則

| 参照（JS） | C# |
|---|---|
| オプション `camelCase` | プロパティ `PascalCase`（例 `dayMaxEvents` → `DayMaxEvents`） |
| 通知コールバック（`eventClick`, `datesSet` …） | .NET イベント（`EventClick`, `DatesSet`）、引数は `XxxEventArgs` |
| 値を返すコールバック（`eventFilter`, `eventOrder`, `dragConstraint` …） | `Func<…>` 型のオプション |
| `Content`（文字列/HTML/DOM） | 文字列 + UI 別のテンプレート（Avalonia: `DataTemplate`、WinForms: 描画イベント）。HTML は非対応 |
| `Intl.DateTimeFormatOptions` | `DateFormat`（.NET 書式文字列 or `Func<DateTime,string>`）。`07` 章参照 |
| `DurationInput`（`'01:30'`, 秒数, オブジェクト） | `CalendarDuration`（`Parse("01:30:00")`, `FromSeconds`, `FromDays` …、`TimeSpan` から暗黙変換） |
| `Date` / ISO 文字列 | `DateTime`（`Kind=Unspecified` の壁時計時刻） |
| `jsEvent` / `el` / `dayEl` | 省略。代わりに `PointerPosition`（コントロール座標）と `Bounds` を渡す |
| メソッドチェーン（`return Calendar`） | `void`（チェーンしない） |

## 2. データモデル（Core）

```csharp
public sealed class CalendarEvent            // 参照 Calendar.Event（正規化済み）
{
    string Id;  DateTime Start;  DateTime End;  bool AllDay;
    string Title;
    IReadOnlyList<string> ResourceIds;       // リソース系ビューで使う（11 章）
    bool? Editable, StartEditable, DurationEditable;
    EventDisplay Display;                    // Auto | Background | (内部用: Ghost, Preview, Pointer)
    string? LayoutGroup;
    string? BackgroundColor, TextColor;      // "#RRGGBB" / 名前色。UI 層で解釈
    IReadOnlyList<string> ClassNames;        // Avalonia: Classes に付与 / WinForms: 描画引数で参照可
    IDictionary<string, object?> ExtendedProps;
}

public sealed class EventInput               // 参照 Calendar.EventInput（利用者入力）
{
    object? Id;  DateTime Start;  DateTime? End;  bool? AllDay;  string? Title;
    bool? Editable, StartEditable, DurationEditable;
    IEnumerable<string>? ResourceIds;  EventDisplay? Display;  string? LayoutGroup;
    string? Color, BackgroundColor, TextColor;  IEnumerable<string>? ClassNames;
    IDictionary<string, object?>? ExtendedProps;
}
```

正規化規則（`lib/events.js` `createEvents` と同一）:
- `Id` 省略時は `"{generated-N}"`。
- `AllDay` 省略時は **false**（参照で JS `Date` を渡した場合と同じ。0 時ちょうどでも終日にはならない）。
  参照の「日付のみの文字列（10 文字以下）なら終日」という推定は `EventInput.FromIso("2026-11-03")` で再現する。
- `Start` が null の入力はスキップする（`AddEvent` は null を返す）。
- `End` 省略時は `Start` と同じ。終日イベントは Start/End を 0 時に丸め、丸めで値が変わった場合または End==Start の場合は End に 1 日加算。
- `BackgroundColor ??= Color`。

その他: `CalendarView { Type, Title, CurrentStart, CurrentEnd, ActiveStart, ActiveEnd }`、
`CalendarDuration { Years, Months, Days, Seconds, InWeeks }`（参照 `Calendar.Duration` と同一構造）、`DateRange { Start?, End? }`。

## 3. オプション解決

参照 `storage/options.js` と同じ 4 層マージ:

```
組み込み既定 < 組み込みビュー既定(views[type]) < 利用者グローバル < 利用者ビュー別(Views["timeGridWeek"])
```

- `CalendarOptions`（グローバル）と `ViewOptions`（ビュー別、`Type` でベースビュー指定によるカスタムビュー作成可）は
  **疎な値ストア**（設定されたキーだけ持つ）として実装し、未設定と既定値を区別する。
  - 実装: `CalendarOption<T>` 記述子（名前・既定値・パーサ）を静的に定義し、プロパティはその型付きラッパー。
- `engine.SetOption(key, value)` は参照と同じく全ビューに適用する（ビュー別の利用者値は破棄）。`ResetOption(key)` で既定値
  （ビューごとに異なり得る）に戻す。`engine.Options.X = v` はグローバル層だけを変更し、ビュー別の利用者値が残っていればそちらが優先。
- 値は遅延解決（現在のビュー名で 4 層を順に引く）なので、リセットは「その層から値を消す」だけで済む。
- `View` はグローバルのみ（参照もビュー別オプションから `view` を除去する）。未知のビュー名は `InvalidOperationException`。
- 特殊オプション `ButtonText`, `CustomButtons`, `Icons`, `Theme` は既定値を受け取って変換する関数も受け付ける
  （`Func<ButtonTextMap, ButtonTextMap>` オーバーロード）。
- ビュー切替（`View` 変更）時は、そのビューの解決済みオプションを適用し直す。

## 4. メソッド（`CalendarEngine` / コントロールに委譲）

| 参照 | C# | v1.0 |
|---|---|---|
| `getOption(name)` / `setOption(name, value?)` / `setOptions(obj)` | `GetOption<T>(CalendarOption<T>)` / `SetOption` / `ResetOption` / `SetOptions(Action<CalendarOptions>)` ＋型付きプロパティ | ○ |
| — | `Batch(Action)`（複数変更を 1 回の再計算にまとめる） | ○（追加） |
| `addEvent(e)` | `CalendarEvent? AddEvent(EventInput)` | ○ |
| `getEventById(id)` | `CalendarEvent? GetEventById(string)` | ○ |
| `getEvents()` | `IReadOnlyList<CalendarEvent> GetEvents()` | ○ |
| `removeEventById(id)` | `void RemoveEventById(string)` | ○ |
| `updateEvent(e)` | `CalendarEvent? UpdateEvent(EventInput)` | ○ |
| `refetchEvents()` | `Task RefetchEventsAsync()` | ○ |
| `refetchResources()` | — | 後続 |
| `dateFromPoint(x, y)` | `DateHit? DateFromPoint(Point)`（UI コントロール側） | ○ |
| `getView()` | `CalendarView View { get; }` | ○ |
| `gotoDate(date)` | `void GotoDate(DateTime? date = null)`（null=今日） | ○ |
| `next()` / `prev()` | `Next()` / `Prev()` | ○ |
| `unselect()` | `Unselect()` | ○ |
| — | `GotoToday()`（ツールバー today と同じ。`Today` は今日の日付プロパティ） | ○（追加） |
| — | `Initialize()`（ホスト準備完了時に 1 回。初回 `DatesSet` とイベント取得を開始） | ○（追加） |

イベントソース: `EventSources` は `IList<IEventSource>`。`IEventSource.FetchAsync(FetchInfo, CancellationToken)`
→ `Task<IEnumerable<EventInput>>`。`DelegateEventSource` を同梱。`LazyFetching=true` なら既取得範囲内のナビゲーションで再取得しない。
取得中は `Loading(bool)` イベント。URL 指定ソース（`{url, method, extraParams}`）は v1.0 対象外。

## 5. 通知イベント

| 参照 | C# イベント（引数の主要プロパティ） | v1.0 |
|---|---|---|
| `datesSet` | `DatesSet`（Start, End, View） | ○ |
| `viewDidMount` | `ViewDidMount`（View） | ○ |
| `dateClick` | `DateClick`（Date, AllDay, View, Position） | ○ |
| `eventClick` | `EventClick`（Event, View, Bounds, Position） | ○ |
| `eventMouseEnter` / `eventMouseLeave` | `EventPointerEnter` / `EventPointerLeave` | ○ |
| `eventDidMount` | `EventRendered`（Event, TimeText, View, 描画要素） | ○ |
| `eventAllUpdated` | `EventsRendered`（View） | ○ |
| `eventDragStart` / `eventDragStop` | `EventDragStart` / `EventDragStop` | ○ |
| `eventDrop` | `EventDrop`（Event, OldEvent, Delta, `Revert()`） | ○ |
| `eventResizeStart` / `eventResizeStop` | `EventResizeStart` / `EventResizeStop` | ○ |
| `eventResize` | `EventResize`（Event, OldEvent, EndDelta, StartDelta, `Revert()`） | ○ |
| `select` / `unselect` | `Select`（Start, End, AllDay, View）/ `Unselected` | ○ |
| `noEventsClick` | `NoEventsClick` | ○ |
| `loading` | `Loading`（IsLoading） | ○ |
| — | `StateChanged`（派生状態の再計算後。UI の再描画契機） | ○（追加） |
| — | `EventSourceFailed`（Source, Exception。参照は失敗を黙って無視する） | ○（追加） |
| `resourceExpand` | `ResourceExpandChanged`（Resource, Expanded, View。11 章） | P12 |
| `resourceLabelDidMount` | — | × |
| （dateClick / select / eventDrop のリソース） | `DateClickEventArgs.Resource`、`SelectEventArgs.Resource`、`EventChangeEventArgs.OldResource` / `NewResource` | P10 |

## 6. オプション対応表

状態: ○=v1.0 で実装 / △=形を変えて実装 / 後=後続フェーズ / ×=非対応（Web 固有）。「P」は実装フェーズ。
実装したら「済」列にチェックを入れる。

| 参照オプション | C# | 既定値（参照） | 状態 | P | 済 |
|---|---|---|---|---|---|
| allDayContent | `AllDayContent` (string) + テンプレート | `'All-day'` | ○ | P3 | ✓ |
| allDaySlot | `AllDaySlot` | true | ○ | P3 | ✓ |
| buttonText | `ButtonText` | today:'Today', 各ビュー名 | ○ | P2 | ✓ |
| columnWidth | — | | 後 | | |
| customButtons | `CustomButtons`（`CustomButton(Text, Click, Active)`） | {} | ○ | P6 | ✓ |
| customScrollbars | — | | × | | |
| date | `Date` | 今日 | ○ | P1 | ✓ |
| dateClick | `DateClick` イベント | | ○ | P5 | ✓ |
| dateIncrement | `DateIncrement` | undefined(=duration) | ○ | P1 | ✓ |
| datesAboveResources | `DatesAboveResources` | false | ○ | P10 | ✓ |
| datesSet | `DatesSet` イベント | | ○ | P1 | ✓ |
| dayCellContent | `DayCellTemplate` / `DayCellContent` Func | | 後 | | |
| dayCellFormat | `DayCellFormat` | `{day:'numeric'}` → `"%d"` | ○ | P2 | ✓ |
| dayHeaderAriaLabelFormat | `DayHeaderAccessibleFormat` | dateStyle full | 後 | | |
| dayHeaderFormat | `DayHeaderFormat` | weekday short + M/d（月は weekday short） | ○ | P2 | ✓ |
| dayMaxEvents | `DayMaxEvents` (bool) | false | ○ | P2 | ✓ |
| dayPopoverFormat | `DayPopoverFormat` | long month, day, year | ○ | P2 | ✓ |
| displayEventEnd | `DisplayEventEnd` | true（dayGrid 系は false） | ○ | P3 | ✓ |
| dragConstraint | `DragConstraint` Func | | ○ | P5 | ✓ |
| dragScroll | `DragScroll` | true | ○ | P5 | ✓ |
| duration | `Duration` | 1 週（ビュー別に上書き） | ○ | P1 | ✓ |
| editable | `Editable` | false | ○ | P5 | ✓ |
| events | `Events` | [] | ○ | P1 | ✓ |
| eventBackgroundColor / eventColor | `EventBackgroundColor` / `EventColor` | | ○ | P2 | ✓ |
| eventClassNames | —（自前描画のため。装飾は `CustomDrawEvent`） | | × | | |
| eventContent | `EventContent` Func（文字列）+ 各 UI の `CustomDrawEvent` | | △ | P6 | ✓ |
| eventDragMinDistance | `EventDragMinDistance` | 5 | ○ | P5 | ✓ |
| eventDurationEditable / eventStartEditable | 同名（`bool?`） | 未設定（editable に従う） | ○ | P5 | ✓ |
| eventFilter | `EventFilter` Func | | ○ | P1 | ✓ |
| eventGap | `EventGap` | 1 | ○ | P2 | ✓ |
| eventLongPressDelay / longPressDelay / selectLongPressDelay | 同名（タッチ用） | | 後 | | |
| eventOrder | `EventOrder` (`Comparison<CalendarEvent>`) | start 昇順・終日優先 | ○ | P1 | ✓ |
| eventOrderStrict | `EventOrderStrict` | false | ○ | 後 | |
| eventResizableFromStart | `EventResizableFromStart` | false | ○ | P5 | ✓ |
| eventSources | `EventSources` | [] | ○ | P1 | ✓ |
| eventTextColor | `EventTextColor` | | ○ | P2 | ✓ |
| eventTimeFormat | `EventTimeFormat` | hour numeric, minute 2-digit | ○ | P3 | ✓ |
| filterEventsWithResources / filterResourcesWithEvents | 同名 | false / false | ○ | P10 | ✓ |
| firstDay | `FirstDay` (DayOfWeek) | Sunday | ○ | P1 | ✓ |
| flexibleSlotTimeLimits | `FlexibleSlotTimeLimits` | false | ○ | P3 | ✓ |
| headerToolbar | `HeaderToolbar`（Start/Center/End 文字列） | title / '' / 'today prev,next' | ○ | P2 | ✓ |
| height | `Height` → UI 標準の Height を使用 | | × | | |
| hiddenDays | `HiddenDays` | [] | ○ | P2 | ✓ |
| highlightedDates | `HighlightedDates` | [] | ○ | P2 | ✓ |
| icons | `Icons`（prev/next の文字） | {} | ○ | P6 | ✓ |
| lazyFetching | `LazyFetching` | true | ○ | P1 | ✓ |
| listDayFormat / listDaySideFormat | 同名 | weekday long / y-M-d long | ○ | P4 | ✓ |
| loading | `Loading` イベント | | ○ | P1 | ✓ |
| locale | `Culture` (CultureInfo) | CurrentCulture | ○ | P6 | ✓ |
| monthHeaderFormat | `MonthHeaderFormat` | month long | ○ | P11 | ✓ |
| moreLinkContent | `MoreLinkContent` Func / テンプレート | `+{n} more` | ○ | P2 | ✓ |
| noEventsClick / noEventsContent | `NoEventsClick` / `NoEventsContent` | 'No events' | ○ | P4 | ✓ |
| nowIndicator | `NowIndicator` | false | ○ | P3 | ✓ |
| pointer | `Pointer` | false | ○ | P5 | ✓ |
| resizeConstraint | `ResizeConstraint` Func | | ○ | P5 | ✓ |
| resources | `Resources`（`ResourceInput` の一覧。コントロールは `CalendarResources`） | [] | ○ | P10 | ✓ |
| resources（非同期ソース）/ refetchResourcesOnNavigate | — | | 後 | | |
| resourceLabelContent | `ResourceLabelContent` (`Func<ResourceLabelInfo, string?>`) | タイトル | ○ | P10 | ✓ |
| resourceLabelDidMount | — | | × | | |
| resourcesInitiallyExpanded / resourceExpand | `ResourcesInitiallyExpanded` / `ResourceExpandChanged` | true | ○ | P12 | ✓ |
| scrollTime | `ScrollTime` | 06:00:00 | ○ | P3 | ✓ |
| select / selectable / selectConstraint / selectMinDistance / selectBackgroundColor | 同名 | selectable=false, minDistance=5 | ○ | P5 | ✓ |
| slotDuration | `SlotDuration` | 00:30:00 | ○ | P3 | ✓ |
| slotEventOverlap | `SlotEventOverlap` | true | ○ | P3 | ✓ |
| slotHeight | `SlotHeight` (DIP) | 24 | ○ | P3 | ✓ |
| slotLabelFormat / slotLabelInterval | 同名 | hour numeric, minute 2-digit / 自動 | ○ | P3 | ✓ |
| slotMinTime / slotMaxTime | 同名 | 00:00 / 24:00 | ○ | P3 | ✓ |
| slotWidth | `SlotWidth` (DIP) | 32 | ○ | P11 | ✓ |
| snapDuration | `SnapDuration` | slotDuration | ○ | P5 | ✓ |
| theme | 各 UI の `CalendarTheme`（07 章のトークン、Light/Dark） | | △ | P6 | ✓ |
| timeZone | `TimeZone` | 'local' | 後 | | |
| titleFormat | `TitleFormat` | ビュー別 | ○ | P2 | ✓ |
| unselectAuto / unselectCancel | `UnselectAuto`（unselectCancel は後続） | true / '' | △ | P5 | ✓ |
| validRange | `ValidRange` | 無制限 | ○ | P2 | ✓ |
| view / views | `View` (string) / `Views` | 'dayGridMonth' 等 | ○ | P1 | ✓ |
| weekNumbers / weekNumberContent | `WeekNumbers` / `WeekNumberContent` | false | ○ | P2 | ✓ |
