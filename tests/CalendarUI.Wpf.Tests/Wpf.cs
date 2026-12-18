using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace CalendarUI.Wpf.Tests
{
    /// <summary>
    /// Runs test code on a new STA thread with its own dispatcher (WPF needs STA; xUnit threads are MTA).
    /// The windows are shown off screen, so the tests need an interactive desktop session.
    /// </summary>
    internal static class Wpf
    {
        public static void Run(Action action)
        {
            CalendarUI.Wpf.Views.InteractiveSurface.SimulatedInput = true;
            Exception? error = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null) throw new Exception("Failed on the WPF thread: " + error.Message, error);
        }

        /// <summary>Process the queued work (layout, Loaded, posted scrolls) like an idle message loop.</summary>
        public static void DoEvents() =>
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));

        public static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T t) yield return t;
                foreach (var d in Descendants<T>(child)) yield return d;
            }
        }
    }
}
