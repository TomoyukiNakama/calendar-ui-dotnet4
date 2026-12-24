# 困ったときは

よくあるつまずきを「症状 → 原因 → 対処」でまとめています。インストール、表示、コード、デザイナーの 4 つに分かれています。

## インストール

### パッケージが見つからない（NU1101）

**症状**: `dotnet add package` やビルドで `NU1101`（パッケージ `CalendarUI.WinForms`、または `CalendarUI.Core` が
見つかりません）が出る。Visual Studio の「NuGet パッケージの管理」で検索しても出てこない。

**原因と対処**:

- **nuget.org がパッケージ ソースにない。** パッケージは nuget.org にあります。`dotnet nuget list source` の一覧に
  `https://api.nuget.org/v3/index.json` があり、有効になっているか確かめてください。なければ
  `dotnet nuget add source https://api.nuget.org/v3/index.json --name nuget.org` で追加します。
- **Visual Studio で別のパッケージ ソースを見ている。** 「NuGet パッケージの管理」の右上の「パッケージ ソース」で、
  `nuget.org`（または「すべて」）を選びます。
- **1.4.1 より前の版を指定している（NU1102）。** nuget.org にあるのは 1.4.1 以降です。1.4.1 以降を指定してください。
  それより前の版は [GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases) にだけあります。
- **自分で作ったパッケージを使っていて、フォルダーに `CalendarUI.Core` がない。** UI のパッケージと同じフォルダーに、
  同じバージョンの `CalendarUI.Core.<バージョン>.nupkg` を置きます。

手順は [インストール](../guide/installation.md) にあります。

### NU1202 または NU1608 が出る（Avalonia 12）

**症状**: Avalonia のプロジェクトの復元で `NU1202`（パッケージ Avalonia 12.x は net48 と互換性がありません）が出る。

**原因**: Avalonia 12 以降は .NET Framework に対応していません。Avalonia のパッケージを更新したときに 12 以降に上がると
起きます。

**対処**: Avalonia のパッケージ（`Avalonia`、`Avalonia.Desktop`、`Avalonia.Themes.Fluent` など）を、すべて同じ 11.3.x に
戻します。.NET 10 のプロジェクトでも同じです。こちらでは復元時に警告 `NU1608`（CalendarUI.Avalonia は 12 未満の Avalonia が
必要）が出るだけですが、CalendarUI はまだ Avalonia 12 に対応していません。

```xml
<PackageReference Include="Avalonia" Version="11.3.23" />
<PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
<PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
```

### .NET 8 / .NET 9 のプロジェクトで NU1701 が出る

**症状**: .NET 8 または .NET 9 のプロジェクトにパッケージを追加すると、警告 `NU1701`（プロジェクトの対象フレームワークではなく
.NET Framework 4.8 を使ってパッケージを復元しました）が出る。

**原因**: パッケージに入っているのは、.NET Framework 4.8 向けと .NET 10 向けのビルドだけです。.NET 8 と .NET 9 には
対応していないため、NuGet が .NET Framework 向けのビルドで代用しています。

