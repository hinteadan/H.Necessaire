namespace H.Necessaire.Runtime.UI.Security.Concrete
{
    internal class DepsGroup : ImADependencyGroup
    {
        public void RegisterDependencies(ImADependencyRegistry dependencyRegistry)
        {
            dependencyRegistry
                .Register<HUISecurityContextMgr>(() => new HUISecurityContextMgr())

                .RegisterAlwaysNew<HUISecurityUseCase>(() => new HUISecurityUseCase())
                ;

            if (!dependencyRegistry.HasTypeRegistered<ImAUseCaseContextProvider>())
                dependencyRegistry.RegisterAlwaysNew<ImAUseCaseContextProvider>(() => new HUIUseCaseContextProvider());
        }
    }
}
