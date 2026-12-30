namespace H.Necessaire.Runtime
{
    public class OperationContextScope : ScopedRunner
    {
        public OperationContextScope(OperationContext operationContext)
            : base(
                onStart: () =>
                {
                    CallContext<OperationContext>.SetData(CallContextKey.OperationContext, operationContext);
                },
                onStop: () =>
                {
                    CallContext<OperationContext>.ZapData(CallContextKey.OperationContext);
                }
            )
        { }

        public OperationContextScope(SyncRequest syncRequest) : this(syncRequest?.OperationContext) { }
    }
}