**対処**: プロジェクトの対象フレームワークを .NET 10（WinForms と WPF は `net10.0-windows`、Avalonia は `net10.0`）か、
.NET Framework 4.8（`net48`）にします。[インストール](../guide/installation.md#対象のフレームワーク) を見てください。

### 同じ版のパッケージを作り直したのに古いまま

**症状**: ソースからパッケージを作り直してフォルダーに置いたのに、変更が反映されない。

**原因**: NuGet は一度取得したパッケージを PC に保存し、同じバージョン番号なら保存済みのものを使います。

**対処**: `%USERPROFILE%\.nuget\packages` の中の `calendarui.core`、`calendarui.winforms` などのフォルダーを削除して、
もう一度ビルドします。

## 表示

### Avalonia で何も表示されない

**症状**: Avalonia で、エラーは出ないのにカレンダーの場所が空白になる。

**原因**: `App.axaml` でカレンダーのスタイルを読み込んでいません。Avalonia では、コントロールの見た目（テンプレート）を
アプリの側で読み込む必要があります。

**対処**: `App.axaml` の `Application.Styles` に `StyleInclude` を足します。

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>
```

WinForms と WPF では、この作業は要りません。

### イベントが表示されない

**原因と対処**:

- **`Start` を設定していない。** `Start` のない `EventInput` は無視されます。
- **表示している期間の外にある。** 前へ・次へのボタンか `GotoDate` で、その日を含む期間を表示します。
- **WinForms で、`CalendarEvents` ではないところに設定している。** 下の「WinForms で Events に代入できない」を
  見てください。
- **リソースのビュー（v1.4 から）で、イベントに `ResourceIds` がない。** リソースのビューには、表示中のリソースに属する
  イベントだけが出ます（[チュートリアル: リソース](../tutorial/07-resources.md)）。

### イベントのリストを変えても表示が変わらない

**症状**: `Events`（WinForms は `CalendarEvents`）に渡した `List<EventInput>` に `Add` したのに、カレンダーに出ない。

**原因**: カレンダーは、プロパティに代入されたときにリストの中身を読み取ります。`List<T>` は変更を通知しないので、
後から `Add` や `Remove` をしてもカレンダーには伝わりません。

**対処**: 次のどちらかにします。

- `ObservableCollection<EventInput>` を渡す。追加・削除・差し替えが、そのまま表示に反映されます。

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

  Avalonia と WPF では、同じインスタンスをもう一度代入しても何も起きません。必ず新しい配列やリストを渡してください。

`ObservableCollection` の中にある `EventInput` のプロパティ（`Title` など）を書き換えただけでも、表示は変わりません。
新しい `EventInput` に差し替えるか、`UpdateEvent` を使います（[メソッド](../reference/methods.md#updateevent)）。

### 時刻がずれて表示される

**症状**: イベントが、あるべき場所から何時間かずれた位置に出る（日本なら 9 時間）。

**原因**: カレンダーは日時を**壁時計時刻**（画面に出したいそのままの日時）として扱い、タイムゾーンの計算をしません。
例外が 1 つあります。`Kind` が `DateTimeKind.Utc` の `DateTime` は、PC のローカル時刻に変換してから使います。
`DateTime.UtcNow` や、データベース・JSON から読んだ UTC の値を渡すと、ローカル時刻との差だけずれて見えます。
`EventInput.FromIso` に `Z` や `+09:00` のようなオフセットの付いた文字列を渡したときも、同じように PC のローカル時刻に
変換されます。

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

**症状**: 12 月 10 日から 12 日までの終日のイベントのつもりが、11 日までしか表示されない。

**原因**: 終日のイベントの `End` は、「その日を含まない」終わりです。

**対処**: `End` に、最後の日の翌日を指定します。

```csharp
// 12/10・12/11・12/12 の 3 日間
var trip = new EventInput
{
    Id = "3", Title = "出張", AllDay = true,
    Start = new DateTime(2026, 12, 10), End = new DateTime(2026, 12, 13),
};
```

`End` を指定しない終日のイベントは、`Start` の 1 日だけになります。

### ツールバーに同じ文字のボタンが 2 つ出る

**症状**: `HeaderToolbar` に `timeGridWeek` と `listWeek` を並べたら、「週」のボタンが 2 つ出る。

**原因**: ビューのボタンの文字は、既定ではそのビューの期間の名前（日・週・月・年）です。期間が同じビューは、同じ文字に
なります。

**対処**: `ButtonText` でボタンに文字を付けます。`ButtonText` はコントロールのプロパティにないので、`Engine.SetOption` で
設定します。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    ["listWeek"] = "リスト",
});
```

### ボタンや曜日が思った言語で出ない

**原因**: 文言と日付の書式は、既定では PC の地域の設定（現在のカルチャ）に従います。文言は日本語と英語を内蔵していて、
日本語以外のカルチャでは英語になります。

**対処**: `Culture` を指定します。

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

XAML（Avalonia・WPF）では、`Culture="ja-JP"` と書けます。詳しくは [言語と地域](../examples/locale.md) にあります。

### WinForms の見た目が .NET 10 と .NET Framework で違う

**症状**: 同じ WinForms のコードなのに、.NET 10 のアプリと .NET Framework 4.8 のアプリで、カレンダーのフォントと、それに
伴って大きさが少し違う。

**原因**: カレンダーは文字をコントロールの `Font` で描き、これはフォームから引き継がれます。.NET 10 ではフォームの既定の
フォントが Segoe UI 9pt で、日本語の PC の .NET Framework のアプリでは以前からの既定のフォント（MS UI Gothic）です。
フォントが同じなら、カレンダーはどちらでも同じに描かれます。

**対処**: フォームかコントロールの `Font` を設定します（例: フォームのコンストラクターで `Font = new Font("Segoe UI", 9f);`）。

## コード

### WinForms で Events に代入できない

**症状**: WinForms で `calendar.Events = ...` と書くと、コンパイル エラーになる。

**原因**: WinForms の `Control` には、もともと別の用途の `Events` というメンバーがあります。そのため WinForms では、
イベントのプロパティは `CalendarEvents` という名前です。

**対処**:

```csharp
calendar.CalendarEvents = events;   // Avalonia・WPF は calendar.Events = events;
```

### WinForms に Select の通知がない

**原因**: 範囲の選択が確定したときの通知は、Avalonia と WPF では `Select`、WinForms では `DatesSelected` という名前です
（`Control.Select()` メソッドと重なるため）。

**対処**:

```csharp
calendar.Selectable = true;
calendar.DatesSelected += (sender, e) => MessageBox.Show(e.Start + " - " + e.End);
```

名前が違うところの一覧は、[UI による違い](ui-differences.md) にあります。

### 設定したいオプションがコントロールのプロパティにない

**原因**: コントロールのプロパティになっているのは、よく使うオプションだけです。

**対処**: それ以外のオプションは、コントロールの `Engine` から設定します。オプション 1 つなら `SetOption`、まとめて
設定するなら `SetOptions` です。

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string> { ["today"] = "きょう" });

