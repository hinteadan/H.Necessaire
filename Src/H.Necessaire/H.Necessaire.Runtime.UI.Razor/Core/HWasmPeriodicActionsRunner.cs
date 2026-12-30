namespace H.Necessaire.Runtime.UI.Razor.Core
{
    public class HWasmPeriodicActionsRunner
    {
        readonly CancellationToken externalCnclToken;
        CancellationTokenSource periodicActionsCts;
        readonly object periodicActionsCtsLocker = new();
        volatile bool isPeriodicActionsRunStarted = false;
        readonly object isPeriodicActionsRunStartedLocker = new();
        static readonly TimeSpan defaultPeriodicActionsInterval = TimeSpan.FromSeconds(17);
        readonly ImALogger log;
        readonly Func<Task> onAfterIterationRan;
        public HWasmPeriodicActionsRunner(ImALogger log, Func<Task> onAfterIterationRan, CancellationToken cancelToken)
        {
            this.log = log;
            this.onAfterIterationRan = onAfterIterationRan;
            externalCnclToken = cancelToken;
            periodicActionsCts = CancellationTokenSource.CreateLinkedTokenSource(externalCnclToken);
        }

        public void StopPeriodicActions()
        {
            lock (isPeriodicActionsRunStartedLocker)
            {
                if (!isPeriodicActionsRunStarted)
                    return;
            }

            lock (periodicActionsCtsLocker)
            {
                HSafe.Run(() => periodicActionsCts.Cancel());
                HSafe.Run(() => periodicActionsCts.Dispose());
                periodicActionsCts = CancellationTokenSource.CreateLinkedTokenSource(externalCnclToken);
            }
        }
        public void StartPeriodicActions(TimeSpan startDelay, TimeSpan interval, params Func<Task>[] periodicActions) => RunPeriodicActions(interval, periodicActions, delay: startDelay, periodicActionsCts.Token).DontWait();
        public void StartPeriodicActions(TimeSpan interval, params Func<Task>[] periodicActions) => RunPeriodicActions(interval, periodicActions, delay: null, periodicActionsCts.Token).DontWait();
        public void StartPeriodicActions(params Func<Task>[] periodicActions) => RunPeriodicActions(defaultPeriodicActionsInterval, periodicActions, delay: null, periodicActionsCts.Token).DontWait();
        async Task RunPeriodicActions(TimeSpan interval, Func<Task>[] periodicActions, TimeSpan? delay, CancellationToken cnclToken)
        {
            lock (isPeriodicActionsRunStartedLocker)
            {
                if (isPeriodicActionsRunStarted)
                    return;

                isPeriodicActionsRunStarted = true;
            }

            using var _s = new ScopedRunner(null, _ => { lock (isPeriodicActionsRunStartedLocker) { isPeriodicActionsRunStarted = false; } });

            periodicActions = periodicActions?.ToNoNullsArray();
            if (periodicActions.IsEmpty())
                return;

            await HSafe.Run(async () =>
            {
                if (delay != null)
                {
                    await HSafe.Run(async () => await Task.Delay(delay.Value, cnclToken));
                    if (cnclToken.IsCancellationRequested)
                        return;
                }

                using var timer = new PeriodicTimer(interval);

                do
                {
                    if (cnclToken.IsCancellationRequested)
                        return;

                    int actionIndex = -1;
                    foreach (Func<Task> action in periodicActions)
                    {
                        actionIndex++;

                        if (cnclToken.IsCancellationRequested)
                            return;

                        await HSafe.Run(action).LogError(log, $"PeriodicAction{actionIndex}");

                        if (cnclToken.IsCancellationRequested)
                            return;
                    }

                    if (cnclToken.IsCancellationRequested)
                        return;

                    if (onAfterIterationRan != null)
                        await onAfterIterationRan.Invoke();

                    if (cnclToken.IsCancellationRequested)
                        return;
                }
                while (await timer.WaitForNextTickAsync(cnclToken));
            });
        }
    }
}
