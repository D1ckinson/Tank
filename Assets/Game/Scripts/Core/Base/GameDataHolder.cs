using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Init(IGameConfig gameConfig, IUiConfig uiConfig)
		{
			ISaveService saveService = new YGSaveService();

			Data = new(gameConfig, uiConfig, saveService);
		}

		public class GameData
		{
			public readonly IGameConfig GameConfig;
			public readonly IUiConfig UiConfig;
			public readonly ISaveService SaveService;
			public readonly ILevelSetter LevelSetter;

			public int SpawnLevel => GetSpawnLevel();
			public float LevelProgressNormalized => GetLevelProgressNormalized();
			public int TankPrice => GameConfig.TankPrice * (SpawnLevel + 1);

			private int TanksForFirstLevel => GameConfig.TanksForLevelUp * 2;

			public GameData(IGameConfig gameConfig, IUiConfig uiConfig, ISaveService saveService)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();
				SaveService = saveService.ThrowIfNull();

				LevelSetter = new LevelSetter(GameConfig);
			}

			private int GetSpawnLevel()
			{
				int boughtCount = SaveService.BoughtTanksCount;
				int tanksForNextLevels = GameConfig.TanksForLevelUp;

				if (boughtCount < TanksForFirstLevel)
				{
					return 0;
				}

				int remainingCount = boughtCount - TanksForFirstLevel;

				return 1 + (remainingCount / tanksForNextLevels);
			}

			private float GetLevelProgressNormalized()
			{
				int boughtCount = SaveService.BoughtTanksCount;
				int tanksForNextLevels = GameConfig.TanksForLevelUp;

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

				return maxProgressValue == 0f ? 0f : currentProgress / maxProgressValue;
			}
		}
	}
}
