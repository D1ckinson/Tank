using System.Collections.Generic;

namespace Assets.Game.Scripts.JuicyAnimation
{
	public interface IJuicyAnimatorData
	{
		IReadOnlyDictionary<JuicyType, JuicySettings> Settings { get; }
	}
}
