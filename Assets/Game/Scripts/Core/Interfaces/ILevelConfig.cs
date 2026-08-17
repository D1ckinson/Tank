using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ILevelConfig
	{
		LevelEnvironment Environment { get; }
		
		Biome Biome { get; }
		
		LevelParameter LevelParameter { get; }
	}
}
