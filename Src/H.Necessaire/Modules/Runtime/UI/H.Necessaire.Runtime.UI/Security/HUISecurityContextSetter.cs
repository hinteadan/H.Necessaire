using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security
{
    public interface HUISecurityContextSetter
    {
        Task<OperationResult> UpdateCurrentSecurityContext(SecurityContext securityContext);
        Task<OperationResult> ClearCurrentSecurityContext();
    }
}
