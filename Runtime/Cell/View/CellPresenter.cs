namespace LazySloth.Grid
{
	public class CellPresenter
	{
		private readonly CellConfig _config;
		private readonly ICellView _view;

		public CellPresenter(CellConfig config, ICellView view)
		{
			_config = config;
			_view = view;
		}
	}
}