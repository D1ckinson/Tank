using System.Collections.Generic;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class LevelSetter : ILevelSetter
	{
		private readonly IReadOnlyDictionary<Biome, Material> _skyboxes;
		private readonly IReadOnlyDictionary<Biome, Color> _fogColors;
		private readonly ILevelConfig[] _levelConfigs;

		public LevelSetter(ILevelSetterData levelSetterData)
		{
			levelSetterData.ThrowIfNull();

			_skyboxes = levelSetterData.Skyboxes;
			_fogColors = levelSetterData.FogColors;
			_levelConfigs = levelSetterData.LevelConfigs;
		}

		public LevelEnvironment SetLevel(int number)
		{
			ILevelConfig levelConfig = _levelConfigs.GetCyclic(number);

			SetSkybox(levelConfig.Biome);

			return levelConfig.Environment.Instantiate();
		}

		private void SetSkybox(Biome biome)
		{
			RenderSettings.skybox = _skyboxes[biome];
			RenderSettings.fogColor = _fogColors[biome];

			DynamicGI.UpdateEnvironment();
		}
	}
}
