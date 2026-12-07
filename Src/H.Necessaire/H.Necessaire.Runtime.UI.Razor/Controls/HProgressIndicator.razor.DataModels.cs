namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public partial class HProgressIndicator
    {
        public class ProgressInfo
        {
            /// <summary>
            /// [0, 100]
            /// </summary>
            public double ProgressPercent { get; init; } = 0;

            /// <summary>
            /// The raw source value in the original interval, un-converted to percent
            /// </summary>
            public double ProgressValue { get; init; }
        }

        public class AutoRefreshConfig
        {
            public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(.17);
            public Func<Task<double>> ProgressValueProvider { get; init; } = null;

            /// <summary>
            /// This is by design NOT an EventCallback<double> so to not force a re-render on every progress report.
            /// The consumer decides if and when to trigger re-render by explicitly calling StateHasChanged() when it considers
            /// 
            /// Func params are as follows: (currentProgressPercent, newProgressValue, previousProgressPercent)
            ///  - currentProgressPercent [0-100]
            ///  - newProgressValue [raw as given by the ProgressValueProvider]
            ///  - previousProgressPercent [0-100]
            /// </summary>
            public Func<double, double, double, Task> OnProgress { get; init; }
        }
    }
}
