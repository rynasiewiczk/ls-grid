namespace LazySloth.Grid
{
    using System.Collections.Generic;

    public interface ICellSaveService
    {
        ICellConfig GetCurrentStateConfig();
    }

    public class CellSaveService : ICellSaveService
    {
        private readonly CellModel _model;
        private readonly List<CellProperty> _cache = new(4);

        public CellSaveService(CellModel model)
        {
            _model = model;
        }

        public ICellConfig GetCurrentStateConfig()
        {
            _cache.Clear();

            foreach (var property in _model.Properties.Props)
            {
                _cache.Add(property.DeepCopy());
            }

            var config = new CellConfig(_model.Position, _cache);
            return config;
        }
    }
}