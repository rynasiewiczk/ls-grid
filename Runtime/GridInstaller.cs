namespace LazySloth.Grid
{
	using System;
	using UnityEngine;
	using Zenject;

	[Serializable]
	public class GridInstaller
	{
		[SerializeField] private GridViewInstaller _viewInstaller;
		[SerializeField] private CellInstaller _cellInstaller;

		public void Install(DiContainer container, GridConfig config)
		{
			container.Bind<GridFacade>().AsSingle().NonLazy();
			container.Bind<GridModel>().AsSingle().NonLazy();
			container.BindInstance(config).AsSingle().NonLazy();
			
			container.Bind<GridCoordinatesService>().AsSingle().NonLazy();
			container.BindInterfacesAndSelfTo<GridCellsService>().AsSingle().NonLazy();
			container.BindInterfacesAndSelfTo<GridSaveService>().AsSingle().NonLazy();

			container.BindInterfacesAndSelfTo<CellsSpawnSystem>().AsSingle().NonLazy();
			container.BindInterfacesAndSelfTo<GridInputSystem>().AsSingle().NonLazy();
			container.BindInterfacesAndSelfTo<FireCellClickedSystem>().AsSingle().NonLazy();

			container.BindFactory<ICellConfig, ICellFacade, CellFacade.Factory>()
			         .FromSubContainerResolve()
			         .ByMethod(_cellInstaller.Install)
			         .AsSingle().NonLazy();
			
			if (config.WithView)
			{
				container.BindInterfacesAndSelfTo<GridPresenter>()
				         .FromSubContainerResolve()
				         .ByMethod(_viewInstaller.Install).AsSingle().NonLazy();
			}
		}
	}
}