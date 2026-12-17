using System.Threading;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime
{
    public abstract class HSessionDaemonBase : ImADaemon, ImADependency
    {
        HSessionDaemon sessionDaemon;
        public virtual void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            sessionDaemon = new HSessionDaemon(dependencyProvider, SessionActionToRun);
        }

        protected abstract Task SessionActionToRun(CancellationToken cnclToken);

        public virtual async Task Start(CancellationToken? cancellationToken = null)
            => await sessionDaemon.Start(cancellationToken);

        public virtual async Task Stop(CancellationToken? cancellationToken = null)
            => await sessionDaemon.Stop(cancellationToken);
    }
}
