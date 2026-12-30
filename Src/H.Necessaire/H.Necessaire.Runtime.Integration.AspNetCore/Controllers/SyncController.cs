using H.Necessaire.Runtime.Security.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace H.Necessaire.Runtime.Integration.AspNetCore.Controllers
{
    [Route(HAspNetCoreConstants.ApiControllerBaseRoute)]
    [ApiController]
    public class SyncController : ControllerBase, ImASyncUseCase
    {
        #region Construct
        readonly ImASyncUseCase useCase;
        public SyncController
            (
            ImASyncUseCase useCase
            )
        {
            this.useCase = useCase;
        }
        #endregion

        [Route(nameof(Sync)), HttpPost]
        public async Task<OperationResult<SyncResponse>[]> Sync(SyncRequest[] syncRequests)
            => await HUseCase.AsExternal(async () => await useCase.Sync(syncRequests));
    }
}
