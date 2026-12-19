# Locale

Sets the language and region of the calendar: first Japanese, for which the texts are built in, then German, for which
you supply the texts yourself. Use it when the calendar must not follow the culture of the application, or when you need
a language other than English and Japanese.

![The month view in Japanese](/images/ja/month-view.png)

## Code

### A built-in language

The code is the same for the three UIs. It needs `using System.Globalization;`.

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
calendar.FirstDay = DayOfWeek.Monday;   // the culture does not set the first day of the week
```

In Avalonia and WPF you can write it in XAML:

```xml
<cal:EventCalendar x:Name="calendar" Culture="ja-JP" FirstDay="Monday" />
```

### Another language

Dates and times follow any culture. The texts of buttons and headings are built in for English and Japanese only, so for
other languages you replace them. This also needs `using System.Collections.Generic;`.

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("de-DE");
calendar.FirstDay = DayOfWeek.Monday;
calendar.AllDayContent = "Ganztägig";
calendar.NoEventsContent = "Keine Termine";
calendar.Engine.SetOptions(o =>
{
    o.ButtonText = new Dictionary<string, string>
    {
        ["today"] = "Heute",
        [BuiltInViews.DayGridMonth] = "Monat",
        [BuiltInViews.TimeGridWeek] = "Woche",
        [BuiltInViews.TimeGridDay] = "Tag",
        ["prev"] = "Zurück",       // tooltips of the two buttons
        ["next"] = "Weiter",
        ["close"] = "Schließen",   // the close button of the "+N more" popup
    };
    o.MoreLinkContent = count => "+" + count + " weitere";
});
```

## How it works

- [`Culture`](../options/locale-formats.md#culture): the culture for texts and date formats. When you set nothing, the calendar uses the
  current culture of the application (`CultureInfo.CurrentCulture`).
- **Texts**: Japanese when the language of the culture is Japanese (`ja`), English for every other culture.
- **Dates and times**: weekday and month names, the order of day and month, and 12-hour or 24-hour time come from the culture, whatever
  the language.
- [`FirstDay`](../options/date-navigation.md#firstday) is separate from the culture. The default is Sunday.
- The texts are replaced with [`ButtonText`](../options/view-toolbar.md#buttontext),
  [`AllDayContent`](../options/time-grid.md#alldaycontent), [`NoEventsContent`](../options/list.md#noeventscontent) and
  [`MoreLinkContent`](../options/day-grid.md#morelinkcontent). The first and the last are not control properties, so they are set
  through `calendar.Engine.SetOptions`.

## Built-in texts

| Text | English | Japanese |
|---|---|---|
| `today` button | Today | 今日 |
| View buttons | Day, Week, Month, Year | 日, 週, 月, 年 |
| Heading of the all-day row | All-day | 終日 |
| List view without events | No events | 予定はありません |
| Hidden events of a day | +N more | 他 N 件 |

## Notes

- `ButtonText` needs an entry for each view you put on the toolbar. Names you leave out keep the built-in (English) text.
- If English texts appear on a Japanese system, or the other way round, the culture of the application is not what you expect. Set
  `Culture` explicitly; see [Troubleshooting](../more/troubleshooting.md).
- With resource timelines (since v1.4) there are two more `ButtonText` keys, `expand` and `collapse`, for the tooltips of the buttons
  that open and close a resource.
- To write the dates differently from what the culture gives, see [Date formats](date-formats.md).

## See also

- [Date formats](date-formats.md)
- [Toolbar buttons](toolbar-buttons.md)
- [Locale and format options](../options/locale-formats.md)
