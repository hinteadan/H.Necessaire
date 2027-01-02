namespace H.Necessaire.Runtime.Security.Managers.Concrete
{
    internal class SecurityRolesAndPermissionsManager : ImASecurityRolesAndPermissionsManager, ImADependency
    {
        ImALogger log;
        public void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            log = dependencyProvider.GetLogger<SecurityRolesAndPermissionsManager>();
        }
    }
}