calendar.Engine.SetOptions(o =>
{
    o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };   // 土日を表示しない
    o.DisplayEventEnd = false;                                       // イベントの終了時刻を表示しない
});
```

オプションの一覧は [オプション](../options/index.md) にあります。

### イベントをドラッグできない・範囲を選択できない

**原因**: ドラッグでの移動と長さの変更（`Editable`）、範囲の選択（`Selectable`）は、既定ではオフです。

**対処**:

```csharp
calendar.Editable = true;     // イベントの移動と長さの変更
calendar.Selectable = true;   // 日・時間帯の範囲の選択
```

詳しくは [チュートリアル: 移動と長さの変更](../tutorial/04-editing.md) にあります。

### 「Unknown view」という例外が出る

**症状**: `View` を設定すると、`InvalidOperationException: Unknown view '...'` が出る。

**原因**: その名前のビューがありません。つづりの間違い（名前は大文字・小文字を区別します）か、入れているパッケージの版に
まだないビューです。タイムライン（`timelineWeek` など）とリソースのビュー（`resourceTimeGridDay` など）は、v1.4 からです。

**対処**: [ビュー](../reference/view-object.md) で名前を確かめます。新しいビューを使うには、その版以降のパッケージに
上げます（[インストール](../guide/installation.md)）。

### HeaderToolbar の文字列で FormatException が出る

**原因**: `HeaderToolbar` の文字列は「左 | 中央 | 右」の形です。`|` で区切れるのは 3 つまでで、`|` が 3 つ以上あると
例外になります。

**対処**: `|` を 2 つ以下にします。中央に何も置かないときは、`prev,next today | | dayGridMonth,timeGridWeek` のように
空にします。

## デザイナー

### WinForms のツールボックスにコントロールが出ない

**原因と対処**:

- **パッケージを入れた後、まだビルドしていない。** プロジェクトをビルドしてから、フォームのデザイナーを開き直します。
- **それでも出ない。** ツールボックスを右クリックして「アイテムの選択」を選び、「.NET Framework コンポーネント」の「参照」で
  `CalendarUI.WinForms.dll` を選んで追加します（[デザイナー](designer.md)）。

ツールボックスを使わずに、コードで `new EventCalendarControl()` を作ってフォームに追加することもできます
（[クイック スタート: WinForms](../guide/winforms.md)）。

### WPF のデザイナーに「Calendar」メニューが出ない

**原因と対処**:

- **パッケージが 1.4.0 より前。** 「Calendar」メニューは v1.3 で入り、これを含む最初のパッケージは 1.4.0 です。
- **「新しい WPF XAML デザイナー (.NET Framework 用)」を有効にしている。** この設定のデザイナーでは、「Calendar」メニューは
  出ません。プロパティ ウィンドウでの設定は使えます。
- **プロジェクトの対象が .NET 10。** 「Calendar」メニューは .NET Framework のプロジェクトでだけ使えます。プロパティ ウィンドウ
  での設定は使えます（[デザイナー](designer.md#net-10-のプロジェクト)）。

メニューがなくても、XAML の属性（`View="timeGridWeek"` など）を自分で書けば、同じ設定ができます
（[デザイナー](designer.md)）。

## 関連ページ

- [インストール](../guide/installation.md)
- [UI による違い](ui-differences.md)
- [デザイナー](designer.md)
