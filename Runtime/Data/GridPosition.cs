// ReSharper disable InconsistentNaming

namespace LazySloth.Grid
{
    using UnityEngine;
    using System;

    [Serializable]
    public struct GridPosition : IEquatable<GridPosition>
    {
        [SerializeField] private Vector2Int _value;
        public Vector2Int Value => _value;
        public int x => Value.x;
        public int y => Value.y;

        public GridPosition(Vector2Int value) => _value = value;
        public GridPosition(int x, int y) => _value = new Vector2Int(x, y);

        public static GridPosition operator +(GridPosition p1, GridPosition p2) => new(p1.Value + p2.Value);
        public static GridPosition operator -(GridPosition p1, GridPosition p2) => new(p1.Value - p2.Value);

        public static GridPosition operator +(GridPosition position, GridDirection direction) => new(position.Value + direction.ToVector2Int());

        public static GridPosition operator +(GridDirection direction, GridPosition position) => new(position.Value + direction.ToVector2Int());

        public static implicit operator Vector2Int(GridPosition position) => position.Value;
        public static implicit operator GridPosition(Vector2Int position) => new(position);

        public Vector3 ToXZY(float yValue = 0) => new(Value.x, yValue, Value.y);

        public override string ToString() => Value.ToString();

        public GridPosition Copy() => new(Value);

        public static bool operator ==(GridPosition position1, GridPosition position2) => position1.Value == position2.Value;

        public static bool operator !=(GridPosition position1, GridPosition position2) => !(position1 == position2);

        public bool Equals(GridPosition other) => _value.Equals(other._value);

        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);

        public override int GetHashCode() => _value.GetHashCode();
    }
}