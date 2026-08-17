using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiServiceData
	{
		int Money { get; }
		
		int TankPrice { get; }
		
		int SpawnLevel { get; }
		
		int CurrentLevelIndexInBiome { get; }
		
		float LevelProgressNormalized { get; }
		
		Color ChargeIconColor { get; }
		
		IUiConfig UiConfig { get; }
		
		Biome NextBiome { get; }
		
		Biome CurrentBiome { get; }
		
		ILevelConfig[] CurrentBiomeConfigs { get; }
		
		IReadOnlyDictionary<Icon, Sprite> Icons { get; }
		
		IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
		
		IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		
		IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
	}
}
