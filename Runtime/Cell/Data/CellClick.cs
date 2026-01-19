namespace LazySloth.Grid
{
    using UnityEngine;

    public class CellClick
    {
        public ICellFacade Cell { get; }
        public Vector2 ClickPositionInCellCoordinates { get; }

        public GridPosition GridPosition => Cell.GridPosition;
        public Vector2 Position => Cell.GridPosition.Value;

        public CellClick(ICellFacade cell, Vector2 clickPositionInCellCoordinates)
        {
            Cell = cell;
            ClickPositionInCellCoordinates = clickPositionInCellCoordinates;
        }
    }
}