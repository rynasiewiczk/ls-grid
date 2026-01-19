namespace LazySloth.Grid
{
    using System.Collections.Generic;
    using System.Linq;

    public interface IGridCellsService
    {
        bool TryGetCell(GridPosition position, out ICellFacade cell);
    }

    public class GridCellsService : IGridCellsService
    {
        private readonly GridModel _model;

        public GridCellsService(GridModel model)
        {
            _model = model;
        }

        public bool TryGetCell(GridPosition position, out ICellFacade cell)
        {
            var grid = _model.Grid;
            if (grid != null) { return TryGetValue(grid.Cells, position, out cell); }

            cell = null;
            return false;
        }

        private bool TryGetValue(ICellFacade[,] grid, GridPosition gridPosition, out ICellFacade cell)
        {
            cell = null;
            if (gridPosition.x < 0 || gridPosition.x >= grid.GetLength(0)) { return false; }

            if (gridPosition.y < 0 || gridPosition.y >= grid.GetLength(1)) { return false; }

            cell = grid[gridPosition.x, gridPosition.y];
            return true;
        }
    }
}