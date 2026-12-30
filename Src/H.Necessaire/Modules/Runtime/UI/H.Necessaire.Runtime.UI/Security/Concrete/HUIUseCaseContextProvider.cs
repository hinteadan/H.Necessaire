using System;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security.Concrete
{
    internal class HUIUseCaseContextProvider : ImAUseCaseContextProvider, ImADependency
    {
        ImALogger log;
        HUISecurityContextProvider uiSecurityContextProvider;
        Func<Task<ConsumerIdentity>> consumerIdentityProvider;
        static readonly TimeSpan securityContextQuickCacheSlidingValidity = TimeSpan.FromSeconds(15);
        static readonly TimeSpan securityContextQuickCacheAbsoluteValidity = TimeSpan.FromSeconds(90);
        static EphemeralType<SecurityContext> securityContextQuickCache = null;
        public void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            log = dependencyProvider.GetLogger<HUIUseCaseContextProvider>();
            uiSecurityContextProvider = dependencyProvider.Get<HUISecurityContextProvider>();
            consumerIdentityProvider = () => dependencyProvider.Get<Func<Task<ConsumerIdentity>>>()?.Invoke() ?? (null as ConsumerIdentity).AsTask();
        }

        public async Task<UseCaseContext> GetCurrentContext()
        {
            SecurityContext securityContext = await BuildSecurityContext();
            return new UseCaseContext
            {
                SecurityContext = securityContext,
                OperationContext = await BuildOperationContext(securityContext),
            };
        }

        async Task<SecurityContext> BuildSecurityContext()
        {
            DateTime utcNow = DateTime.UtcNow;

            if (securityContextQuickCache?.IsActive() == true && securityContextQuickCache.AsOf + securityContextQuickCacheSlidingValidity >= utcNow)
            {
                securityContextQuickCache.AsOf = utcNow;
                return securityContextQuickCache.Payload;
            }

            SecurityContext securityContext = null;
            (await uiSecurityContextProvider.GetCurrentSecurityContext().LogWarning(log, "uiSecurityContextProvider.GetCurrentSecurityContext")).RefPayload(out securityContext);

            securityContextQuickCache = securityContextQuickCache ?? new EphemeralType<SecurityContext>();
            securityContextQuickCache.Payload = securityContext;
            securityContextQuickCache.AsOf = utcNow;
            securityContextQuickCache.ActiveAsOf(utcNow);
            securityContextQuickCache.ExpireIn(securityContextQuickCacheAbsoluteValidity);

            return securityContext;
        }

        async Task<OperationContext> BuildOperationContext(SecurityContext securityContext)
        {
            return new OperationContext
            {
                Consumer = await consumerIdentityProvider(),
                User = securityContext?.User,
            };
        }

        internal static void ClearQuickCache()
        {
            securityContextQuickCache = null;
        }
    }
}
