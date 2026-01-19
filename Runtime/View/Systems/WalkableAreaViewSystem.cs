namespace LazySloth.Grid
{
	using System;
	using System.Collections.Generic;
	using Zenject;

	public class WalkableAreaViewSystem : IInitializable, IDisposable
	{
		private readonly GridConfig _config;
		private readonly CellView.IPool _pool;

		private readonly List<CellView> _cells = new();

		public WalkableAreaViewSystem(GridConfig config, CellView.IPool pool)
		{
			_config = config;
			_pool = pool;
		}

		public void Initialize()
		{
			var grid = _config.Grid;
			foreach (var cellConfig in grid)
			{
				var cellView = _pool.Spawn(cellConfig);
				_cells.Add(cellView);
			}
		}

		public void Dispose()
		{
			foreach (var cell in _cells)
			{
				_pool.Despawn(cell);
			}
		}
	}
}