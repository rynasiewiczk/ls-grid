namespace LazySloth.Grid
{
	using Cameras;
	using NSubstitute;
	using NUnit.Framework;
	using UnityEngine;

	[TestFixture]
	public class GridCoordinatesServiceTests
	{
		private ICameras _cameras;
		private GridCoordinatesService _service;

		[SetUp]
		public void SetUp()
		{
			_cameras = Substitute.For<ICameras>();
			_service = new GridCoordinatesService(_cameras);
		}

		[Test]
		public void TryGetGridPosition_WhenNoMainCamera_ReturnsFalse()
		{
			// Arrange
			ICamera camera;
			_cameras.TryGetMainCamera(out camera).Returns(false);

			// Act
			var result = _service.TryGetGridPosition(Vector2.zero, out var gridPosition);

			// Assert
			Assert.IsFalse(result);
			Assert.AreEqual(new Vector2Int(-1, -1), gridPosition);
		}

		[Test]
		public void TryGetGridPosition_WhenRayDoesNotHitPlane_ReturnsFalse()
		{
			// Arrange
			var camera = Substitute.For<ICamera>();
			_cameras.TryGetMainCamera(out _).Returns(x =>
			{
				x[0] = camera;
				return true;
			});

			// Ray pointing away from the plane (upwards from y=1)
			var ray = new Ray(Vector3.up, Vector3.up);
			camera.ScreenPointToRay(Arg.Any<Vector2>()).Returns(ray);

			// Act
			var result = _service.TryGetGridPosition(Vector2.zero, out var gridPosition);

			// Assert
			Assert.IsFalse(result);
			Assert.AreEqual(new Vector2Int(-1, -1), gridPosition);
		}

		[Test]
		public void TryGetGridPosition_WhenRayHitsPlane_ReturnsTrueAndCorrectGridPosition()
		{
			// Arrange
			var camera = Substitute.For<ICamera>();
			_cameras.TryGetMainCamera(out _).Returns(x =>
			{
				x[0] = camera;
				return true;
			});

			// Plane is at y=0 with normal (0,1,0). 
			// Ray starting at (10, 10, 20) pointing down (0, -1, 0) should hit at (10, 0, 20)
			var ray = new Ray(new Vector3(10, 10, 20), Vector3.down);
			camera.ScreenPointToRay(Arg.Any<Vector2>()).Returns(ray);

			// Act
			var result = _service.TryGetGridPosition(Vector2.zero, out var gridPosition);

			// Assert
			Assert.IsTrue(result);
			// ZtoY() maps (10, 0, 20) to (10, 20)
			Assert.AreEqual(new Vector2Int(10, 20), gridPosition);
		}
	}
}