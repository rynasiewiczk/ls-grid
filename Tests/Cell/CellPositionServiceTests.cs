namespace LazySloth.Grid
{
	using System.Collections.Generic;
	using NSubstitute;
	using NUnit.Framework;

	[TestFixture]
	public class CellPositionServiceTests
	{
		private CellModel _model;
		private IGridCellsService _gridCellsService;
		private CellPositionService _service;
		private CellConfig _config;

		[SetUp]
		public void SetUp()
		{
			_config = new CellConfig(new GridPosition(1, 1), new List<CellProperty>());
			_model = new CellModel(_config);
			_gridCellsService = Substitute.For<IGridCellsService>();
			_service = new CellPositionService(_model, _gridCellsService);
		}

		[Test]
		public void TryGetNeighbour_CallsCellsServiceWithCorrectPosition()
		{
			// Arrange
			const GridDirection direction = GridDirection.Right;
			var expectedPosition = _model.Position + direction;
			var expectedCell = Substitute.For<ICellFacade>();

			_gridCellsService.TryGetCell(expectedPosition, out var _)
				.Returns(x =>
				{
					x[1] = expectedCell;
					return true;
				});

			// Act
			var result = _service.TryGetNeighbour(direction, out var cell);

			// Assert
			Assert.IsTrue(result);
			Assert.AreEqual(expectedCell, cell);
			_gridCellsService.Received(1).TryGetCell(expectedPosition, out var _);
		}

		[Test]
		public void GetNeighbours_CallsCellsServiceForAllFourDirections()
		{
			// Arrange
			var dict = new Dictionary<GridDirection, ICellFacade>();
			var leftCell = Substitute.For<ICellFacade>();
			var rightCell = Substitute.For<ICellFacade>();
			var upCell = Substitute.For<ICellFacade>();
			var downCell = Substitute.For<ICellFacade>();

			SetupTryGetCell(GridDirection.Left, out leftCell);
			SetupTryGetCell(GridDirection.Right, out rightCell);
			SetupTryGetCell(GridDirection.Up, out upCell);
			SetupTryGetCell(GridDirection.Down, out downCell);

			// Act
			_service.GetNeighbours(ref dict);

			// Assert
			Assert.AreEqual(4, dict.Count);
			Assert.AreEqual(leftCell, dict[GridDirection.Left]);
			Assert.AreEqual(rightCell, dict[GridDirection.Right]);
			Assert.AreEqual(upCell, dict[GridDirection.Up]);
			Assert.AreEqual(downCell, dict[GridDirection.Down]);
		}

		private void SetupTryGetCell(GridDirection direction, out ICellFacade returnedCell)
		{
			returnedCell = Substitute.For<ICellFacade>();
			var cell = returnedCell;
			var position = _model.Position + direction;
			var anyFacade = Arg.Any<ICellFacade>();
			_gridCellsService.TryGetCell(position, out anyFacade)
				.Returns(x =>
				{
					x[1] = cell;
					return true;
				});
		}
	}
}