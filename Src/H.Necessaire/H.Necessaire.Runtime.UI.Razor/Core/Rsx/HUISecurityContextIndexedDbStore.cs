using H.Necessaire.Runtime.UI.Razor.Core.Storage;
using H.Necessaire.Runtime.UI.Security;
using Tavenem.Blazor.IndexedDB;

namespace H.Necessaire.Runtime.UI.Razor.Core.Rsx
{
    internal class HUISecurityContextIndexedDbStore : ImADependency, ImAStorageService<string, HUISecurityContext>
    {
        ImALogger log;
        Func<ImACancellationManager> cnclMgr;
        Func<IndexedDbStore> indexedDbStore;
        public void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            log = dependencyProvider.GetLogger<HUISecurityContextIndexedDbStore>();
            cnclMgr = () => dependencyProvider.Get<ImACancellationManager>();
            indexedDbStore = () => dependencyProvider.Get<HIndexedDbContext>().CoreDatabase["HsSecurityContext"];
        }

        public async Task<OperationResult> DeleteByID(string id)
        {
            return await HSafe.Run(async () => await indexedDbStore().RemoveItemAsync<IndexedDbStoreEntity<HUISecurityContext, string>>(id, cnclMgr().Token)).LogError(log, $"indexedDbStore.RemoveItemAsync({id})");
        }

        public async Task<OperationResult<string>[]> DeleteByIDs(params string[] ids)
        {
            ids = ids?.Distinct().ToNonEmptyArray();
            if (ids.IsEmpty())
                return [];

            OperationResult<string>[] results = new OperationResult<string>[ids.Length];
            int index = -1;
            foreach (string id in ids)
            {
                index++;
                results[index] = (await DeleteByID(id)).WithPayload(id);
            }

            return results;
        }

        public async Task<OperationResult<HUISecurityContext>> LoadByID(string id)
        {
            return await HSafe.Run(async () => (await indexedDbStore().GetItemAsync<IndexedDbStoreEntity<HUISecurityContext, string>>(id, cancellationToken: cnclMgr().Token))?.Data).LogError(log, $"indexedDbStore.GetItemAsync({id})");
        }

        public async Task<OperationResult<HUISecurityContext>[]> LoadByIDs(params string[] ids)
        {
            ids = ids?.Distinct().ToNonEmptyArray();
            if (ids.IsEmpty())
                return [];

            OperationResult<HUISecurityContext>[] results = new OperationResult<HUISecurityContext>[ids.Length];
            int index = -1;
            foreach (string id in ids)
            {
                index++;
                results[index] = (await LoadByID(id))?.MorphIf(x => x != null && !x, x => x.And(x => x.Payload = new HUISecurityContext() { ID = id }));
            }

            return results;
        }

        public async Task<OperationResult> Save(HUISecurityContext entity)
        {
            return await HSafe.Run(async () => (await indexedDbStore().StoreItemAsync<IndexedDbStoreEntity<HUISecurityContext, string>>(entity, cancellationToken: cnclMgr().Token))?.Data).LogError(log, $"indexedDbStore.StoreItemAsync({entity?.ID})");
        }
    }
}
