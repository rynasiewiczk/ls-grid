namespace LazySloth.Grid
{
    using System.Collections.Generic;
    using System.Linq;
    using NUnit.Framework;
    using UnityEngine;

    public class GridModelTests
    {
        [Test]
        public void SetGrid_SetsTheGrid()
        {
            // Arrange
            var cellConfig = new CellConfig(new Vector2Int(0, 0), new List<CellProperty>());
            var cellModel = new CellModel(cellConfig);
            var cellFacade = new CellFacade(cellModel, null, null);
            var gridConfig = new GridConfig(false, new List<ICellConfig> { cellConfig });
            var gridModel = new GridModel(gridConfig);

            var grid = new List<ICellFacade> {cellFacade};

            // Act
            gridModel.SetGrid(grid);

            // Assert
            foreach (var modelCell in gridModel.Grid!.Cells)
            {
                var gridCell = grid.First(x => x.Position == modelCell.Position);
                Assert.AreEqual(modelCell, gridCell);
            }
        }

        [Test]
        public void ClickPosition_FiresOnGridClickedEvent()
        {
            // Arrange
            var cellConfig = new CellConfig(new Vector2Int(0, 0), new List<CellProperty>());
            var gridConfig = new GridConfig(false, new List<ICellConfig> { cellConfig });
            var gridModel = new GridModel(gridConfig);
            var clickedPosition = new GridPosition(1, 2);
            GridPosition? result = null;
            gridModel.OnGridClicked.Subscribe(pos => result = pos);

            // Act
            gridModel.ClickPosition(clickedPosition);

            // Assert
            Assert.AreEqual(clickedPosition, result);
        }
    }
}