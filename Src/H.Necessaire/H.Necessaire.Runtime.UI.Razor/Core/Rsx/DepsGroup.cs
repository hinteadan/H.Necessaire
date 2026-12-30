using H.Necessaire.Runtime.UI.Security;

namespace H.Necessaire.Runtime.UI.Razor.Core.Rsx
{
    internal class DepsGroup : ImADependencyGroup
    {
        public void RegisterDependencies(ImADependencyRegistry dependencyRegistry)
        {
            dependencyRegistry.Register<ImAStorageService<string, HUISecurityContext>>(() => new HUISecurityContextIndexedDbStore());
        }
    }
}
