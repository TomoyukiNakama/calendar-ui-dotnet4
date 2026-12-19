# 1. イベントを表示する

このステップでは、カレンダーにイベントを 3 件表示します。短い会議、色を付けた長めの会議、2 日間の出張です。
イベントの書き方と、カレンダーへの渡し方を学びます。

[チュートリアルについて](index.md) の空のウィンドウから始めます。

## 最初のイベント

イベントは `EventInput` で表します。必須なのは `Start` だけですが、普通は `Id`、`Title`、`End` も付けます。
コンストラクターの `InitializeComponent()` の後ろに、次のコードを足してください。

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

```csharp [WinForms]
DateTime today = DateTime.Today;
calendar.CalendarEvents = new[]
{
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

```csharp [WPF]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

:::

アプリを実行します。カレンダーに今月が表示され、今日のマスに「朝会」が開始時刻と一緒に出ます。

ここで行ったことは 3 つです。

- **カレンダーにイベントの一覧を渡しました。** プロパティの名前は、Avalonia と WPF では `Events`、WinForms では
  `CalendarEvents` です（WinForms のコントロールには `Events` という名前のメンバーが元からあるためです）。
  `EventInput` の一覧なら何でも渡せます。ここでは配列です。
- **日時は `DateTime.Today` から計算しています。** いつ実行しても、サンプルが画面に出るようにするためです。
  `today.AddHours(9)` は今日の 9:00 です。
- **`End` の時刻は含みません。** このイベントは 9:00 から 9:30 の直前までです。

::: info 日時は壁時計時刻です
カレンダーは、渡された年月日・時分をそのまま表示します。タイムゾーンは持たず、変換もしません。日時は `new DateTime(...)` や
`DateTime.Today` から作ってください。例外が 1 つあります。`Kind=Utc` の `DateTime` と、`EventInput.FromIso` に渡した
`Z` やオフセット付きの文字列は、PC のローカル時刻に変換されてから使われます。
:::

## イベントを増やす: 色と終日イベント

一覧を、次の 3 件に置き換えます。

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // 明日の午後。色を付ける
    new EventInput
    {
        Id = "2", Title = "設計レビュー", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // 2 日間の終日イベント。End は最後の日の翌日
    new EventInput
    {
        Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

```csharp [WinForms]
DateTime today = DateTime.Today;
calendar.CalendarEvents = new[]
{
    // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // 明日の午後。色を付ける
    new EventInput
    {
        Id = "2", Title = "設計レビュー", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // 2 日間の終日イベント。End は最後の日の翌日
    new EventInput
    {
        Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

```csharp [WPF]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
    new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // 明日の午後。色を付ける
    new EventInput
    {
        Id = "2", Title = "設計レビュー", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // 2 日間の終日イベント。End は最後の日の翌日
    new EventInput
    {
        Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

:::

![3 つのイベントを表示した月ビュー](/images/ja/tutorial-1.png)

- **`Color`** は、そのイベントの背景色です。`"#RRGGBB"` の形か、`"red"` のような色の名前で書きます。色を付けないイベントは
  テーマの色になります。文字色は `TextColor` です。
- **`AllDay = true`** で終日イベントになります。`Start` と `End` は日付だけが使われます。`End` はここでも「含まない」ので、
  最後の日の**翌日**を書きます。出張は 2 日後に始まり、`End` が 4 日後なので、2 日間です。`End` を省くと 1 日のイベントになります。
- **`AllDay` を書かなければ、時刻のあるイベントです。** 0:00 に始まるイベントでも、終日にはなりません。
- **`Id`** はイベントを見分ける値です。あとでイベントを探す・更新する・削除するときに使うので、必ず付けてください。
  イベントの中で重ならない文字列か数値にします。

月のビューでは、時刻のあるイベントはタイトルの前に開始時刻が付きます。終日イベントは、その日数分の帯で表示されます。

`EventInput` の全プロパティは [イベント](../reference/event-object.md) にあります。

## 最初に表示する日付とビュー

何も設定しないと、カレンダーは今日を含む月を表示します。どちらも指定できます。イベントの下に次の行を足してください。

```csharp
calendar.View = BuiltInViews.DayGridMonth;   // 月のビュー（既定値）
calendar.GotoDate(today);                    // 今日を含む月を表示（既定値）
```

設定しているのは既定値と同じ値なので、まだ表示は変わりません。次のステップで使います。

- **`View`** はビューの名前です。組み込みのビューには `BuiltInViews` に定数があります。`BuiltInViews.DayGridMonth` は
  文字列 `"dayGridMonth"` です。
- **`GotoDate`** は、その日を含む期間へカレンダーを移します。月のビューならその月、週のビューならその週です。

## 試してみよう

- 来月を週のビューで表示します。1 か月後の週が開くので、何も表示されないかもしれません。確かめたら元に戻してください。

  ```csharp
  calendar.View = BuiltInViews.TimeGridWeek;
  calendar.GotoDate(today.AddMonths(1));
  ```

- 出張から `AllDay = true` を消します。0:00 に始まる、時刻のあるイベントになります。違いは、次のステップの週のビューで
  よく分かります。終日イベントは、時刻の上にある専用の段に表示されます。
- 朝会に `TextColor = "#000000"` と `Color = "#FDCB6E"` を付けます。
- 文字列からイベントを作ります。`EventInput.FromIso` は、`2027-01-01` や `2027-01-01T09:00:00` の形の日時を読みます。
  開始と終了がどちらも時刻のない日付なら、終日イベントになります。

  ```csharp
  EventInput holiday = EventInput.FromIso("2027-01-01", "2027-01-02", "元日");
  holiday.Id = "holiday";
  ```

## ここまでのコード全体

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // 月のビュー（既定値）
        calendar.GotoDate(today);                    // 今日を含む月を表示（既定値）
    }
}
```

```csharp [WinForms]
using System;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.CalendarEvents = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // 月のビュー（既定値）
        calendar.GotoDate(today);                    // 今日を含む月を表示（既定値）
    }
}
```

```csharp [WPF]
using System;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // 時刻のあるイベント: 今日の 9:00 から 9:30 まで
            new EventInput { Id = "1", Title = "朝会", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // 明日の午後。色を付ける
            new EventInput
            {
                Id = "2", Title = "設計レビュー", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // 2 日間の終日イベント。End は最後の日の翌日
            new EventInput
            {
                Id = "3", Title = "出張", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // 月のビュー（既定値）
        calendar.GotoDate(today);                    // 今日を含む月を表示（既定値）
    }
}
```

:::

## 学んだこと

- イベントは、`Id`・`Title`・`Start`・`End` を持つ `EventInput` です。`End` の日時は含みません。
- `AllDay = true` で終日イベントになります。`End` は最後の日の翌日です。
- `Color` と `TextColor` で、イベントごとに色を付けます。
- イベントの一覧は、`Events`（Avalonia・WPF）/ `CalendarEvents`（WinForms）に渡します。
- `View` でビューを、`GotoDate` で日付を選びます。

次へ: [2. ビューとツールバー](02-views.md)
