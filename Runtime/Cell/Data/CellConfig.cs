namespace LazySloth.Grid
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public interface ICellConfig
    {
        GridPosition Position { get; }
        CellProperties Properties { get; }
        ICellConfig Copy();
    }

    [Serializable]
    public class CellConfig : ICellConfig
    {
        [SerializeField] private GridPosition _position;
        [SerializeField] private CellProperties _properties;

        public GridPosition Position => _position;
        public bool IsWalkable => HasProperty<WalkableCellProperty>();
        public CellProperties Properties => _properties;

        public CellConfig() { }

        public CellConfig(Vector2Int position, List<CellProperty> properties)
        {
            _position = new GridPosition(position);
            _properties = new CellProperties(properties);
        }

        public CellConfig(GridPosition position, List<CellProperty> properties)
        {
            _position = position;
            _properties = new CellProperties(properties);
        }

        public bool HasProperty<T>() where T : CellProperty => _properties.HasProperty<T>();

        public ICellConfig Copy() => new CellConfig(_position.Value, _properties.CopyList());
    }
}