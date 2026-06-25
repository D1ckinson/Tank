using System.Collections.Generic;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IMenuWindowViewData
	{
		public int Money { get; }
		public Biome CurrentBiome { get; }
		public Biome NextBiome { get; }
		public int CurrentLevelIndexInBiome { get; }
		public ILevelConfig[] CurrentBiomeConfigs { get; }
		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
	}
}
