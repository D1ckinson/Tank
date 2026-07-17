using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiServiceData
	{
		public int Money { get; }
		public int TankPrice { get; }
		public int SpawnLevel { get; }
		public int CurrentLevelIndexInBiome { get; }
		public float LevelProgressNormalized { get; }
		public IUiConfig UiConfig { get; }
		public Biome NextBiome { get; }
		public Biome CurrentBiome { get; }
		public ILevelConfig[] CurrentBiomeConfigs { get; }
		public IReadOnlyDictionary<Icon, Sprite> Icons { get; }
		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
	}
}
