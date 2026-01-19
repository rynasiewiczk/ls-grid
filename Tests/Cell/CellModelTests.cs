namespace LazySloth.Grid
{
    using NUnit.Framework;
    using System.Collections.Generic;

    public class CellModelTests
    {
        [Test]
        public void Position_ReturnsPositionFromConfig()
        {
            // Arrange
            var position = new GridPosition(1, 2);
            var config = new CellConfig(position, new List<CellProperty>());
            var cellModel = new CellModel(config);

            // Act
            var result = cellModel.Position;

            // Assert
            Assert.AreEqual(position, result);
        }

        [Test]
        public void IsWalkable_WalkablePropertyExists_ReturnsTrue()
        {
            // Arrange
            var properties = new List<CellProperty> { new WalkableCellProperty() };
            var config = new CellConfig(new GridPosition(0, 0), properties);
            var cellModel = new CellModel(config);

            // Act
            var result = cellModel.IsWalkable();

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsWalkable_WalkablePropertyDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var properties = new List<CellProperty>();
            var config = new CellConfig(new GridPosition(0, 0), properties);
            var cellModel = new CellModel(config);

            // Act
            var result = cellModel.IsWalkable();

            // Assert
            Assert.IsFalse(result);
        }
    }
}