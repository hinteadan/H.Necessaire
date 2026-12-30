using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security
{
    public interface HUISecurityContextProvider
    {
        Task<OperationResult<SecurityContext>> GetCurrentSecurityContext();
    }
}
