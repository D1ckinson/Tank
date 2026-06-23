using Assets.Game.Scripts.Core.Base;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ILevelConfig
	{
		public Biome Biome { get; }
		public LevelEnvironment Environment { get; }
		public LevelParameter LevelParameter { get; }
	}
}
