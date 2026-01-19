namespace LazySloth.Grid
{
    using System;
    using UnityEngine;

    public enum GridDirection
    {
        None = -1,

        Left = 31456,
        Right = 425243,
        Up = 76564,
        Down = 92145,
    }

    public static class GridDirectionExtensions
    {
        public static readonly GridDirection[] FourDirections = { GridDirection.Left, GridDirection.Right, GridDirection.Up, GridDirection.Down };

        public static Vector2Int ToVector2Int(this GridDirection direction) =>
            direction switch
            {
                GridDirection.Left => Vector2Int.left,
                GridDirection.Right => Vector2Int.right,
                GridDirection.Up => Vector2Int.up,
                GridDirection.Down => Vector2Int.down,
                _ => Vector2Int.zero,
            };

        public static Vector3Int ToFlatVector3Int(this GridDirection direction) =>
            direction switch
            {
                GridDirection.Left => Vector3Int.left,
                GridDirection.Right => Vector3Int.right,
                GridDirection.Up => Vector3Int.forward,
                GridDirection.Down => Vector3Int.back,
                _ => Vector3Int.zero,
            };

        public static GridDirection Opposite(this GridDirection direction) =>
            direction switch
            {
                GridDirection.None => GridDirection.None,
                GridDirection.Left => GridDirection.Right,
                GridDirection.Right => GridDirection.Left,
                GridDirection.Up => GridDirection.Down,
                GridDirection.Down => GridDirection.Up,
                _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
            };

        public static void GetPerpendicularDirections(this GridDirection direction, out GridDirection perp1, out GridDirection perp2)
        {
            switch (direction)
            {
                case GridDirection.Left:
                case GridDirection.Right:
                    perp1 = GridDirection.Up;
                    perp2 = GridDirection.Down;
                    break;
                case GridDirection.Up:
                case GridDirection.Down:
                    perp1 = GridDirection.Left;
                    perp2 = GridDirection.Right;
                    break;
                case GridDirection.None:
                default:
                    perp1 = GridDirection.None;
                    perp2 = GridDirection.None;
                    break;
            }
        }
    }
}