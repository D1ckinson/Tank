using System;

namespace Assets.Scripts.Tools.Interfaces
{
	public interface IReadOnlyReactiveFloat
	{
		public event Action Changed;

		public event Action<float> ValueChanged;

		public event Action<float, float> ValueChanging;

		public float Current { get; }
	}
}
