using H.Necessaire;

namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public partial class HReportedProgressIndicator
    {
        public class ProgressInfo
        {
            public string CurrentActionName { get; init; }
            public NumberInterval SourceInterval { get; init; }
            public double ProgressSourceValue { get; init; }
            public double PercentValue { get; init; }
            public string[] AdditionalInfo { get; init; }

            public static implicit operator ProgressInfo(ProgressEventArgs args)
                => args.MorphIfNotNull(x => new ProgressInfo
                {
                    AdditionalInfo = x.AdditionalInfo,
                    CurrentActionName = x.CurrentActionName,
                    PercentValue = x.PercentValue,
                    ProgressSourceValue = x.ProgressSourceValue,
                    SourceInterval = x.SourceInterval,
                });
        }
    }
}
