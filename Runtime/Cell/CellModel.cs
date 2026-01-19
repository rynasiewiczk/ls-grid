namespace LazySloth.Grid
{
	public class CellModel
	{
		private readonly ICellConfig _config;

		public CellProperties Properties { get; }
		public GridPosition Position => _config.Position;

		public CellModel(ICellConfig config)
		{
			_config = config;
			Properties = _config.Properties;
		}

		public bool IsWalkable() => _config.Properties.HasProperty<WalkableCellProperty>();
	}
}