namespace LazySloth.Grid
{
	using System;

	[Serializable]
	public class WalkableCellProperty : CellProperty
	{
		public override CellProperty DeepCopy() => new WalkableCellProperty();
	}
}