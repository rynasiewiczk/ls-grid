namespace LazySloth.Grid
{
    using Observable;
    using UnityEngine;

    public interface IGrid
    {
        public IReadOnlyObservableEvent<CellClick> OnCellClicked { get; }
        bool TryGetCell(Vector2Int position, out ICellFacade cell);
        GridConfig GetCurrentStateConfig();
    }
}