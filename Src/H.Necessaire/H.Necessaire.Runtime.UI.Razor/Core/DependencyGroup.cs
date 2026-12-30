namespace H.Necessaire.Runtime.UI.Razor.Core
{
    internal class DependencyGroup : ImADependencyGroup
    {
        public void RegisterDependencies(ImADependencyRegistry dependencyRegistry)
        {
            dependencyRegistry
                .Register<Storage.DependencyGroup>(() => new Storage.DependencyGroup())
                .Register<Rsx.DepsGroup>(() => new Rsx.DepsGroup())
                .Register<Managers.DependencyGroup>(() => new Managers.DependencyGroup())
                .Register<UseCases.DependencyGroup>(() => new UseCases.DependencyGroup())
                ;
        }
    }
}
