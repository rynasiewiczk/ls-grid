namespace LazySloth.Grid
{
    using System;
    using Observable;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class GridPose
    {
        [SerializeField, Required] private ObservableProperty<GridPosition> _gridPosition = new(new GridPosition());
        [SerializeField, Required] private GridDirection _direction = GridDirection.Right;

        public IObservableProperty<GridPosition> GridPosition => _gridPosition;
        public Vector2Int Position => GridPosition.Value;
        public GridDirection Direction => _direction;

        public GridPose(GridPosition gridPosition, GridDirection direction)
        {
            _gridPosition = new ObservableProperty<GridPosition>(gridPosition);
            _direction = direction;
        }

        public GridPose(Vector2Int position, GridDirection direction)
        {
            _gridPosition = new ObservableProperty<GridPosition>(new GridPosition(position));
            _direction = direction;
        }

        /// <summary>
        /// Set direction and position, in that order.
        /// The order (direction->position) is intentional,
        /// to have the direction updated when the position observable notifies subscribers.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="direction"></param>
        public void Update(GridPosition position, GridDirection direction)
        {
            //Intentionally in order direction -> position,
            //to have updated position in position's subscribers
            SetDirection(direction);
            SetPosition(position.Value);
        }

        public void SetPosition(Vector2Int position) => _gridPosition.Value = position;

        public void SetDirection(GridDirection direction) => _direction = direction;

        public GridPose Copy() => new(_gridPosition.Value, _direction);
    }
}