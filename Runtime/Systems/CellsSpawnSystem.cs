namespace LazySloth.Grid
{
	using System.Collections.Generic;
	using Zenject;

	public class CellsSpawnSystem : IInitializable
	{
		private readonly GridModel _model;
		private readonly GridConfig _config;
		private readonly CellFacade.Factory _cellsFactory;

		public CellsSpawnSystem(
			GridModel model,
			GridConfig config,
			CellFacade.Factory cellsFactory
		)
		{
			_model = model;
			_config = config;
			_cellsFactory = cellsFactory;
		}

		public void Initialize()
		{
			var list = new List<ICellFacade>();

			foreach (var cellConfig in _config.Grid)
			{
				var cellFacade = _cellsFactory.Create(cellConfig);
				list.Add(cellFacade);
			}

			_model.SetGrid(list);
		}
	}
}