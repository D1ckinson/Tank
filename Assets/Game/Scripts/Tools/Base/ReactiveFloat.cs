using System;
using Assets.Scripts.Tools.Interfaces;

namespace Assets.Scripts.Tools.Base
{
    public class ReactiveFloat : IReadOnlyReactiveFloat
    {
        private float _value;

        public ReactiveFloat(float value = default)
        {
            _value = value;
        }

        public event Action Changed;
        public event Action<float> ChangedCurrent;
        public event Action<float, float> ChangedPreviousCurrent;

        public float Current => _value;

        public void SetValue(float value)
        {
            float previous = _value;
            _value = value;

            if (_value.Approximately(previous) == false)
            {
                Changed?.Invoke();
                ChangedCurrent?.Invoke(_value);
                ChangedPreviousCurrent?.Invoke(previous, _value);
            }
        }
    }
}
