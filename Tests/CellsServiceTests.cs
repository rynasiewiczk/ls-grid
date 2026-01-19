namespace LazySloth.Grid
{
    using System.Collections.Generic;
    using System.Linq;
    using NUnit.Framework;
    using UnityEngine;

    public class CellsServiceTests
    {
        private GridModel _gridModel;
        private IGridCellsService _gridCellsService;

        [SetUp]
        public void SetUp()
        {
            var gridConfig = new GridConfig(false, new List<ICellConfig>());
            _gridModel = new GridModel(gridConfig);
            _gridCellsService = new GridCellsService(_gridModel);
        }

        [Test]
        public void TryGetCell_ValidPosition_ReturnsTrueAndCell()
        {
            // Arrange
            var grid = SetGrid();
            var position = new GridPosition(1, 1);

            // Act
            var result = _gridCellsService.TryGetCell(position, out var outCell);

            // Assert
            Assert.IsTrue(result);

            var cell = grid.First(x => x.Position == position.Value);
            Assert.AreEqual(cell, outCell);
        }

        [Test]
        public void TryGetCell_InvalidPosition_NegativeX_ReturnsFalse()
        {
            // Arrange
            SetGrid();
            var position = new GridPosition(-1, 1);

            // Act
            var result = _gridCellsService.TryGetCell(position, out var outCell);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(outCell);
        }
        
        [Test]
        public void TryGetCell_InvalidPosition_NegativeY_ReturnsFalse()
        {
            // Arrange
            SetGrid();
            var position = new GridPosition(1, -1);

            // Act
            var result = _gridCellsService.TryGetCell(position, out var outCell);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(outCell);
        }

        [Test]
        public void TryGetCell_InvalidPosition_OutOfBoundsX_ReturnsFalse()
        {
            // Arrange
            SetGrid();
            var position = new GridPosition(2, 2);

            // Act
            var result = _gridCellsService.TryGetCell(position, out var outCell);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(outCell);
        }
        
        [Test]
        public void TryGetCell_InvalidPosition_OutOfBoundsY_ReturnsFalse()
        {
            // Arrange
            SetGrid();
            var position = new GridPosition(1, 2);

            // Act
            var result = _gridCellsService.TryGetCell(position, out var outCell);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(outCell);
        }

        private List<ICellFacade> SetGrid()
        {
            var config1 = new CellConfig(new Vector2Int(0, 0), new List<CellProperty>());
            var config2 = new CellConfig(new Vector2Int(0, 1), new List<CellProperty>());
            var config3 = new CellConfig(new Vector2Int(1, 0), new List<CellProperty>());
            var config4 = new CellConfig(new Vector2Int(1, 1), new List<CellProperty> {new WalkableCellProperty()});
            var model1 = new CellModel(config1);
            var model2 = new CellModel(config2);
            var model3 = new CellModel(config3);
            var model4 = new CellModel(config4);

            var cell1 = new CellFacade(model1, null, null);
            var cell2 = new CellFacade(model2, null, null);
            var cell3 = new CellFacade(model3, null, null);
            var cell4 = new CellFacade(model4, null, null);
            var grid = new List<ICellFacade> { cell1, cell2, cell3, cell4 };
            _gridModel.SetGrid(grid);
            return grid;
        }
    }
}