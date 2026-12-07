using H.Necessaire.Runtime.UI.Razor.Abstracts;
using Microsoft.AspNetCore.Components;

namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public partial class HProgressIndicator : HRazorComponentBase, IDisposable
    {
        [Parameter] public NumberInterval ProgressInterval { get; set; } = NumberInterval.Percent;
        [Parameter] public double ProgressValue { get; set; } = 0;
        [Parameter] public AutoRefreshConfig AutoRefresh { get; init; }
        bool isAutoRefreshEnabled => AutoRefresh?.ProgressValueProvider is not null;
        DataNormalizer percentNormalizer = null;
        double currentProgressPercent = 0;
        ProgressInfo CurrentProgressInfo { get; set; }
        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            EnsurePercentNormalizerIfNecessary();

            RefreshCurrentProgressPercent(ProgressValue);
        }

        CancellationTokenSource autoRefreshPeriodicTimerCts = null;
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            if (isAutoRefreshEnabled)
            {
                autoRefreshPeriodicTimerCts = new CancellationTokenSource();
                RunSelfRefresh().DontWait();
            }
        }
        public void Dispose()
        {
            if (autoRefreshPeriodicTimerCts is not null)
            {
                HSafe.Run(() => autoRefreshPeriodicTimerCts.Cancel());
                HSafe.Run(() => autoRefreshPeriodicTimerCts.Dispose());
            }
        }
        async Task RunSelfRefresh()
        {
            await HSafe.Run(async () => await Task.Delay(AutoRefresh.Interval, autoRefreshPeriodicTimerCts.Token));
            if (autoRefreshPeriodicTimerCts.IsCancellationRequested)
                return;

            using var timer = new PeriodicTimer(AutoRefresh.Interval);
            do
            {
                await HSafe.Run(async () =>
                {

                    if (!(await HSafe.Run(async () => await AutoRefresh.ProgressValueProvider())).RefPayload(out double newProgressValue))
                        return;

                    double previousProgressPercent = RefreshCurrentProgressPercent(newProgressValue);
                    if (previousProgressPercent == currentProgressPercent)
                        return;

                    if (AutoRefresh.OnProgress is not null)
                        await AutoRefresh.OnProgress(currentProgressPercent, newProgressValue, previousProgressPercent);

                    await SelfRefresh();
                });
            }
            while ((await HSafe.Run(async () => await timer.WaitForNextTickAsync(autoRefreshPeriodicTimerCts.Token))).RefPayload(out var isOK) && isOK);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newProgressValue"></param>
        /// <returns>Previous value</returns>
        double RefreshCurrentProgressPercent(double newProgressValue)
        {
            double previousProgressPercent = currentProgressPercent;
            currentProgressPercent = percentNormalizer?.Do(newProgressValue) ?? currentProgressPercent;
            RefreshCurrentProgressInfo(newProgressValue);
            return previousProgressPercent;
        }

        void RefreshCurrentProgressInfo(double progressValue)
        {
            CurrentProgressInfo = new ProgressInfo
            {
                ProgressValue = progressValue,
                ProgressPercent = currentProgressPercent,
            };
        }

        void EnsurePercentNormalizerIfNecessary()
        {
            if (ProgressInterval.IsInfinite)
            {
                percentNormalizer = null;
                return;
            }

            if (ProgressInterval.Min != percentNormalizer?.From.Min || ProgressInterval.Max != percentNormalizer?.From.Max)
            {
                percentNormalizer = DataNormalizer.Percent(ProgressInterval);
                return;
            }
        }

        DateTime latestRender = DateTime.MinValue;
        static readonly TimeSpan renderMinInterval = TimeSpan.FromMilliseconds(50);
        async Task SelfRefresh()
        {
            if (currentProgressPercent >= 100)
            {
                StateHasChanged();
                await Task.Delay(1); // let the browser paint
                return;
            }

            if (DateTime.UtcNow.RefTo(out var utcNow) - latestRender <= renderMinInterval)
                return;

            latestRender = utcNow;
            StateHasChanged();
            await Task.Delay(1); // let the browser paint
        }
    }
}
