namespace LazySloth.Grid
{
    using System;
    using System.Collections.Generic;
    using Properties;

    [Serializable]
    public class CellProperties : Properties<CellProperty>
    {
        public CellProperties() { }

        public CellProperties(List<CellProperty> properties)
        {
            AddRange(properties);
        }

        public CellProperties(params CellProperty[] properties)
        {
            AddRange(properties);
        }
    }

    [Serializable]
    public abstract class CellProperty : IProperty<CellProperty>
    {
        public IProperty Copy() => DeepCopy();

        public abstract CellProperty DeepCopy();
    }
}