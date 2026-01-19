namespace LazySloth.Grid
{
	using System;
	using UnityEngine;
	using Zenject;

	[Serializable]
	public class GridViewInstaller
	{
		[SerializeField] private GridView _view;
		[SerializeField] private CellView _cellPrefab;
		[SerializeField] private Transform _cellsContainer;

		public void Install(DiContainer container)
		{
			container.Bind<GridPresenter>().AsSingle().NonLazy();
			container.BindInstance(_view).AsSingle().NonLazy();
			
			container.BindInterfacesAndSelfTo<WalkableAreaViewSystem>().AsSingle().NonLazy();
			
			container.BindMemoryPoolCustomInterface<CellView, CellView.Pool, CellView.IPool>()
			         .WithInitialSize(250)
			         .FromComponentInNewPrefab(_cellPrefab)
			         .UnderTransform(_cellsContainer)
			         .AsSingle().NonLazy();
		}
	}
}