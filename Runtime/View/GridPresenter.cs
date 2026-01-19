namespace LazySloth.Grid
{
	using Zenject;

	public class GridPresenter : Kernel
	{
		private readonly GridModel _model;
		private readonly GridView _view;
		
		public GridPresenter(GridModel model, GridView view)
		{
			_model = model;
			_view = view;
		}
	}
}