using H.Necessaire.Runtime.Security.Resources;
using H.Necessaire.Runtime.Validation.Engines;
using System;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.Security.Managers.Concrete
{
    class UserIdentityManager : ImAUserIdentityManager, ImADependency
    {
        #region Construct
        ImAValidationEngine<UserInfo> userInfoValidationEngine;
        ImAUserInfoStorageResource userInfoStorageResource;
        public void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            userInfoStorageResource = dependencyProvider.Get<ImAUserInfoStorageResource>();
            userInfoValidationEngine = dependencyProvider.Get<ImAValidationEngine<UserInfo>>();
        }
        #endregion

        public async Task<OperationResult> CreateOrUpdateUser(UserInfo userInfo)
        {
            OperationResult result =
                await userInfoValidationEngine.ValidateEntity(userInfo);
            if (!result.IsSuccessful)
                return result;

            //We make sure ironmen are not injected
            //They must come either from the ironmen provider or by explictly being set in storage
            userInfo.Notes = userInfo.Notes?.Remove(x => x.ID == "X-H.Necessaire-IsIronMan");

            await
                new Func<Task>(async () =>
                {
                    await userInfoStorageResource.SaveUser(userInfo);
                })
                .TryOrFailWithGrace(
                    onFail: ex => result = OperationResult.Fail(ex)
                );

            return result;
        }
    }
}
