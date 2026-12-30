using System;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.Integration.BlazorWasm.Concrete
{
    internal class BlazorWasmIronManProviderResource : ImTheIronManProviderResource
    {
        public Task<UserInfo[]> GetIronMenByIds(params Guid[] ids)
        {
            return (null as UserInfo[]).AsTask();
        }

        public Task<string> GetPasswordFor(Guid ironManuserID)
        {
            return (null as string).AsTask();
        }

        public Task<UserInfo[]> SearchIronMen(UserInfoSearchCriteria searchCriteria)
        {
            return (null as UserInfo[]).AsTask();
        }
    }
}
