namespace LazySloth.Grid
{
	using Cameras;
	using Utilities;
	using UnityEngine;

	public class GridCoordinatesService
	{
		private readonly ICameras _cameras;
		private RaycastHit[] _hits;

		public GridCoordinatesService(ICameras cameras)
		{
			_cameras = cameras;
		}

		public bool TryGetGridPosition(Vector2 screenPosition, out Vector2Int gridPosition)
		{
			var plane = new Plane(Vector3.up, 0);
			if (!TryScreenToPlanePoint(plane, screenPosition, out var planePoint))
			{
				gridPosition = Vector2Int.one * -1;
				return false;
			}

			gridPosition = planePoint.ZtoY().ToVector2Int();
			return true;
		}
		
		private bool TryScreenToPlanePoint(Plane plane, in Vector2 screenPoint,  out Vector3 point)
		{
			if (!_cameras.TryGetMainCamera(out var camera))
			{
				point = default;
				return false;
			}

			var ray = GetRay(camera, screenPoint);
			if(plane.Raycast(ray, out var enter))
			{
				point = ray.GetPoint(enter);
				return true;
			}

			point = default;
			return false;
		}

		private Ray GetRay(ICamera camera, Vector2 screenPoint) => camera.ScreenPointToRay(screenPoint);
	}
}