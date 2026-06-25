using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ILevelConfig
	{
		public Biome Biome { get; }
		public LevelEnvironment Environment { get; }
		public LevelParameter LevelParameter { get; }
	}
}
