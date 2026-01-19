namespace LazySloth.Grid
{
    using System.Collections.Generic;

    public interface ICellPositionService
    {
        void GetNeighbours(ref Dictionary<GridDirection, ICellFacade> dict);
        bool TryGetNeighbour(GridDirection direction, out ICellFacade cell);
    }

    public class CellPositionService : ICellPositionService
    {
        private readonly CellModel _model;
        private readonly IGridCellsService _cellsService;

        public CellPositionService(CellModel model, IGridCellsService cellsService)
        {
            _model = model;
            _cellsService = cellsService;
        }

        public void GetNeighbours(ref Dictionary<GridDirection, ICellFacade> dict)
        {
            dict.Clear();
            var position = _model.Position;

            foreach (var direction in GridDirectionExtensions.FourDirections)
            {
                var neighbourPosition = position + direction;
                if (_cellsService.TryGetCell(neighbourPosition, out var cell)) { dict[direction] = cell; }
            }
        }

        public bool TryGetNeighbour(GridDirection direction, out ICellFacade cell)
        {
            var neighbourPosition = _model.Position + direction;
            return _cellsService.TryGetCell(neighbourPosition, out cell);
        }
    }
}