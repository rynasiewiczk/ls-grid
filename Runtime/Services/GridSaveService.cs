namespace LazySloth.Grid
{
    using System.Collections.Generic;
    using Logger;

    public interface IGridSaveService
    {
        GridConfig GetCurrentStateConfig();
    }

    public class GridSaveService : IGridSaveService
    {
        private readonly GridModel _model;
        private readonly ILogger _logger;

        public GridSaveService(GridModel model, ILogger logger)
        {
            _model = model;
            _logger = logger;
        }

        public GridConfig GetCurrentStateConfig()
        {
            var facadesGrid = _model.Grid;
            if (facadesGrid == null)
            {
                _logger.LogError("Trying to get current grid state, but the grid is null. Returning new, empty grid.");
                var emptyConfig = new GridConfig(_model.WithView, new List<ICellConfig>());
                return emptyConfig;
            }

            var cellConfigs = new List<ICellConfig>();
            foreach (var cell in facadesGrid.Cells)
            {
                var cellConfig = cell.GetCurrentStateConfig();
                cellConfigs.Add(cellConfig);
            }

            var config = new GridConfig(_model.WithView, cellConfigs);
            return config;
        }
    }
}