using System.Collections.Generic;

namespace Assets.Game.Scripts.JuicyAnimation
{
	public interface IJuicyAnimatorData
	{
		public IReadOnlyDictionary<JuicyType, JuicySettings> Settings { get; }
	}
}
