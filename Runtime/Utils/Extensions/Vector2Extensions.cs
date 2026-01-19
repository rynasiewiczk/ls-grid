namespace LazySloth.Grid
{
    using UnityEngine;

    public static class Vector2Extensions
    {
        public static GridDirection ViewportPositionToGridDirection(this Vector2 viewportPosition)
        {
            Debug.Assert(viewportPosition is { x: >= 0, y: >= 0 } and { x: <= 1, y: <= 1 }, "Viewport position values should be between 0 and 1");

            if (Mathf.Approximately(viewportPosition.x, 0.5f) && Mathf.Approximately(viewportPosition.y, 0.5f)) { return GridDirection.None; }

            if (Mathf.Abs(viewportPosition.x) > Mathf.Abs(viewportPosition.y)) { return viewportPosition.x >= .5f ? GridDirection.Right : GridDirection.Left; }

            return viewportPosition.y >= .5f ? GridDirection.Up : GridDirection.Down;
        }

        public static GridDirection ToGridDirection(this Vector2Int v)
        {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) { return v.x > 0 ? GridDirection.Right : GridDirection.Left; }

            if (Mathf.Abs(v.y) > Mathf.Abs(v.x)) { return v.y > 0 ? GridDirection.Up : GridDirection.Down; }

            return GridDirection.None;
        }
    }
}