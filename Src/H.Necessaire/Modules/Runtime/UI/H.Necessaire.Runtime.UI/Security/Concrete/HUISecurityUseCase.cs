using H.Necessaire.Runtime.UI.POCO;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security.Concrete
{
    internal class HUISecurityUseCase : UseCaseBase, ImAnHUISecurityUseCase
    {
        ImALogger log;
        ImASecurityUseCase securityUseCase;
        HUISecurityContextSetter uiSecurityContextSetter;

        public override void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            base.ReferDependencies(dependencyProvider);
            log = Logger;
            securityUseCase = dependencyProvider.Get<ImASecurityUseCase>();
            uiSecurityContextSetter = dependencyProvider.Get<HUISecurityContextSetter>();
        }

        public async Task<OperationResult<SecurityContext>> GetCurrentSecurityContext() => await VerifyCurrentAuth().LogError(log, "GetCurrentSecurityContext");

        public async Task<OperationResult<HUIAuthInfo>> VerifyExistingAuthIfAny()
        {
            var result = (await VerifyCurrentAuth()).Ref(out var res, out var auth).WithPayload(!res ? HUIAuthInfo.NotAuthenticated() : auth);
            await HUIAuthInfo.RaiseOnAuthInfoChangedIfNecessary(result.Payload);
            return result;
        }

        public async Task<OperationResult<HUIAuthInfo>> VerifyExistingAuthAndTryRefreshExpiredTokenIfAny()
        {
            OperationResult<HUIAuthInfo> result = "Not yet started";

            if ((await VerifyCurrentAuth()).Ref(out var authChkRes, out var securityCtx))
                result = authChkRes.WithPayload<HUIAuthInfo>(securityCtx);

            else if ((securityCtx?.Auth?.AccessToken).IsEmpty())
                result = authChkRes.WithPayload(HUIAuthInfo.NotAuthenticated());

            else if (!(await securityUseCase.Refresh(new RefreshAccessTokenCommand { ExpiredAccessToken = securityCtx.Auth.AccessToken, RefreshToken = securityCtx.Auth.RefreshToken }).LogError(log, "securityUseCase.Refresh(RefreshAccessTokenCommand)")).Ref(out var refreshRes, out var refreshedSecurityContext))
                result = refreshRes.WithPayload(HUIAuthInfo.NotAuthenticated());

            else if (!(await uiSecurityContextSetter.UpdateCurrentSecurityContext(refreshedSecurityContext).LogError(log, "uiSecurityContextSetter.UpdateCurrentSecurityContext")).Ref(out var updRes))
                result = updRes.WithPayload(HUIAuthInfo.NotAuthenticated());

            else
            {
                HUIUseCaseContextProvider.ClearQuickCache();
                result = updRes.WithPayload<HUIAuthInfo>(securityCtx);
            }

            await HUIAuthInfo.RaiseOnAuthInfoChangedIfNecessary(result.Payload);

            return result;
        }

        public async Task<OperationResult> ClearAnyExistingAuth()
        {
            var result = await uiSecurityContextSetter.ClearCurrentSecurityContext().LogError(log, "uiSecurityContextSetter.ClearCurrentSecurityContext");
            if (result)
                HUIUseCaseContextProvider.ClearQuickCache();
            await HUIAuthInfo.RaiseOnAuthInfoChangedIfNecessary(HUIAuthInfo.NotAuthenticated());
            return result;
        }

        public async Task<OperationResult<HUIAuthInfo>> AuthWithCredentials(string username, string password)
        {
            OperationResult<HUIAuthInfo> result = "Not yet started";

            if (!(await securityUseCase.Login(new LoginCommand { Username = username, Password = password }).LogError(log, "securityUseCase.Login(LoginCommand)")).Ref(out var loginRes, out var loginSecurityContext))
                result = loginRes.Display("Invalid Credentials").WithPayload(HUIAuthInfo.NotAuthenticated());

            else if (!(await uiSecurityContextSetter.UpdateCurrentSecurityContext(loginSecurityContext).LogError(log, "uiSecurityContextSetter.UpdateCurrentSecurityContext")).Ref(out var updRes))
                result = updRes.Display("Cannot update the local security context").WithPayload(HUIAuthInfo.NotAuthenticated());

            else
            {
                HUIUseCaseContextProvider.ClearQuickCache();
                result = updRes.WithPayload<HUIAuthInfo>(loginSecurityContext);
            }

            await HUIAuthInfo.RaiseOnAuthInfoChangedIfNecessary(result.Payload);

            return result.AndIf(result, _ => result.Display("Successfully Logged On"));
        }

        static readonly TimeSpan accessTokenAboutToExpireDesiredSpan = TimeSpan.FromMinutes(2.5);
        static readonly SemaphoreSlim verifyCurrentAuthSemaphore = new SemaphoreSlim(1, 1);
        static readonly TimeSpan verifyCurrentAuthSemaphoreTimeout = TimeSpan.FromSeconds(90);
        async Task<OperationResult<SecurityContext>> VerifyCurrentAuth()
        {
            if (!(await HSafe.Run(async () => await verifyCurrentAuthSemaphore.WaitAsync(verifyCurrentAuthSemaphoreTimeout))).RefPayload(out var hasEntered) || !hasEntered)
                return "Timed-out as other requests are pending";

            using (new ScopedRunner(null, _ => verifyCurrentAuthSemaphore.Release()))
            {
                if (!(await EnsureAuthenticationType(WellKnownAccessTokenType.Bearer)).Ref(out var authRes, out UseCaseContext ctx))
                    return authRes.DoNotLog().WithoutPayload<SecurityContext>();

                TimeSpan accessTokenValidFor = ctx?.SecurityContext?.Auth?.AccessTokenValidFor ?? TimeSpan.Zero;
                TimeSpan accessTokenAboutToExpireSpan = accessTokenAboutToExpireDesiredSpan >= accessTokenValidFor ? TimeSpan.Zero : accessTokenAboutToExpireDesiredSpan;

                if (!ctx.Chk(x => (x?.SecurityContext?.Auth?.AccessToken).IsNotEmpty() && x.SecurityContext.Auth.AccessTokenGeneratedAt.EnsureUtc() <= DateTime.UtcNow && x.SecurityContext.Auth.AccessTokenExpiresAt.EnsureUtc() > DateTime.UtcNow - accessTokenAboutToExpireSpan, "Auth token missing, expired, about to expire or not yet active").Ref(out var chkRes))
                    return chkRes.DoNotLog().WithPayload(ctx.SecurityContext);

                return ctx.SecurityContext;
            }
        }
    }
}
