# Toolbar buttons

Arranges the toolbar above the calendar: where the title and the buttons go, what the buttons say, and a button of your own
that adds an event. Use it to fit the toolbar to your application.

![A toolbar with view buttons](/images/en/toolbar-buttons.png)

## Code

The code is the same for the three UIs. It needs `using System.Collections.Generic;`.

```csharp
int added = 0;
calendar.Engine.SetOptions(o =>
{
    // left | center | right. A space separates, a comma joins buttons into a group.
    o.HeaderToolbar = new HeaderToolbar("prev,next today add", "title", "dayGridMonth,timeGridWeek,listWeek");

    o.ButtonText = new Dictionary<string, string>
    {
        ["today"] = "Now",
        [BuiltInViews.DayGridMonth] = "Month",
        [BuiltInViews.TimeGridWeek] = "Week",
        [BuiltInViews.ListWeek] = "Agenda",
    };
    o.Icons = new Dictionary<string, string> { ["prev"] = "◀", ["next"] = "▶" };

    o.CustomButtons = new Dictionary<string, CustomButton>
    {
        ["add"] = new CustomButton("Add", () =>
        {
            added++;
            calendar.AddEvent(new EventInput
            {
                Id = "new" + added, Title = "New event " + added,
                Start = calendar.Engine.Date.AddHours(9 + added), End = calendar.Engine.Date.AddHours(10 + added),
            });
        }),
    };
});
```

`HeaderToolbar` is also a control property. In XAML and in the WinForms designer it is written as one text:

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar x:Name="calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

```csharp [WinForms]
// The same text in code; in the designer, type it into the HeaderToolbar property.
calendar.HeaderToolbar = HeaderToolbar.Parse("prev,next today | title | dayGridMonth,timeGridWeek,listWeek");
```

```xml [WPF (.xaml)]
<cal:EventCalendar x:Name="calendar"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,listWeek" />
```

:::

## How it works

- [`HeaderToolbar`](../options/view-toolbar.md#headertoolbar): the three parts of the toolbar. The names you can use are `title`,
  `prev`, `next`, `today`, any view name, and the names of your custom buttons. Unknown names are ignored. The default is the title
  on the left and `today prev,next` on the right.
- [`ButtonText`](../options/view-toolbar.md#buttontext): texts by name. By default a view button shows the name of its period
  ("Month", "Week", "Day", "Year"), so `timeGridWeek` and `listWeek` would both read "Week". Names you leave out keep their built-in text.
- [`Icons`](../options/view-toolbar.md#icons): the symbols on `prev` and `next` (default "‹" and "›").
- [`CustomButtons`](../options/view-toolbar.md#custombuttons): your buttons by name. `new CustomButton(text, click, active)`; the second
  and third arguments are optional. `calendar.Engine.Date` is the current date of the calendar.

## Notes

- `ButtonText`, `Icons` and `CustomButtons` are replaced as a whole when you set them again. Put all entries into one dictionary.
- To change the text or the pressed state (`active`) of a custom button later, set `CustomButtons` again with a new dictionary.
- A custom button with the name of a view replaces the button of that view.
- **No toolbar**: `calendar.HeaderToolbar = HeaderToolbar.None;`. Then call `calendar.Prev()`, `calendar.Next()`,
  `calendar.GotoToday()` and set `calendar.View` from your own buttons. The title text is `calendar.Engine.View.Title`.
- `ButtonText` has more keys: `prev` and `next` (the tooltips of the two buttons) and `close` (the close button of the "+N more" popup).

## See also

- [Custom view](custom-view.md): a button for a view of your own
- [Locale](locale.md): the built-in texts in English and Japanese
- [View and toolbar options](../options/view-toolbar.md)
