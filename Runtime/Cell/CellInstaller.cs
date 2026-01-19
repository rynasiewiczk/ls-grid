namespace LazySloth.Grid
{
    using System;
    using Zenject;

    [Serializable]
    public class CellInstaller
    {
        public void Install(DiContainer container, ICellConfig config)
        {
            container.Bind<CellModel>().AsSingle().NonLazy();
            container.Bind<ICellFacade>().To<CellFacade>().AsSingle().NonLazy();
            container.BindInstance(config).AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<CellPositionService>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<CellSaveService>().AsSingle().NonLazy();
        }
    }
}