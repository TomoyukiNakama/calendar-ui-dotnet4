using System;
using System.Threading;
using Avalonia.Headless;

namespace CalendarUI.Avalonia.Tests
{
    /// <summary>
    /// Runs test code on the Avalonia headless UI thread.
    /// Avalonia.Headless.XUnit cannot be used on .NET Framework: it is compiled against
    /// xunit.execution.dotnet, while xUnit 2 on net48 ships xunit.execution.desktop, so
    /// [AvaloniaFact] tests are silently not discovered. Use plain [Fact] + Headless.Run instead.
    /// </summary>
    internal static class Headless
    {
        private static readonly Lazy<HeadlessUnitTestSession> Session =
            new Lazy<HeadlessUnitTestSession>(
                () => HeadlessUnitTestSession.StartNew(typeof(TestApp)),
                LazyThreadSafetyMode.ExecutionAndPublication);

        public static void Run(Action action) =>
            Session.Value.Dispatch(action, CancellationToken.None).GetAwaiter().GetResult();
    }
}
