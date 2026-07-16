using System.Collections.Generic;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ILevelSetterData
	{
		public IReadOnlyDictionary<Biome, Material> Skyboxes { get; }
		public ILevelConfig[] LevelConfigs { get; }
		public IReadOnlyDictionary<Biome, Color> FogColors { get; }
	}
}
