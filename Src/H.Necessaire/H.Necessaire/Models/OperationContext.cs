using System;
using System.Linq;

namespace H.Necessaire
{
    public class OperationContext : IGuidIdentity
    {
        public static OperationContext Current => CallContext<OperationContext>.GetData(CallContextKey.OperationContext);

        public Guid ID { get; set; } = Guid.NewGuid();
        public ConsumerIdentity Consumer { get; set; }
        public UserInfo User { get; set; }
        public Note[] Parameters { get; set; }
        public Note[] Notes { get; set; }
        public DateTime AsOf { get; set; } = DateTime.UtcNow;

        public OperationContext Clone()
        {
            return new OperationContext {
                Consumer = Consumer,
                User = User,
                Parameters = Parameters?.Where(n => !n.IsEmpty()).ToArrayNullIfEmpty(),
                Notes = Notes?.Where(n => !n.IsEmpty()).ToArrayNullIfEmpty(),
            };
        }

        public OperationContext WithParameters(params Note[] parameters)
        {
            parameters = parameters?.Where(n => !n.IsEmpty()).ToArrayNullIfEmpty();

            parameters.ProcessStream(p => Parameters = Parameters.Set(p.ID, p.Value));

            return this;
        }
    }
}
