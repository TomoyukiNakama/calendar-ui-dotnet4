using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CalendarUI.WinForms;

namespace CalendarUI.Docs.Screenshots;

/// <summary>
/// Draws the WinForms control into PNG files, once per language of the documentation site:
/// <c>Screenshots.exe &lt;output folder&gt;</c> writes <c>en/&lt;name&gt;.png</c> and <c>ja/&lt;name&gt;.png</c>.
/// The clock is fixed, so the pictures only change when the controls do.
/// </summary>
internal static class Program
{
    /// <summary>"Today" of every picture: Wednesday 16 December 2026, 10:40.</summary>
    private static readonly DateTime Now = new(2026, 12, 16, 10, 40, 0);

    private sealed class FixedClock : ICalendarClock
    {
        DateTime ICalendarClock.Now => Program.Now;
    }

    private sealed record Shot(string Name, int Width, int Height, Action<EventCalendarControl, Texts> Setup);

    /// <summary>Picks the English or the Japanese text.</summary>
    private sealed class Texts
    {
        public Texts(bool japanese) => Japanese = japanese;
        public bool Japanese { get; }
        public string this[string en, string ja] => Japanese ? ja : en;
    }

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("usage: Screenshots <output folder>");
            return 2;
        }
        Application.EnableVisualStyles();
        foreach (var language in new[] { "en", "ja" })
        {
            var folder = Path.Combine(args[0], language);
            Directory.CreateDirectory(folder);
            var texts = new Texts(language == "ja");
            foreach (var shot in Shots())
            {
                Save(shot, texts, Path.Combine(folder, shot.Name + ".png"));
            }
        }
        Console.WriteLine($"{Shots().Count * 2} screenshots written to {Path.GetFullPath(args[0])}");
        return 0;
    }

    private static void Save(Shot shot, Texts texts, string path)
    {
        var engine = new CalendarEngine(new CalendarOptions(), new FixedClock());
        using var form = new Form { FormBorderStyle = FormBorderStyle.None, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-10000, -10000) };
        using var calendar = new EventCalendarControl(engine)
        {
            Culture = CultureInfo.GetCultureInfo(texts.Japanese ? "ja-JP" : "en-US"),
            Font = new Font(texts.Japanese ? "Yu Gothic UI" : "Segoe UI", 9f),
            Dock = DockStyle.Fill,
        };
        form.ClientSize = new Size(shot.Width, shot.Height);
        form.Controls.Add(calendar);
        calendar.CalendarEvents = Events(texts);
        shot.Setup(calendar, texts);
        form.BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);
        form.Show();
        calendar.PerformCalendarLayout();
        Application.DoEvents();

        using var bitmap = new Bitmap(shot.Width, shot.Height, PixelFormat.Format32bppArgb);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, shot.Width, shot.Height));
        bitmap.Save(path, ImageFormat.Png);
        form.Close();
    }

    private static List<Shot> Shots() => new()
    {
        new("month-view", 900, 560, (c, _) => c.View = BuiltInViews.DayGridMonth),
        new("week-view", 900, 560, (c, _) =>
        {
            c.View = BuiltInViews.TimeGridWeek;
            c.ScrollTime = TimeSpan.FromHours(8);
            c.NowIndicator = true;
        }),
        new("day-view", 700, 560, (c, _) =>
        {
            c.View = BuiltInViews.TimeGridDay;
            c.ScrollTime = TimeSpan.FromHours(8);
            c.NowIndicator = true;
        }),
        new("list-view", 700, 480, (c, _) => c.View = BuiltInViews.ListWeek),
        new("timeline", 900, 300, (c, _) =>
        {
            c.View = BuiltInViews.TimelineDay;
            c.ScrollTime = TimeSpan.FromHours(8);
        }),
        new("toolbar-buttons", 900, 360, (c, t) =>
        {
            c.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay listWeek");
            c.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
            {
                [BuiltInViews.ListWeek] = t["Agenda", "予定一覧"],
            });
        }),
        new("week-numbers", 900, 560, (c, _) => c.WeekNumbers = true),
        new("highlighted-dates", 900, 560, (c, _) =>
            c.Engine.SetOption(CalendarOptionKeys.HighlightedDates, new[] { new DateTime(2026, 12, 24), new DateTime(2026, 12, 25), new DateTime(2026, 12, 31) })),
        new("more-link", 900, 560, (c, _) => c.DayMaxEvents = true),
        new("background-events", 900, 560, (c, t) =>
        {
            c.View = BuiltInViews.TimeGridWeek;
            c.ScrollTime = TimeSpan.FromHours(8);
            c.CalendarEvents = Events(t).Concat(new[]
            {
                new EventInput { Start = Now.Date.AddDays(1).AddHours(12), End = Now.Date.AddDays(1).AddHours(13), Display = EventDisplay.Background, Color = "#FDCB6E" },
                new EventInput { Start = Now.Date.AddDays(2).AddHours(9), End = Now.Date.AddDays(2).AddHours(17), Display = EventDisplay.Background },
            }).ToList();
        }),
        new("select", 900, 560, (c, _) =>
        {
            c.View = BuiltInViews.TimeGridWeek;
            c.ScrollTime = TimeSpan.FromHours(8);
            c.Selectable = true;
            var start = new DateHit(Now.Date.AddDays(2).AddHours(13), false);
            var end = new DateHit(Now.Date.AddDays(2).AddHours(15), false);
            var interaction = c.Engine.Interaction;
            interaction.PointerDownOnDate(start, new PointerPoint(0, 0));
            interaction.PointerMove(new PointerPoint(0, 100), end);
            interaction.PointerUp(new PointerPoint(0, 100), end);
        }),
        new("resource-columns", 900, 560, (c, t) =>
        {
            c.CalendarResources = Resources(t);
            c.View = BuiltInViews.ResourceTimeGridDay;
            c.ScrollTime = TimeSpan.FromHours(8);
        }),
        new("resource-timeline", 900, 320, (c, t) =>
        {
            c.CalendarResources = Resources(t);
            c.View = BuiltInViews.ResourceTimelineDay;
            c.ScrollTime = TimeSpan.FromHours(8);
        }),
        new("resource-timeline-week", 900, 320, (c, t) =>
        {
            c.CalendarResources = Resources(t);
            c.View = BuiltInViews.ResourceTimelineWeek;
        }),
        new("dark-theme", 900, 560, (c, _) =>
        {
            c.CalendarTheme = CalendarTheme.Dark;
            c.View = BuiltInViews.TimeGridWeek;
            c.ScrollTime = TimeSpan.FromHours(8);
            c.NowIndicator = true;
        }),
        // The window of the quick starts (docs/site/guide): three events around today
        new("quick-start", 900, 560, (c, t) =>
        {
            c.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
            c.CalendarEvents = new[]
            {
                new EventInput { Title = t["Meeting", "会議"], Start = Now.Date.AddHours(10), End = Now.Date.AddHours(11) },
                new EventInput { Title = t["Lunch", "ランチ"], Start = Now.Date.AddDays(1).AddHours(12), End = Now.Date.AddDays(1).AddHours(13), Color = "#E17055" },
                new EventInput { Title = t["Business trip", "出張"], Start = Now.Date.AddDays(2), End = Now.Date.AddDays(4), AllDay = true },
            };
        }),
        new("custom-view", 900, 480, (c, t) =>
        {
            c.Engine.SetOptions(o =>
            {
                var fourDays = o.Views["fourDays"];
                fourDays.Type = BuiltInViews.TimeGridDay;
                fourDays.Duration = CalendarDuration.FromDays(4);
                fourDays.Set(CalendarOptionKeys.TitleFormat, DateFormat.MediumDateRange);
                o.ButtonText = new Dictionary<string, string> { ["fourDays"] = t["4 days", "4 日間"] };
                o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays");
            });
            c.View = "fourDays";
            c.ScrollTime = TimeSpan.FromHours(8);
        }),
        new("valid-range", 900, 560, (c, _) =>
            c.Engine.SetOption(CalendarOptionKeys.ValidRange, new ValidRange(new DateTime(2026, 12, 7), new DateTime(2026, 12, 24)))),
        new("custom-theme", 900, 560, (c, _) =>
            c.CalendarTheme = CalendarTheme.Light
                .WithEventBackground("#2E7D32")
                .WithTodayBackground("#E8F5E9")
                .WithButtonActiveBackground("#C8E6C9")),
    };

    private static IReadOnlyList<ResourceInput> Resources(Texts t) => new[]
    {
        new ResourceInput
        {
            Id = "main", Title = t["Main building", "本館"], EventBackgroundColor = "#636E72",
            Children = new[]
            {
                new ResourceInput { Id = "a", Title = t["Room A", "会議室 A"], EventBackgroundColor = "#0984E3" },
                new ResourceInput { Id = "b", Title = t["Room B", "会議室 B"], EventBackgroundColor = "#00B894" },
            },
        },
        new ResourceInput { Id = "c", Title = t["Room C", "会議室 C"], EventBackgroundColor = "#E17055" },
    };

    private static IReadOnlyList<EventInput> Events(Texts t)
    {
        var today = Now.Date;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var list = new List<EventInput>
        {
            AllDay(t["Conference", "カンファレンス"], monday.AddDays(1), 3, "#E17055", "a"),
            AllDay(t["Business trip", "出張"], monday.AddDays(4), 4, "#00B894", "c"),
            AllDay(t["Holiday", "休日"], monday.AddDays(-5), 1, null),
            Timed(t["Daily stand-up", "朝会"], today.AddHours(9), 30, null, "a", "b"),
            Timed(t["Design review", "設計レビュー"], today.AddHours(13).AddMinutes(30), 90, "#6C5CE7", "b"),
            Timed(t["Lunch with Sam", "ランチ"], today.AddDays(1).AddHours(12), 60, "#FDCB6E", "c"),
            Timed(t["Pairing", "ペア作業"], today.AddDays(-1).AddHours(10), 120, "#0984E3", "a"),
            Timed(t["Interview", "面接"], today.AddDays(-1).AddHours(10).AddMinutes(30), 60, "#00B894", "b"),
            Timed(t["Workshop", "ワークショップ"], today.AddHours(10), 150, null, "c"),
            Timed(t["Customer call", "顧客との電話"], today.AddHours(15), 60, null, "a"),
            Timed(t["Sprint planning", "スプリント計画"], today.AddDays(1).AddHours(9).AddMinutes(30), 90, null, "b"),
            new EventInput
            {
                Start = monday.AddDays(14), End = monday.AddDays(19), AllDay = true, Display = EventDisplay.Background,
            },
        };
        var busy = today.AddDays(7);
        for (var i = 0; i < 6; i++)
        {
            list.Add(Timed(t["Meeting ", "打ち合わせ "] + (i + 1), busy.AddHours(9 + i), 45, null, ((char)('a' + i % 3)).ToString()));
        }
        if (list.Any(e => e.Color == "#FDCB6E")) list.First(e => e.Color == "#FDCB6E").TextColor = "#2D3436";
        return list;
    }

    private static EventInput AllDay(string title, DateTime start, int days, string? color, params string[] resources) => new()
    {
        Title = title, Start = start, End = start.AddDays(days), AllDay = true, Color = color, ResourceIds = resources,
    };

    private static EventInput Timed(string title, DateTime start, int minutes, string? color, params string[] resources) => new()
    {
        Title = title, Start = start, End = start.AddMinutes(minutes), Color = color, ResourceIds = resources,
    };
}
