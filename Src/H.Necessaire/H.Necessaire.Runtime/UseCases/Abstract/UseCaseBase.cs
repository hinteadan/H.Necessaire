using H.Necessaire.Runtime.Security;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime
{
    public abstract class UseCaseBase : ImAUseCase, ImADependency
    {
        #region Construct
        const int httpStatusCodeUnauthorized = 401;

        const string noAuthReason = "This use case requires authentication. The current request is anonymous. Please authenticate and try again.";
        private ImAUseCaseContextProvider contextProvider;
        private ImALogger logger;
        public virtual void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            contextProvider = dependencyProvider.Get<ImAUseCaseContextProvider>();
            logger = dependencyProvider.GetLogger(this.GetType(), "H.Necessaire.Runtime");

            CallContext<Guid?>.SetData(CallContextKey.LoggingScopeID, Guid.NewGuid());

            if (HSafe.Run(() => GetCurrentContext().GetAwaiter().GetResult()).RefPayload(out var context))
            {
                CallContext<OperationContext>.SetData(CallContextKey.OperationContext, context?.OperationContext);
                CallContext<SecurityContext>.SetData(CallContextKey.SecurityContext, context?.SecurityContext);
            }           
        }
        #endregion

        protected ImALogger Logger => logger;

        protected async Task<UseCaseContext> GetCurrentContext()
        {
            if (contextProvider == null)
                return null;

            var context = await contextProvider.GetCurrentContext();

            CallContext<OperationContext>.SetData(CallContextKey.OperationContext, context?.OperationContext);
            CallContext<SecurityContext>.SetData(CallContextKey.SecurityContext, context?.SecurityContext);

            return context;
        }

        protected async Task<OperationResult<UseCaseContext>> EnsureAuthentication()
        {
            UseCaseContext useCaseContext = await GetCurrentContext();

            OperationResult<UseCaseContext> result =
                useCaseContext?.SecurityContext == null
                ? OperationResult
                .Fail(noAuthReason)
                .Display(noAuthReason)
                .WithPayload(
                    (useCaseContext ?? new UseCaseContext())
                    .And(x => x.FailContext = new UseCaseFailContext
                    {
                        ReasonCode = httpStatusCodeUnauthorized,
                        ReasonPhrase = noAuthReason,
                    })
                )
                : OperationResult.Win().WithPayload(useCaseContext);

            return result;
        }

        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationType(params string[] acceptedAuthTypes)
        {
            OperationResult<UseCaseContext> result = await EnsureAuthentication();

            if (!acceptedAuthTypes?.Any() ?? true)
            {
                result
                    = OperationResult
                    .Fail("Accepted auth types are NOT specified, therefore any auth type is denied.")
                    .Display("The provided authentication type is not supported for this use case")
                    .WithPayload(
                        (result?.Payload ?? new UseCaseContext())
                        .And(x => x.FailContext = new UseCaseFailContext
                        {
                            ReasonCode = httpStatusCodeUnauthorized,
                            ReasonPhrase = "Accepted auth types are NOT specified, therefore any auth type is denied.",
                        })
                    );
                return result;
            }

            if (result?.Payload?.SecurityContext?.Auth?.AccessTokenType == null)
            {
                result
                    = OperationResult
                    .Fail("Access token type is NOT specfied in the current context, therefore access is denied")
                    .Display("The provided authentication type is not supported for this use case")
                    .WithPayload(
                        (result?.Payload ?? new UseCaseContext())
                        .And(x => x.FailContext = new UseCaseFailContext
                        {
                            ReasonCode = httpStatusCodeUnauthorized,
                            ReasonPhrase = "Access token type is NOT specfied in the current context, therefore access is denied",
                        })
                    );
                return result;
            }

            if (!acceptedAuthTypes.Any(x => string.Equals(x, result.Payload.SecurityContext.Auth.AccessTokenType, StringComparison.OrdinalIgnoreCase)))
            {
                string reason = $"The current access token type ({result.Payload.SecurityContext.Auth.AccessTokenType}) is not accepted for the current use case, therefore access is denied. You must use one of the following authentication methods: {string.Join(", ", acceptedAuthTypes)}";
                result
                    = OperationResult
                    .Fail(reason)
                    .Display(reason)
                    .WithPayload(
                        (result?.Payload ?? new UseCaseContext())
                        .And(x => x.FailContext = new UseCaseFailContext
                        {
                            ReasonCode = httpStatusCodeUnauthorized,
                            ReasonPhrase = reason,
                        })
                    );
                return result;
            }

            return result;
        }

        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationAndPermissions(params PermissionClaim[] permissionClaims)
        {
            OperationResult<UseCaseContext> authResult = await EnsureAuthentication();
            if (!authResult.IsSuccessful)
                return authResult;

            return CheckPermissions(authResult.Payload?.SecurityContext, permissionClaims).WithPayload(authResult.Payload);
        }

        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationTypeAndPermissions(string[] acceptedAuthTypes, params PermissionClaim[] permissionClaims)
        {
            OperationResult<UseCaseContext> authResult = await EnsureAuthenticationType(acceptedAuthTypes);
            if (!authResult.IsSuccessful)
                return authResult;

            return CheckPermissions(authResult.Payload?.SecurityContext, permissionClaims).WithPayload(authResult.Payload);
        }


        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationOnExternalCallOnly()
            => !UseCaseCallScope.IsExternalUseCaseCall ? OperationResult.Win().WithoutPayload<UseCaseContext>() : await EnsureAuthentication();
        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationTypeOnExternalCallOnly(params string[] acceptedAuthTypes)
            => !UseCaseCallScope.IsExternalUseCaseCall ? OperationResult.Win().WithoutPayload<UseCaseContext>() : await EnsureAuthenticationType(acceptedAuthTypes);
        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationAndPermissionsOnExternalCallOnly(params PermissionClaim[] permissionClaims)
            => !UseCaseCallScope.IsExternalUseCaseCall ? OperationResult.Win().WithoutPayload<UseCaseContext>() : await EnsureAuthenticationAndPermissions(permissionClaims);
        protected async Task<OperationResult<UseCaseContext>> EnsureAuthenticationTypeAndPermissionsOnExternalCallOnly(string[] acceptedAuthTypes, params PermissionClaim[] permissionClaims)
            => !UseCaseCallScope.IsExternalUseCaseCall ? OperationResult.Win().WithoutPayload<UseCaseContext>() : await EnsureAuthenticationTypeAndPermissions(acceptedAuthTypes, permissionClaims);


        private OperationResult CheckPermissions(SecurityContext securityContext, params PermissionClaim[] permissionClaims)
        {
            bool hasPermission = securityContext?.HasPermission(permissionClaims) == true;
            if (!hasPermission)
                return 
                    OperationResult
                    .Fail($"{securityContext?.User?.Username} doesn't have permissions to execute this operation")
                    .Display("Forbidden access due to insufficient permissions")
                    ;

            return OperationResult.Win();
        }
    }
}
