using System.Windows;
using System.Windows.Markup;

// The default style of EventCalendar is in Themes/Generic.xaml of this assembly.
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]

// xmlns:cal="urn:calendarui-wpf" as an alternative to clr-namespace:CalendarUI.Wpf;assembly=CalendarUI.Wpf
[assembly: XmlnsDefinition("urn:calendarui-wpf", "CalendarUI.Wpf")]
[assembly: XmlnsDefinition("urn:calendarui-wpf", "CalendarUI", AssemblyName = "CalendarUI.Core")]
[assembly: XmlnsPrefix("urn:calendarui-wpf", "cal")]
