namespace LazySloth.Grid
{
	using UnityEngine;
	using Zenject;

	public class GridView : MonoBehaviour
	{
		public class Pool : MonoMemoryPool<CellConfig, GridView>
		{
			protected override void Reinitialize(CellConfig config, GridView item)
			{
				item.Setup(config);
			}
		}

		private void Setup(CellConfig config)
		{
			transform.position = config.Position.ToXZY();
		}
	}
}