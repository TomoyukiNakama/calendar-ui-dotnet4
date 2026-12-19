# CalendarUI.Core

**This package contains no calendar control. Install the package of your UI framework instead; `CalendarUI.Core` comes in with it
automatically.**

**このパッケージだけではカレンダーを表示できません。お使いの UI フレームワークのパッケージをインストールしてください（`CalendarUI.Core` は自動で一緒に入ります）。**

| Your UI framework | Package to install |
|---|---|
| WinForms | [CalendarUI.WinForms](https://www.nuget.org/packages/CalendarUI.WinForms) |
| WPF | [CalendarUI.Wpf](https://www.nuget.org/packages/CalendarUI.Wpf) |
| Avalonia 11.3 | [CalendarUI.Avalonia](https://www.nuget.org/packages/CalendarUI.Avalonia) |

```
dotnet add package CalendarUI.WinForms     # or CalendarUI.Wpf / CalendarUI.Avalonia
```

## What is in this package

The part that the three controls share and that does not depend on a UI framework: date calculation, options, the layout of
events, and the logic of dragging, resizing and selecting. Types you use in your code, such as `EventInput`, `HeaderToolbar` and
`CalendarTheme`, are in its namespace `CalendarUI`.

## Links

- [Documentation](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/) ([日本語](https://tomoyukinakama.github.io/calendar-ui-dotnet4/ja/guide/))
- [Source code](https://github.com/TomoyukiNakama/calendar-ui-dotnet4)

## License

[MIT](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/LICENSE). The API and the look are modeled on [EventCalendar](https://github.com/vkurko/calendar) (MIT); its
license notice is in [THIRD-PARTY-NOTICES.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/THIRD-PARTY-NOTICES.md), which is included in the package.
