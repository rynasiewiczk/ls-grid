namespace LazySloth.Grid
{
	using System.Collections.Generic;
	using UnityEngine;
	using Zenject;

	public interface ICellFacade
	{
		GridPosition GridPosition { get; }
		CellProperties Properties { get; }
		bool TryGetNeighbour(GridDirection direction, out ICellFacade cell);
		void GetNeighbours(ref Dictionary<GridDirection, ICellFacade> neighboursMap);

		Vector2Int Position => GridPosition.Value;
		ICellConfig GetCurrentStateConfig();
	}

	public class CellFacade : ICellFacade
	{
		public class Factory : PlaceholderFactory<ICellConfig, ICellFacade> { }

		private readonly CellModel _model;
		private readonly ICellPositionService _positionService;
		private readonly ICellSaveService _saveService;

		public GridPosition GridPosition => _model.Position;
		public CellProperties Properties => _model.Properties;

		public CellFacade(CellModel model, ICellPositionService positionService, ICellSaveService saveService)
		{
			_model = model;
			_positionService = positionService;
			_saveService = saveService;
		}

		public bool TryGetNeighbour(GridDirection direction, out ICellFacade cell) => _positionService.TryGetNeighbour(direction, out cell);

		public void GetNeighbours(ref Dictionary<GridDirection, ICellFacade> neighboursMap) => _positionService.GetNeighbours(ref neighboursMap);

		public ICellConfig GetCurrentStateConfig() => _saveService.GetCurrentStateConfig();
	}
}