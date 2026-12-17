using System;
using System.Threading;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime
{
    public class BackgroundServiceDaemon : ImADaemon
    {
        readonly Func<CancellationToken, Task> backgroundTask;
        readonly TimeSpan? startDelay = null;
        readonly TimeSpan backgroundTaskInterval = Timeout.InfiniteTimeSpan;
        readonly ImALogger log;
        readonly ImAPeriodicAction periodicAction;
        readonly ImACancellationManager cancellationManager;
        CancellationTokenSource killSwitch = null;
        readonly SemaphoreSlim startStopSemaphore = new SemaphoreSlim(1, 1);
        volatile bool isStarted = false;
        public BackgroundServiceDaemon(ImADependencyProvider dependencyProvider, Func<CancellationToken, Task> backgroundTask, TimeSpan backgroundTaskInterval, TimeSpan? startDelay = null)
        {
            this.backgroundTask = backgroundTask;
            this.startDelay = startDelay;
            this.backgroundTaskInterval = backgroundTaskInterval;
            this.log = dependencyProvider.GetLogger<BackgroundServiceDaemon>();
            this.periodicAction = dependencyProvider.Get<ImAPeriodicAction>();
            this.cancellationManager = dependencyProvider.Get<ImACancellationManager>();
        }

        public virtual async Task Start(CancellationToken? cancellationToken = null)
        {
            if (backgroundTask is null)
                return;

            if (isStarted)
                return;

            await startStopSemaphore.WaitAsync();
            using (new ScopedRunner(null, () => startStopSemaphore.Release()))
            {
                if (isStarted)
                    return;

                ReArm(cancellationToken);

                if (killSwitch.IsCancellationRequested)
                {
                    killSwitchRegistration.Dispose();
                    killSwitch.Dispose();
                    return;
                }

                if (startDelay != null)
                    periodicAction.StartDelayed(startDelay.Value, backgroundTaskInterval, async () => await SafelyRunBackgroundTask(killSwitch.Token));
                else
                    periodicAction.Start(backgroundTaskInterval, async () => await SafelyRunBackgroundTask(killSwitch.Token));

                isStarted = true;
            }
        }

        public virtual async Task Stop(CancellationToken? cancellationToken = null)
        {
            if (backgroundTask is null)
                return;

            await startStopSemaphore.WaitAsync();
            using (new ScopedRunner(null, () => startStopSemaphore.Release()))
            {
                if (!isStarted)
                    return;

                periodicAction.Stop();

                killSwitchRegistration.Dispose();
                killSwitch?.Dispose();

                isStarted = false;
            }
        }

        async Task SafelyRunBackgroundTask(CancellationToken cancellationToken)
        {
            await HSafe.Run(async () => await backgroundTask(cancellationToken)).LogError(log, nameof(SafelyRunBackgroundTask));
        }

        CancellationTokenRegistration killSwitchRegistration;
        void ReArm(CancellationToken? cancellationToken = null)
        {
            killSwitch = CancellationTokenSource.CreateLinkedTokenSource(cancellationManager?.Token ?? CancellationToken.None, cancellationToken ?? CancellationToken.None);

            killSwitchRegistration = killSwitch.Token.Register(() => _ = StopOnCancel());
        }

        Task StopOnCancel() => HSafe.Run(() => Stop()).LogError(log, nameof(StopOnCancel));
    }
}
