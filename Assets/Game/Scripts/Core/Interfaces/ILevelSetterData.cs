using System.Collections.Generic;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ILevelSetterData
	{
		ILevelConfig[] LevelConfigs { get; }
		
		IReadOnlyDictionary<Biome, Material> Skyboxes { get; }
		
		IReadOnlyDictionary<Biome, Color> FogColors { get; }
	}
}
