# 09. UI デザイナー対応

Visual Studio の Windows フォーム デザイナーと Avalonia の XAML（プレビューア）で、コントロールを置いて
主なオプションを設定・保存できるようにする。オプションの意味は 02 章のとおりで、ここでは「どのオプションを
どの型で見せるか」と「デザイン時の操作」を定める。

## 1. Core: 文字列形式と型コンバーター（`CalendarUI.Core/ComponentModel/DesignConverters.cs`）

`System.ComponentModel.TypeConverter`（netstandard2.0 にある）で書く。WinForms のプロパティ グリッドとコード生成、
Avalonia の XAML 属性値の両方がこれを使う。

| 型 | 文字列形式 | コンバーター | コード生成 |
|---|---|---|---|
| `HeaderToolbar` | `"start \| center \| end"`（例 `"title \| \| today prev,next"`）。`HeaderToolbar.Parse` / `ToText`。区切りが 3 つ以上は `FormatException` | `HeaderToolbarConverter`（展開して Start / Center / End を個別に編集可、`CreateInstance` で作り直す） | `new HeaderToolbar(start, center, end)` |
| `CalendarTheme` | `"Light"` / `"Dark"`（大文字小文字は区別しない）。それ以外の値は `"Custom"` と表示 | `CalendarThemeConverter`（ドロップダウンは Light / Dark のみ） | `CalendarTheme.Light` / `.Dark`。独自テーマはコードで設定する（デザイナーは書けない） |
| view 名（`string`） | そのまま | `ViewNameConverter`（`BuiltInViews.Names` を候補に出す。候補外の名前も入力可） | 文字列 |

## 2. WinForms

### 2.1 プロパティ

カテゴリ別にプロパティ グリッドへ出す。すべて同名のエンジン オプションを読み書きし、既定値のときはコードに書かない
（`[DefaultValue]` または `ShouldSerialize*` / `Reset*`）。

| カテゴリ | プロパティ |
|---|---|
| Calendar | `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar` |
| Calendar Time Grid | `AllDaySlot`, `SlotDuration`, `SlotHeight`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime`, `NowIndicator`, `SlotEventOverlap`, `AllDayContent` |
| Calendar Interaction | `Editable`, `EventResizableFromStart`, `Selectable`, `UnselectAuto`, `DragScroll`, `Pointer` |
| Calendar Appearance | `CalendarTheme`, `EventColor`, `EventTextColor`, `SelectBackgroundColor`, `NoEventsContent` |

- 時間の長さは `TimeSpan`（`CalendarDuration` の秒に変換）。色は `System.Drawing.Color` で、オプションには `"#RRGGBB"`
  として入れる（`Color.Empty` でオプションを消す。透明度は捨てる）。文字列は空文字でオプションを消す。
- 関数・辞書・イベント配列（`CalendarEvents`, `CustomButtons`, `EventContent` など）はデザイナーに出さずコードで設定する。

### 2.2 デザイナー（`Design/EventCalendarControlDesigner`、`System.Design` 参照）

- **ツールバーのボタンがデザイン画面で押せる**（`GetHitTest` がツールバーの有効なボタン上だけ true）。
  - view ボタン: `View` プロパティをプロパティ記述子経由で変える。保存され、元に戻すこともできる。
  - prev / next / today: 表示日付を動かすだけ（プレビュー用。保存しない）。
  - ボタン以外の場所は通常どおりコントロールの選択・移動になる。
- **スマートタグ**: View, FirstDay, CalendarTheme, Editable, Selectable と、Previous / Next / Today（プレビュー用）。
- **動詞**（右クリック メニュー）: Previous, Next, Today。
- ツールボックスのアイコンは `MonthCalendar` のものを借りる。

コントロール側は、ツールバーのクリックを内部フック `ToolbarItemInvoking` 経由で実行する。デザイナーはこのフックで
view ボタンを横取りする。`ClickToolbarItem(name)` も同じ経路を通る。

## 3. Avalonia

- §2.1 の WinForms と同じオプションを styled property として持つ（`EventCalendar.Options.cs`）。XAML 属性・スタイル・
  バインディングで設定でき、プレビューアに反映される。色は CSS 文字列（`"#3788D8"`, `"red"`）のまま。
- `HeaderToolbar="title | | today prev,next"`、`CalendarTheme="Dark"`、`Culture="ja-JP"`、`SlotMinTime="08:00:00"` のように
  属性で書ける（コンパイル済み XAML で確認済み）。
- `Themes/Generic.axaml` に `Design.PreviewWith` を置き、スタイル ファイル単体でもプレビューにカレンダーが出る。
- プレビューアは対話操作をしないので、WinForms のようなデザイン時のボタン操作はない。

## 3.1 WPF

- §2.1 と同じオプションを依存関係プロパティとして持ち、`[Category]` で同じカテゴリに分ける。XAML の文字列形式は Avalonia と同じ。
  Visual Studio の XAML デザイナー / プロパティ ウィンドウで設定でき、プロパティには説明も付く。
- デザイン時アセンブリ `CalendarUI.Wpf.Design` が右クリック メニュー「Calendar」（View / Theme の選択、Previous / Next / Today の
  プレビュー）と、ツールボックスでの扱い（アイコン、内部部品を隠す）を加える。詳細は 10 章 §4。

## 4. テスト

- Core: `DesignConverterTests`（文字列形式の往復、コンバーター、`InstanceDescriptor`）。
- WinForms: `DesignerTests`。実際の `DesignSurface` にコントロールを置き、次を確かめる。
  - デザイナーの種類、ツールバーのヒットテスト、view ボタンでの変更通知、ナビゲーションで変更が起きないこと。
  - 動詞とスマートタグ。
  - 既定値をコードに書かないこと。
  - `CodeDomComponentSerializationService` でコードに書いて読み戻すと値が同じになること。
- WPF: `XamlTests`。`XamlReader.Parse` で属性を読み、エンジンに届くことと既定値を確かめる。
- Avalonia: `DesignerTests`。テスト プロジェクト内の `DesignerXamlView.axaml` に属性でオプションを書き、エンジンに
  届くことを確かめる。styled property の既定値も確かめる。
