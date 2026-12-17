using System;
using System.Threading;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime
{
    public class HSessionDaemon : ImADaemon
    {
#if DEBUG
        const bool isDebug = true;
#else
        const bool isDebug = false;
#endif
        readonly Func<CancellationToken, Task> sessionActionToRun;
        volatile bool isRunning = false;
        static readonly TimeSpan startingSemaphoreTimeout = isDebug ? TimeSpan.FromSeconds(3) : TimeSpan.FromMinutes(5);
        readonly SemaphoreSlim startStopSemaphore = new SemaphoreSlim(1, 1);
        CancellationTokenSource stopper = null;
        Task sessionRunningActionTask = null;
        ImALogger log;
        ImACancellationManager cnclMgr;
        public HSessionDaemon(ImADependencyProvider dependencyProvider, Func<CancellationToken, Task> sessionActionToRun)
        {
            this.sessionActionToRun = sessionActionToRun ?? throw new ArgumentNullException(nameof(sessionActionToRun), $"{nameof(sessionActionToRun)} cannot be null");
            log = dependencyProvider.GetLogger<HSessionDaemon>();
            cnclMgr = dependencyProvider.Get<ImACancellationManager>();
        }

        public async Task Start(CancellationToken? cancellationToken = null)
        {
            if (isRunning) return;

            if (!(await HSafe.Run(async () => await startStopSemaphore.WaitAsync(startingSemaphoreTimeout, cnclMgr.Token))).RefPayload(out var isOK) || !isOK)
                return;

            using (new ScopedRunner(null, _ => startStopSemaphore.Release()))
            {
                if (isRunning)
                    return;

                if (stopper != null)
                    HSafe.Run(() => stopper.Dispose());
                stopper = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken ?? CancellationToken.None, cnclMgr.Token);

                RunSessionAction(stopper.Token).RefTo(out sessionRunningActionTask).DontWait();
            }
        }

        public async Task Stop(CancellationToken? cancellationToken = null)
        {
            if (!isRunning || stopper is null) return;

            if (!(await HSafe.Run(async () => await startStopSemaphore.WaitAsync(startingSemaphoreTimeout, cnclMgr.Token))).RefPayload(out var isOK) || !isOK)
                return;

            using (new ScopedRunner(null, _ => startStopSemaphore.Release()))
            {
                HSafe.Run(() => stopper.Cancel());
                if (sessionRunningActionTask != null)
                    await HSafe.Run(async () => await MaxWait(sessionRunningActionTask, startingSemaphoreTimeout, cnclMgr.Token));
                HSafe.Run(() =>
                {
                    if (sessionRunningActionTask?.IsCompleted == true)
                    {
                        HSafe.Run(() => stopper.Dispose());
                        stopper = null;
                    }
                });
            }
        }

        async Task RunSessionAction(CancellationToken cancelToken)
        {
            isRunning = true;
            using (new ScopedRunner(null, _ => isRunning = false))
            {
                using (await log.LogInfoDuration(nameof(RunSessionAction), "🔁"))
                {
                    await HSafe.Run(async () => await sessionActionToRun(cancelToken), tag: nameof(RunSessionAction)).LogError(log, nameof(RunSessionAction));
                }
            }
        }

        async Task MaxWait(Task task, TimeSpan maxWaitingTime, CancellationToken cancellationToken = default)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            if (task.IsCompleted)
            {
                await task.ConfigureAwait(false); // propagate result/exception
                return;
            }

            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                var delay = Task.Delay(maxWaitingTime, cts.Token);
                var completed = await Task.WhenAny(task, delay).ConfigureAwait(false);

                if (completed == task)
                {
                    cts.Cancel(); // stop the timer so it doesn't linger
                    await task.ConfigureAwait(false);
                    return;
                }

                cancellationToken.ThrowIfCancellationRequested();
                throw new TimeoutException();
            }
        }
    }
}
