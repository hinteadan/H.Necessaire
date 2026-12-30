using H.Necessaire.Serialization;
using System;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.Security.Concrete
{
    internal class HUISecurityContextMgr : ImADependency, HUISecurityContextProvider, HUISecurityContextSetter
    {
        ImALogger log;
        ImAStorageService<string, HUISecurityContext> securityContextStorage;
        ImACacher<HUISecurityContext> securityContextCache;
        ImACryptographer cryptographer;
        public void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            log = dependencyProvider.GetLogger<HUISecurityContextMgr>();
            securityContextStorage = dependencyProvider.Get<ImAStorageService<string, HUISecurityContext>>();
            securityContextCache = dependencyProvider.GetCacher<HUISecurityContext>();
            cryptographer = dependencyProvider.Get<ImACryptographer>();
        }

        public async Task<OperationResult> UpdateCurrentSecurityContext(SecurityContext securityContext)
        {
            HUISecurityContext hUISecurityContext = new HUISecurityContext(await cryptographer.Encrypt(securityContext.ToJsonObject()), securityContext?.Auth?.AccessTokenGeneratedAt, securityContext?.Auth?.AccessTokenValidFor);

            if (securityContextStorage != null)
                await HSafe.Run(async () => await securityContextStorage.Save(hUISecurityContext)).UnwrapToFirstFailOrLastWin().LogWarning(log, "securityContextStorage.Save");

            await securityContextCache.AddOrUpdate(hUISecurityContext.ID, id => hUISecurityContext.ToCacheableItem(id, hUISecurityContext.ExpiresAt).NoSlidingExpiration().AsTask());

            return true;
        }

        public async Task<OperationResult<SecurityContext>> GetCurrentSecurityContext()
        {
            HUISecurityContext hUISecurityContext = null;
            if ((await securityContextCache.TryGet(HUISecurityContext.DefaultID)).RefPayload(out hUISecurityContext))
                return await DecryptSecurityContext(hUISecurityContext);

            if (securityContextStorage != null)
            {
                if (!(await HSafe.Run(async () => await securityContextStorage.LoadByID(HUISecurityContext.DefaultID)).UnwrapToFirstFailOrLastWin().LogWarning(log, $"securityContextStorage.LoadByID({HUISecurityContext.DefaultID})")).Ref(out var storeRes, out hUISecurityContext))
                    return storeRes.WithoutPayload<SecurityContext>();

                await securityContextCache.AddOrUpdate(hUISecurityContext?.ID ?? HUISecurityContext.DefaultID, id => hUISecurityContext.ToCacheableItem(id, hUISecurityContext?.ExpiresAt).NoSlidingExpiration().AsTask());

                return await DecryptSecurityContext(hUISecurityContext);
            }

            return OperationResult.Fail("No Current Security Context").DoNotLog().WithoutPayload<SecurityContext>();
        }

        public async Task<OperationResult> ClearCurrentSecurityContext()
        {
            if (securityContextStorage != null)
                await HSafe.Run(async () => await securityContextStorage.DeleteByID(HUISecurityContext.DefaultID)).UnwrapToFirstFailOrLastWin().LogWarning(log, $"securityContextStorage.DeleteByID({HUISecurityContext.DefaultID})");

            await securityContextCache.Clear(HUISecurityContext.DefaultID);

            return true;
        }

        async Task<OperationResult<SecurityContext>> DecryptSecurityContext(HUISecurityContext hUISecurityContext)
        {
            if ((hUISecurityContext?.EncryptedSecurityContext).IsEmpty())
                return OperationResult.Fail("No Current Security Context").DoNotLog().WithoutPayload<SecurityContext>();

            if (!(await HSafe.Run(async () => await cryptographer.Decrypt(hUISecurityContext.EncryptedSecurityContext)).LogError(log, "cryptographer.Decrypt(hUISecurityContext.EncryptedSecurityContext)")).Ref(out var decryptRes, out var securityContextJsonString))
                return decryptRes.DoNotLog().WithoutPayload<SecurityContext>();

            if (!(await securityContextJsonString.TryJsonToObject<SecurityContext>().Ref(out var jsonRes, out var securityContext).LogError(log, "securityContextJsonString.TryJsonToObject<SecurityContext>()")))
                return jsonRes.DoNotLog().WithoutPayload<SecurityContext>();

            return securityContext;
        }
    }
}
