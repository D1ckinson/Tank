using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IBiomeService
	{
		int CurrentLevelIndexInBiome { get; }

		Biome NextBiome { get; }

		Biome CurrentBiome { get; }

		ILevelConfig CurrentLevelConfig { get; }

		ILevelConfig[] CurrentBiomeConfigs { get; }

		Material[] EnemyMaterials { get; }
	}
}
