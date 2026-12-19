# 困ったときは

よくあるつまずきを「症状 → 原因 → 対処」でまとめています。

- [インストール](#インストール): [パッケージが見つからない](#パッケージが見つからないnu1101) / [NU1202（Avalonia 12）](#nu1202-が出るavalonia-12) / [同じ版を作り直したのに古いまま](#同じ版のパッケージを作り直したのに古いまま)
- [表示](#表示): [Avalonia で何も表示されない](#avalonia-でカレンダーが何も表示されない) / [イベントが表示されない](#イベントが表示されない) / [リストを変えても表示が変わらない](#イベントのリストを変えても表示が変わらない) / [時刻がずれる](#時刻がずれて表示される) / [終日イベントが 1 日短い](#終日のイベントが-1-日短い) / [「週」ボタンが 2 つ](#ツールバーに同じ名前のボタンが-2-つ出る) / [ボタンが英語](#ボタンや曜日が英語または日本語で出てしまう)
- [コード](#コード): [WinForms で `Events` に代入できない](#winforms-で-events-に代入できない) / [WinForms に `Select` がない](#winforms-に-select-の通知がない) / [プロパティがないオプション](#設定したいオプションがコントロールのプロパティにない) / [ドラッグできない](#イベントをドラッグできない範囲を選択できない) / [`Unknown view`](#unknown-view-という例外が出る) / [`HeaderToolbar` の `FormatException`](#headertoolbar-の文字列で-formatexception-が出る)
- [デザイナー](#デザイナー): [ツールボックスに出ない](#winforms-のツールボックスにコントロールが出ない) / [WPF の「Calendar」メニューが出ない](#wpf-のデザイナーで右クリックしてもcalendarメニューが出ない)

## インストール

### パッケージが見つからない（NU1101）

**症状**: `dotnet add package` やビルドで `NU1101`（パッケージ `CalendarUI.WinForms`、または `CalendarUI.Core` が見つかりません）が出る。
Visual Studio の「NuGet パッケージの管理」で検索しても出てこない。

**原因と対処**:

- **パッケージ ソースを登録していない。** CalendarUI は nuget.org にはありません。`.nupkg` を置いたフォルダーを
  パッケージ ソースとして登録します。`dotnet nuget list source` の一覧にそのフォルダーがあるか確かめてください。
- **`CalendarUI.Core` の `.nupkg` がフォルダーにない。** UI のパッケージは `CalendarUI.Core` を必要とします。
  同じバージョンの `CalendarUI.Core.<バージョン>.nupkg` を同じフォルダーに置きます。
- **Visual Studio で別のパッケージ ソースを見ている。** 「NuGet パッケージの管理」の右上の「パッケージ ソース」で
  登録したソース（または「すべて」）を選びます。

手順は [インストール](install.md) にあります。

### NU1202 が出る（Avalonia 12）

**症状**: Avalonia 版のプロジェクトの復元で `NU1202`（パッケージ Avalonia 12.x は net48 と互換性がありません）が出る。

**原因**: Avalonia 12 以降は .NET Framework に対応していません。Avalonia のパッケージを更新したときに 12 以降に上がると起きます。

**対処**: `Avalonia`、`Avalonia.Desktop`、`Avalonia.Themes.Fluent` などの Avalonia のパッケージを、すべて同じ 11.3.x に戻します。

```xml
<PackageReference Include="Avalonia" Version="11.3.23" />
<PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
<PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
```

### 同じ版のパッケージを作り直したのに古いまま

**症状**: ソースからパッケージを作り直してフォルダーに置いたのに、変更が反映されない。

**原因**: NuGet は一度取得したパッケージを PC に保存し、同じバージョン番号なら保存済みのものを使います。

**対処**: `%USERPROFILE%\.nuget\packages` の中の `calendarui.core`、`calendarui.winforms` などのフォルダーを削除して、もう一度ビルドします。

## 表示

### Avalonia でカレンダーが何も表示されない

**症状**: Avalonia 版で、エラーは出ないのにカレンダーの場所が空白になる。

**原因**: `App.axaml` でカレンダーのスタイルを読み込んでいません。Avalonia 版は、見た目（テンプレート）をアプリ側で読み込む必要があります。

**対処**: `App.axaml` の `Application.Styles` に `StyleInclude` を足します。

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>
```

WinForms 版と WPF 版では、この作業は要りません。

### イベントが表示されない

**原因と対処**:

- **`Start` を設定していない。** `Start` のない `EventInput` は無視されます。
- **表示している期間の外にある。** 前へ・次へのボタンか `GotoDate` で、その日を含む期間を表示します。
- **WinForms で `CalendarEvents` ではなく別のところに設定している。**
  [WinForms で `Events` に代入できない](#winforms-で-events-に代入できない) を見てください。
- **リソースのビュー（v1.4 から）で、イベントに `ResourceIds` がない。** リソースごとのビューには、
  表示中のリソースに属するイベントだけが出ます（[リソース](resources.md)）。

### イベントのリストを変えても表示が変わらない

**症状**: `Events`（WinForms は `CalendarEvents`）に渡した `List<EventInput>` に `Add` したのに、カレンダーに出ない。

**原因**: カレンダーは、プロパティに代入されたときにリストの中身を読み取ります。`List<T>` は変更を通知しないので、
あとから `Add` や `Remove` をしてもカレンダーには伝わりません。

**対処**: 次のどちらかにします。

- `ObservableCollection<EventInput>` を渡す。追加・削除・差し替えがそのまま表示に反映されます。

  ```csharp
  var events = new ObservableCollection<EventInput>();
  calendar.Events = events;          // WinForms は calendar.CalendarEvents = events;

  events.Add(new EventInput { Id = "1", Title = "会議", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) });
  ```

- 変更のたびに、新しいリスト（別のインスタンス）を代入する。

  ```csharp
  list.Add(new EventInput { Id = "2", Title = "昼食会", Start = DateTime.Today.AddHours(12), End = DateTime.Today.AddHours(13) });
  calendar.Events = list.ToArray();  // WinForms は calendar.CalendarEvents = list.ToArray();
  ```

  Avalonia 版と WPF 版では、同じインスタンスをもう一度代入しても何も起きません。必ず新しい配列やリストを渡してください。

`ObservableCollection` の中にある `EventInput` のプロパティ（`Title` など）を書き換えただけでは、表示は変わりません。
新しい `EventInput` に差し替えるか、`UpdateEvent` を使います（[イベント](events.md)）。

### 時刻がずれて表示される

**症状**: イベントが 9 時間ずれた位置に出る、など。

**原因**: カレンダーは日時を**壁時計時刻**（画面に出したいそのままの日時）として扱い、タイムゾーンの計算をしません。
ただし `Kind` が `DateTimeKind.Utc` の `DateTime` を渡したときだけは、PC のローカル時刻に変換してから使います。
`DateTime.UtcNow`、データベースや JSON から読んだ UTC の値を渡すと、ローカル時刻との差だけずれて見えます。
`EventInput.FromIso` に `Z` や `+09:00` の付いた文字列を渡したときも、同じく PC のローカル時刻に変換されます。

**対処**: 表示したいタイムゾーンの時刻に自分で変換し、その値を渡します。

```csharp
// UTC で保存してある値を、日本時間で表示する
DateTime utc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);
TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
DateTime wall = TimeZoneInfo.ConvertTimeFromUtc(utc, tokyo);   // 2026/12/10 9:00

var input = new EventInput { Id = "1", Title = "会議", Start = wall, End = wall.AddHours(1) };
```

カレンダーから受け取る日時（`e.Event.Start`、`DateClick` の `e.Date` など）も壁時計時刻で、`Kind` は `Unspecified` です。

### 終日のイベントが 1 日短い

**症状**: 12 月 10 日から 12 日までの終日イベントのつもりが、11 日までしか表示されない。

**原因**: 終日のイベントの `End` は「その日を含まない」終わりです。

**対処**: `End` に最終日の翌日を指定します。

```csharp
// 12/10・12/11・12/12 の 3 日間
var trip = new EventInput
{
    Id = "3", Title = "出張", AllDay = true,
    Start = new DateTime(2026, 12, 10), End = new DateTime(2026, 12, 13),
};
```

`End` を指定しない終日のイベントは、`Start` の 1 日だけになります。

### ツールバーに同じ名前のボタンが 2 つ出る

**症状**: `HeaderToolbar` に `timeGridWeek` と `listWeek` を並べたら、「週」ボタンが 2 つ出る。

**原因**: ビューのボタンの文字は、既定ではそのビューの期間の名前（日・週・月・年）です。期間が同じビューは同じ文字になります。

**対処**: `ButtonText` でボタンの文字を付けます。`ButtonText` はコントロールのプロパティにないので、`Engine.SetOption` で設定します。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    ["listWeek"] = "リスト",
});
```

### ボタンや曜日が英語（または日本語）で出てしまう

**原因**: 文言と日付の書式は、既定では PC の地域の設定（現在のカルチャ）に従います。文言は日本語と英語を内蔵していて、
日本語以外のカルチャでは英語になります。

**対処**: `Culture` を指定します。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

XAML（Avalonia・WPF）では `Culture="ja-JP"` と書けます。くわしくは [見た目](appearance.md) を見てください。

## コード

### WinForms で Events に代入できない

**症状**: WinForms 版で `calendar.Events = ...` と書くとコンパイル エラーになる。

**原因**: WinForms の `Control` には、もともと `Events` という別の用途のメンバーがあります。
そのため WinForms 版では、イベントのプロパティは `CalendarEvents` という名前です。

**対処**:

```csharp
calendar.CalendarEvents = events;   // Avalonia 版・WPF 版は calendar.Events = events;
```

### WinForms に Select の通知がない

**原因**: 範囲選択が確定したときの通知は、Avalonia 版と WPF 版では `Select`、WinForms 版では `DatesSelected` という名前です
（`Control.Select()` メソッドと重なるため）。

**対処**:

```csharp
calendar.Selectable = true;
calendar.DatesSelected += (sender, e) => MessageBox.Show($"{e.Start} - {e.End}");
```

名前が違うところの一覧は [UI ごとの違い](ui-differences.md) にあります。

### 設定したいオプションがコントロールのプロパティにない

**原因**: コントロールのプロパティになっているのは、よく使うオプションだけです。

**対処**: それ以外のオプションは、コントロールの `Engine` から設定します。オプション 1 つなら `SetOption`、まとめて設定するなら `SetOptions` です。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string> { ["today"] = "きょう" });

calendar.Engine.SetOptions(o =>
{
    o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };   // 土日を表示しない
    o.DisplayEventEnd = false;                                       // イベントの終了時刻を表示しない
});
```

オプションの一覧は [オプション](options.md) にあります。

### イベントをドラッグできない・範囲を選択できない

**原因**: ドラッグでの移動と長さの変更（`Editable`）、範囲選択（`Selectable`）は、既定ではオフです。

**対処**:

```csharp
calendar.Editable = true;     // イベントの移動と長さの変更
calendar.Selectable = true;   // 日・時間帯の範囲選択
```

くわしくは [操作](interaction.md) を見てください。

### Unknown view という例外が出る

**症状**: `View` を設定すると `InvalidOperationException: Unknown view '...'` が出る。

**原因**: その名前のビューがありません。つづりの間違いか、入れているパッケージの版にまだないビューです。
`timelineWeek` などのタイムライン、`resourceTimeGridDay` などのリソースのビューは v1.4 からです。

**対処**: ビュー名を確かめます（[ビュー](views.md)）。新しいビューを使うには、その版以降のパッケージに上げます（[インストール](install.md)）。

### HeaderToolbar の文字列で FormatException が出る

**原因**: `HeaderToolbar` の文字列は「左 | 中央 | 右」の形で、`|` で区切れるのは 3 つまでです。`|` が 3 つ以上あると例外になります。

**対処**: `|` を 2 つ以下にします。中央に何も置かないときは `prev,next today | | dayGridMonth,timeGridWeek` のように空にします。

## デザイナー

### WinForms のツールボックスにコントロールが出ない

**原因と対処**:

- **パッケージを入れたあと、まだビルドしていない。** プロジェクトをビルドしてから、フォームのデザイナーを開き直します。
- **それでも出ない。** ツールボックスを右クリック →「アイテムの選択」→「.NET Framework コンポーネント」→「参照」で
  `CalendarUI.WinForms.dll` を選んで追加します（[デザイナー](designer.md)）。

ツールボックスを使わずに、コードで `new EventCalendarControl()` を作ってフォームに追加することもできます
（[はじめかた（WinForms）](getting-started-winforms.md)）。

### WPF のデザイナーで右クリックしても「Calendar」メニューが出ない

**原因と対処**:

- **パッケージが v1.3 より前。** 「Calendar」メニューは v1.3 からです。
- **「新しい WPF XAML デザイナー (.NET Framework 用)」を有効にしている。** この設定のデザイナーでは「Calendar」メニューは出ません。
  プロパティ ウィンドウでの設定は使えます。

メニューがなくても、XAML の属性（`View="timeGridWeek"` など）を直接書けば同じ設定ができます（[デザイナー](designer.md)）。

## 関連ページ

- [インストール](install.md)
- [UI ごとの違い](ui-differences.md)
- [ガイドの目次](README.md)
