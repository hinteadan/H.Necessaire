using H.Necessaire.Runtime.Validation.Engines.Abstract;
using System.Linq;

namespace H.Necessaire.Runtime.Validation.Engines.Concrete
{
    class SecurityPermissionValidationEngine : ValidationEngineBase<Permission>
    {
        public SecurityPermissionValidationEngine()
            : base(
            x => x.Chk(p => p.IDTag.IsNotEmpty(), "A Permission's IDTag cannot be empty").AsTask()
            , x => x.Chk(p => p.IDTag.IsNotEmpty() && p.IDTag.NotIn(WellKnownPermissionIDTag.All.Select(w => w.Value), (pIDTag, allIDTag) => pIDTag.Is(allIDTag)), $"The Permission's IDTag is reserved, please choose another").AsTask()
            , x => x.Chk(p => OperationResult.Win().AndIf(p.DisplayName.IsEmpty(), r => r.Warn("DisplayName is empty, the IDTag will be used as display in most cases")), failReason: null).AsTask()
            , x => x.Chk(p => OperationResult.Win().AndIf(p.Level < PermissionLevel.Read, r => r.Warn("Permission's Level is lower than read, just double check if that's intented")), failReason: null).AsTask()
        )
        { }
    }
}
