using H.Necessaire.Runtime.UI.Security.Concrete;

namespace H.Necessaire.Runtime.UI.Security
{
    internal class DepsGroup : ImADependencyGroup
    {
        public void RegisterDependencies(ImADependencyRegistry dependencyRegistry)
        {
            dependencyRegistry.Register<Concrete.DepsGroup>(() => new Concrete.DepsGroup());

            dependencyRegistry.Register<HUISecurityContextProvider>(() => dependencyRegistry.Get<HUISecurityContextMgr>());
            dependencyRegistry.Register<HUISecurityContextSetter>(() => dependencyRegistry.Get<HUISecurityContextMgr>());

            dependencyRegistry.RegisterAlwaysNew<ImAnHUISecurityUseCase>(() => dependencyRegistry.Get<HUISecurityUseCase>());
        }
    }
}
