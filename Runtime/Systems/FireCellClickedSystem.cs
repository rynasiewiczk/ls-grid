namespace LazySloth.Grid
{
    using System;
    using Zenject;

    public class FireCellClickedSystem : IInitializable, IDisposable
    {
        private readonly GridModel _model;
        private readonly IGridCellsService _cellsService;

        public FireCellClickedSystem(
            GridModel model,
            IGridCellsService cellsService
            )
        {
            _model = model;
            _cellsService = cellsService;
        }

        public void Initialize()
        {
            _model.OnGridClicked.Subscribe(FireCellClick);
        }

        public void Dispose()
        {
            _model.OnGridClicked.Unsubscribe(FireCellClick);
        }

        private void FireCellClick(GridPosition position)
        {
            if (!_cellsService.TryGetCell(position, out var cell)) { return; }

            var positionInCellCoordinates = position.Value - cell.Position;
            _model.FireCellClicked(cell, positionInCellCoordinates);
        }
    }
}