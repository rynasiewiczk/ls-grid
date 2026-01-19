namespace LazySloth.Grid
{
	using System.Collections.Generic;
	using NSubstitute;
	using NUnit.Framework;

	[TestFixture]
	public class CellFacadeTests
	{
		private CellModel _model;
		private ICellPositionService _positionService;
		private ICellSaveService _saveService;
		private CellFacade _cellFacade;
		private CellConfig _config;

		[SetUp]
		public void SetUp()
		{
			_config = new CellConfig(new GridPosition(1, 2), new List<CellProperty>());
			_model = new CellModel(_config);
			_positionService = Substitute.For<ICellPositionService>();
			_saveService = Substitute.For<ICellSaveService>();
			_cellFacade = new CellFacade(_model, _positionService, _saveService);
		}

		[Test]
		public void Position_ReturnsModelPosition()
		{
			// Act
			var result = _cellFacade.GridPosition;

			// Assert
			Assert.AreEqual(_model.Position, result);
			Assert.AreEqual(new GridPosition(1, 2), result);
		}

		[Test]
		public void Properties_ReturnsModelProperties()
		{
			// Act
			var result = _cellFacade.Properties;

			// Assert
			Assert.AreEqual(_model.Properties, result);
		}

		[Test]
		public void TryGetNeighbour_CallsPositionService()
		{
			// Arrange
			var direction = GridDirection.Right;
			var expectedCell = Substitute.For<ICellFacade>();
			_positionService.TryGetNeighbour(direction, out _).Returns(x =>
			{
				x[1] = expectedCell;
				return true;
			});

			// Act
			var result = _cellFacade.TryGetNeighbour(direction, out var outCell);

			// Assert
			Assert.IsTrue(result);
			Assert.AreEqual(expectedCell, outCell);
			_positionService.Received(1).TryGetNeighbour(direction, out _);
		}

		[Test]
		public void GetNeighbours_CallsPositionService()
		{
			// Arrange
			var neighboursMap = new Dictionary<GridDirection, ICellFacade>();

			// Act
			_cellFacade.GetNeighbours(ref neighboursMap);

			// Assert
			_positionService.Received(1).GetNeighbours(ref neighboursMap);
		}
	}
}