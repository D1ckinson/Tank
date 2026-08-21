using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class BiomeService : IBiomeService
	{
		private readonly GameConfig _gameConfig;
		private readonly IReadOnlySaveService _saveService;
		private readonly Dictionary<Biome, ILevelConfig[]> _biomeLevels;

		public BiomeService(
			GameConfig gameConfig,
			IReadOnlySaveService saveService)
		{
			_gameConfig = gameConfig.ThrowIfNull();
			_saveService = saveService.ThrowIfNull();
			_biomeLevels = SetBiomeLevels();
		}

		public int CurrentLevelIndexInBiome => GetCurrentLevelIndexInBiome();

		public Biome NextBiome => GetNextBiome();

		public Biome CurrentBiome => GetCurrentBiome();

		public ILevelConfig CurrentLevelConfig => CurrentBiomeConfigs[CurrentLevelIndexInBiome];

		public Material[] EnemyMaterials => _gameConfig.EnemyMaterials[CurrentBiome].ToArray();

		public ILevelConfig[] CurrentBiomeConfigs => _biomeLevels[GetCurrentBiome()];

		private Biome GetNextBiome()
		{
			Biome[] biomes = _gameConfig.BiomeOrder;
			Biome currentBiome = GetCurrentBiome();

			int biomeIndex = biomes.IndexOf(currentBiome);

			return biomes.GetCyclic(biomeIndex + 1);
		}

		private Dictionary<Biome, ILevelConfig[]> SetBiomeLevels()
		{
			Dictionary<Biome, ILevelConfig[]> biomeLevels = new();

			foreach (Biome biome in Constants.GetEnums<Biome>())
			{
				if (biome != Biome.None)
				{
					biomeLevels[biome] = _gameConfig.LevelConfigs.Where(config => config.Biome == biome).ToArray();
				}
			}

			return biomeLevels;
		}

		private int GetCurrentLevelIndexInBiome()
		{
			ILevelConfig[] currentConfigs = GetCurrentBiomeLevelConfigs();
			int levelIndex = _saveService.GameLevel % _gameConfig.LevelConfigs.Length;

			foreach (Biome biome in _gameConfig.BiomeOrder)
			{
				ILevelConfig[] configs = _biomeLevels[biome];

				if (configs == currentConfigs)
				{
					return levelIndex;
				}

				levelIndex -= configs.Length;
			}

			return 0;
		}

		private Biome GetCurrentBiome()
		{
			return GetCurrentBiomeLevelConfigs()[0].Biome;
		}

		private ILevelConfig[] GetCurrentBiomeLevelConfigs()
		{
			int levelIndex = _saveService.GameLevel % _gameConfig.LevelConfigs.Length;

			foreach (Biome biome in _gameConfig.BiomeOrder)
			{
				ILevelConfig[] levelConfigs = _biomeLevels[biome];
				int biomeLevelsCount = levelConfigs.Length;

				if (levelIndex >= biomeLevelsCount)
				{
					levelIndex -= biomeLevelsCount;

					continue;
				}

				return levelConfigs;
			}

			return _biomeLevels[_gameConfig.BiomeOrder[0]];
		}
	}
}
