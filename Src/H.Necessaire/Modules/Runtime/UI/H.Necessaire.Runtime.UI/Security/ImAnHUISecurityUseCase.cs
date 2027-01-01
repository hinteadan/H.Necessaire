using H.Necessaire.Runtime.UI.POCO;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security
{
    public interface ImAnHUISecurityUseCase
    {
        Task<OperationResult<SecurityContext>> GetCurrentSecurityContext();
        Task<OperationResult<HUIAuthInfo>> VerifyExistingAuthIfAny();
        Task<OperationResult<HUIAuthInfo>> VerifyExistingAuthAndTryRefreshExpiredTokenIfAny();
        Task<OperationResult> ClearAnyExistingAuth();
        Task<OperationResult<HUIAuthInfo>> AuthWithCredentials(string username, string password);
    }
}
