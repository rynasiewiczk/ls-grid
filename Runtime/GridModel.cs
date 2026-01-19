namespace LazySloth.Grid
{
    using System.Collections.Generic;
    using System.Linq;
    using JetBrains.Annotations;
    using Observable;
    using UnityEngine;

    public class GridModel
    {
        private readonly ObservableEvent<GridPosition> _onGridClicked = new();
        private readonly ObservableEvent<CellClick> _onCellClicked = new();

        private readonly GridConfig _config;
        [CanBeNull] public Grid<ICellFacade> Grid { get; private set; }

        public IObservableEvent<GridPosition> OnGridClicked => _onGridClicked;
        public IObservableEvent<CellClick> OnCellClicked => _onCellClicked;
        public bool WithView => _config?.WithView ?? false;

        public GridModel(GridConfig config)
        {
            _config = config;
        }

        public void SetGrid(IReadOnlyList<ICellFacade> cells)
        {
            var list = cells.Select(cell => (cell.Position, cell)).ToList();
            Grid = new Grid<ICellFacade>(list);
        }

        public void ClickPosition(GridPosition gridPosition) => _onGridClicked.Fire(gridPosition);

        public void FireCellClicked(ICellFacade cell, Vector2 positionOnCell) => _onCellClicked.Fire(new CellClick(cell, positionOnCell));
    }
}