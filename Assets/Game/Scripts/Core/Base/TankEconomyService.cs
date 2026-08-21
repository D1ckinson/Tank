using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class TankEconomyService : ITankEconomyService
	{
		private readonly GameConfig _gameConfig;
		private readonly IReadOnlySaveService _saveService;

		public TankEconomyService(GameConfig gameConfig, IReadOnlySaveService saveService)
		{
			_gameConfig = gameConfig.ThrowIfNull();
			_saveService = saveService.ThrowIfNull();
		}

		public int SpawnLevel => GetSpawnLevel();

		public int TankPrice => _gameConfig.TankPrice * (SpawnLevel + 1);

		public float LevelProgressNormalized => GetLevelProgressNormalized();

		private int TanksForFirstLevel => _gameConfig.TanksForLevelUp * 2;

		public int GetTankLevelByIndex(int index)
		{
			index.ThrowIfNegative();

			int tanksCount = _gameConfig.TankConfigs.Length;
			int maxTankLevel = _saveService.MaxTankLevel;

			if (index >= tanksCount)
			{
				Debug.LogWarning($"Config index {index} exceeds tank configs count {tanksCount}");

				return 0;
			}

			int tankLevel = maxTankLevel - ((maxTankLevel - index) % tanksCount);

			return tankLevel < 0 ? 0 : tankLevel;
		}

		private int GetSpawnLevel()
		{
			int boughtCount = _saveService.BoughtTanksCount;
			int tanksForNextLevels = _gameConfig.TanksForLevelUp;

			if (boughtCount < TanksForFirstLevel)
			{
				return 0;
			}

			int remainingCount = boughtCount - TanksForFirstLevel;

			return 1 + (remainingCount / tanksForNextLevels);
		}

		private float GetLevelProgressNormalized()
		{
			int boughtCount = _saveService.BoughtTanksCount;
			int tanksForNextLevels = _gameConfig.TanksForLevelUp;

			float currentProgress;
			float maxProgressValue;

			if (boughtCount < TanksForFirstLevel)
			{
				currentProgress = boughtCount;
				maxProgressValue = TanksForFirstLevel;
			}
			else
			{
				currentProgress = (boughtCount - TanksForFirstLevel) % tanksForNextLevels;
				maxProgressValue = tanksForNextLevels;
			}

			return maxProgressValue.Approximately(0f) ? 0f : currentProgress / maxProgressValue;
		}
	}
}
