namespace LazySloth.Grid
{
    using System;
    using InputFacade;
    using Zenject;

    public class GridInputSystem : IInitializable, IDisposable
    {
        private readonly GridModel _model;
        private readonly GridCoordinatesService _coordinatesService;
        private readonly IInput _input;

        public GridInputSystem(GridModel model, GridCoordinatesService coordinatesService, IInput input)
        {
            _model = model;
            _coordinatesService = coordinatesService;
            _input = input;
        }

        public void Initialize()
        {
            _input.IsInputDown.Subscribe(HandleCellClick);
        }

        public void Dispose()
        {
            _input.IsInputDown.Unsubscribe(HandleCellClick);
        }

        private void HandleCellClick(bool isInputDown)
        {
            if (!isInputDown) { return; }

            var inputPosition = _input.InputDownScreenPosition.Value;
            if (!_coordinatesService.TryGetGridPosition(inputPosition, out var gridPosition)) { return; }

            _model.ClickPosition(new GridPosition(gridPosition));
        }
    }
}