namespace LazySloth.Grid
{
    using Observable;
    using UnityEngine;
    using Zenject;

    public interface ICellView
    {
        IObservableProperty<ICellConfig> Config { get; }
        void Setup(ICellConfig config);
    }

    [SelectionBase]
    public class CellView : MonoBehaviour, ICellView
    {
        public interface IPool : IMemoryPool
        {
            void Despawn(CellView item);
            CellView Spawn(ICellConfig param);
        }

        public class Pool : MonoMemoryPool<ICellConfig, CellView>, IPool
        {
            protected override void Reinitialize(ICellConfig config, CellView item) => item.Setup(config);
        }

        [SerializeField] private Collider _collider;

        private readonly ObservableProperty<ICellConfig> _config = new();

        public IObservableProperty<ICellConfig> Config => _config;

        public void Setup(ICellConfig config)
        {
            transform.position = config.Position.ToXZY();

            name = config.Position.ToString();
            _config.Value = config;
        }
    }
}