namespace LazySloth.Grid
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using _Project.Scripts.Utilities;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class Grid<T>
    {
        [SerializeReference, Required] private T[,] _cells;

        public T[,] Cells => _cells;
        public Vector2Int Size => _cells.GetSize();

        public T this[int x, int y] => _cells[x, y];

        public Grid() { }

        public Grid(IReadOnlyList<(Vector2Int, T)> cells)
        {
            var positions = cells.Select(c => c.Item1).ToList();
            _cells = new T[positions.Select(x => x.x).Distinct().Count(), positions.Select(y => y.y).Distinct().Count()];

            foreach (var cell in cells)
            {
                var position = cell.Item1;
                if (_cells.GetLength(0) <= position.x || _cells.GetLength(1) <= position.y)
                {
                    _cells[cell.Item1.x, cell.Item1.y] = cell.Item2;

                }

                _cells[cell.Item1.x, cell.Item1.y] = cell.Item2;
            }
        }

        public Grid(T[,] cells) => _cells = cells;
    }
}