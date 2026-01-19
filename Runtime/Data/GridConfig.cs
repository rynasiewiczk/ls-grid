namespace LazySloth.Grid
{
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using Sirenix.OdinInspector;
	using UnityEngine;

	[Serializable]
	public class GridConfig
	{
		[SerializeField, Required] private bool _withView = true;
		[SerializeReference, Required] private List<ICellConfig> _grid;

		public bool WithView => _withView;
		public IReadOnlyList<ICellConfig> Grid => _grid;

		public GridConfig(bool withView, IReadOnlyList<ICellConfig> grid)
		{
			_withView = withView;
			_grid = grid.ToList();
		}

		public Vector2Int GetSize()
		{
			var xDistinct = _grid.Select(c => c.Position.x).Distinct().Count();
			var yDistinct = _grid.Select(c => c.Position.y).Distinct().Count();
			return new Vector2Int(xDistinct, yDistinct);
		}
	}
}