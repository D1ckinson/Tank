using System;

namespace Assets.Scripts.Tools.Interfaces
{
    public interface IReadOnlyReactiveFloat
    {
        public event Action Changed;
        public event Action<float> ChangedCurrent;
        public event Action<float, float> ChangedPreviousCurrent;

        public float Current { get; }
    }
}
