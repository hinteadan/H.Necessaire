using H.Necessaire.Runtime.Integration.BlazorWasm.Abstract;
using System.Net.Http;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.Integration.BlazorWasm.Concrete
{
    internal class HttpApiSecurityUseCase : HttpApiUseCaseBase, ImASecurityUseCase
    {
        public HttpApiSecurityUseCase() : base("Security") { }

        public async Task<OperationResult<SecurityContext>> Login(LoginCommand command)
            => await RunHttpUseCaseRequest<SecurityContext>(() => new HttpRequestMessage(HttpMethod.Post, Url("Login")).And(x => x.Content = JsonContent(command)).ToWinResult().AsTask());

        public async Task<OperationResult<SecurityContext>> Refresh(RefreshAccessTokenCommand command)
            => await RunHttpUseCaseRequest<SecurityContext>(() => new HttpRequestMessage(HttpMethod.Post, Url("Refresh")).And(x => x.Content = JsonContent(command)).ToWinResult().AsTask());
    }
}
