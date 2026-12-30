using System;

namespace H.Necessaire.Runtime
{
    public class ConsumerScope : ScopedRunner
    {
        public ConsumerScope(ConsumerIdentity consumer)
            : base(
                onStart: () =>
                {
                    CallContext<ConsumerIdentity>.SetData(CallContextKey.ConsumerIdentity, consumer);
                    CallContext<Guid?>.SetData(CallContextKey.ConsumerID, consumer?.ID);
                },
                onStop: () =>
                {
                    CallContext<ConsumerIdentity>.ZapData(CallContextKey.ConsumerIdentity);
                    CallContext<Guid?>.ZapData(CallContextKey.ConsumerID);
                }
            )
        { }

        public ConsumerScope(OperationContext operationContext) : this(operationContext?.Consumer) { }
        public ConsumerScope(SyncRequest syncRequest) : this(syncRequest?.OperationContext) { }
    }
}
