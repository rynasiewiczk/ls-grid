namespace LazySloth.Grid
{
    using Observable;
    using UnityEngine;
    using Zenject;

    public class GridFacade : Kernel, IGrid
    {
        private readonly GridModel _model;
        private readonly IGridCellsService _cellsService;
        private readonly IGridSaveService _saveService;

        public IReadOnlyObservableEvent<CellClick> OnCellClicked => _model.OnCellClicked;

        public GridFacade(GridModel model, IGridCellsService cellsService, GridSaveService saveService)
        {
            _model = model;
            _cellsService = cellsService;
            _saveService = saveService;
        }

        public bool TryGetCell(Vector2Int position, out ICellFacade cell) => _cellsService.TryGetCell(position, out cell);

        public GridConfig GetCurrentStateConfig() => _saveService.GetCurrentStateConfig();
    }
}