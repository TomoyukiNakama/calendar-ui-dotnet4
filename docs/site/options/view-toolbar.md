# View and toolbar

These options choose the view the calendar shows and what the toolbar above it contains: the title, the navigation buttons, the view buttons and buttons of your own.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`View`](#view) | `"dayGridMonth"` | The view shown |
| [`HeaderToolbar`](#headertoolbar) | title at the start, `today prev,next` at the end | What the toolbar contains |
| [`ButtonText`](#buttontext) | empty (built-in texts) | The texts of the toolbar buttons |
| [`CustomButtons`](#custombuttons) | empty | Your own toolbar buttons |
| [`Icons`](#icons) | empty (built-in symbols) | The symbols on the prev, next, expand and collapse buttons |

## View

The name of the view that is shown.

- **Type**: `string`
- **Default**: `"dayGridMonth"`
- **Control property**: Avalonia `View`, WinForms `View`, WPF `View`
- **EventCalendar (JavaScript) name**: `view`

The value is the name of a built-in view or of a view you defined in `Views` (see [`Duration`](date-navigation.md#duration)). Names are case-sensitive. The class `BuiltInViews` has a constant for each built-in name (`BuiltInViews.TimeGridWeek` is `"timeGridWeek"`).

| Views | Shows | Since |
|---|---|---|
| `dayGridMonth`, `dayGridWeek`, `dayGridDay` | Days as cells, with the events stacked in them | v1.0 |
| `timeGridWeek`, `timeGridDay` | A column per day, with the time running down | v1.0 |
| `listDay`, `listWeek`, `listMonth`, `listYear` | The events as a list under day headings | v1.0 |
| `timelineDay`, `timelineWeek`, `timelineMonth`, `timelineYear` | Time running from left to right | v1.4 |
| `resourceTimeGridDay`, `resourceTimeGridWeek` | A time grid with a column per resource | v1.4 |
| `resourceTimelineDay`, `resourceTimelineWeek`, `resourceTimelineMonth`, `resourceTimelineYear` | A timeline with a row per resource | v1.4 |

- A name that is neither built-in nor defined throws `InvalidOperationException`.
- When the user switches the view with a toolbar button, the `View` property of the control changes too.
- Switching the view keeps the current [`Date`](date-navigation.md#date): from December in the month view you get the week that contains that date.
- `View` cannot be set per view.

What the current view shows (its title and date ranges) is available as `engine.View`; see [View](../reference/view-object.md).

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp
engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
```

## HeaderToolbar

What the toolbar above the calendar contains.

- **Type**: `HeaderToolbar` (three texts: `Start`, `Center`, `End`)
- **Default**: `HeaderToolbar.Default` — `title` at the start, nothing in the center, `today prev,next` at the end
- **Control property**: Avalonia `HeaderToolbar`, WinForms `HeaderToolbar`, WPF `HeaderToolbar` (in XAML and in the designer: the text `"start | center | end"`)
- **EventCalendar (JavaScript) name**: `headerToolbar`

The toolbar has three parts: start (left), center and end (right). Each part is a text that names the items to place there.

- Items separated by a **space** stand apart. Items separated by a **comma** form a group of joined buttons. `"prev,next today"` is a group of two buttons, and a today button next to it.
- The text form, used in XAML, in the designer and by `HeaderToolbar.Parse`, is `"start | center | end"`. Parts at the end may be left out (`"title"` is a title at the start and nothing else).
- `HeaderToolbar.None` hides the toolbar.

| Item | What it is |
|---|---|
| `title` | The title: the displayed period, such as "December 2026". A text, not a button |
| `prev` / `next` | Buttons that move to the previous / next period |
| `today` | A button that moves to today. Disabled while today is already shown |
| A view name (`dayGridMonth` ...) | A button that switches to that view. The button of the current view is shown as pressed |
| A name in [`CustomButtons`](#custombuttons) | Your own button |

Names that are none of these are ignored.

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listWeek");

// The same from the text form
calendar.HeaderToolbar = HeaderToolbar.Parse("prev,next today | title | dayGridMonth,timeGridWeek,listWeek");

// No toolbar
calendar.HeaderToolbar = HeaderToolbar.None;
```

```csharp
engine.SetOption(CalendarOptionKeys.HeaderToolbar,
    new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listWeek"));
```

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar x:Name="Calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

:::

Without a toolbar you can drive the calendar from your own buttons: call `Next()`, `Prev()`, `GotoToday()` and set `View`; the title text is `engine.View.Title`.

See also the [Toolbar buttons](../examples/toolbar-buttons.md) example.

## ButtonText

The texts of the toolbar buttons, by name.

- **Type**: `IReadOnlyDictionary<string, string>`
- **Default**: empty (every button has its built-in text)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `buttonText`

| Key | The text of | Built-in text (English / Japanese) |
|---|---|---|
| `today` | The today button | Today / 今日 |
| A view name (`dayGridMonth`, `timeGridWeek` ...) | The button that switches to that view | The name of the view's period: Day, Week, Month, Year / 日, 週, 月, 年 |
| `prev` / `next` | The tooltip of the prev / next button | Previous week, Next week ... / 前の週, 次の週 ... (after the period of the current view) |
| `close` | The close button of the "+N more" popup | Close / 閉じる |
| `expand` / `collapse` | The tooltip of the expand / collapse button in resource timelines (since v1.4) | Expand, Collapse / 展開, 折りたたむ |

- Names you do not list keep their built-in text. Which built-in language is used follows [`Culture`](locale-formats.md#culture).
- The built-in text of a view button is the name of its period, so `timeGridWeek`, `listWeek` and `timelineWeek` side by side all read "Week". Give them names with this option.
- Setting the option again replaces the whole dictionary. Put all the texts you want to change into one dictionary.
- `null` is the same as an empty dictionary.

```csharp
engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    [BuiltInViews.DayGridMonth] = "Month",
    [BuiltInViews.TimeGridWeek] = "Week",
    [BuiltInViews.ListWeek] = "List",
    ["today"] = "Go to today",
});
```

`Dictionary<string, string>` needs `using System.Collections.Generic;`.

## CustomButtons

Buttons of your own that the toolbar can show.

- **Type**: `IReadOnlyDictionary<string, CustomButton>`
- **Default**: empty
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `customButtons`

The key is the name you write in [`HeaderToolbar`](#headertoolbar). A button is `new CustomButton(text, click, active)`: the text on the button, what to do when it is pressed, and whether it is drawn as pressed. The second and third arguments are optional.

- A button is shown only where `HeaderToolbar` names it.
- To change the text or the pressed state later, set the option again with a new dictionary.
- A custom button with the name of a view replaces the button of that view.
- `null` is the same as an empty dictionary.

```csharp
engine.SetOptions(o =>
{
    o.CustomButtons = new Dictionary<string, CustomButton>
    {
        ["add"] = new CustomButton("Add", () => Debug.WriteLine("The Add button was pressed")),
    };
    o.HeaderToolbar = new HeaderToolbar("prev,next today add", "title", "dayGridMonth,timeGridWeek");
});
```

The example needs `using System.Collections.Generic;` and `using System.Diagnostics;`.

## Icons

The symbols drawn on the prev and next buttons, and on the expand and collapse buttons of resource timelines.

- **Type**: `IReadOnlyDictionary<string, string>`
- **Default**: empty (the built-in symbols)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `icons`

| Key | Button | Built-in symbol |
|---|---|---|
| `prev` / `next` | The prev / next button of the toolbar | `‹` / `›` |
| `expand` / `collapse` | The button that shows / hides the children of a resource in resource timelines (since v1.4) | `+` / `−` |

The values are texts, not images. Keys you do not list keep their built-in symbol; `null` is the same as an empty dictionary.

```csharp
engine.SetOption(CalendarOptionKeys.Icons, new Dictionary<string, string>
{
    ["prev"] = "◀",
    ["next"] = "▶",
});
```
