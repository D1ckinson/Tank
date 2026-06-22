using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		private void OnDestroy()
		{
			Data?.InputReader.Dispose();
		}

		public void Init(IGameConfig gameConfig, IUiConfig uiConfig)
		{
			Data = new(gameConfig, uiConfig);
		}

		public class GameData
		{
			public readonly IGameConfig GameConfig;
			public readonly IUiConfig UiConfig;
			public readonly ISaveService SaveService;
			public readonly ILevelSetter LevelSetter;
			public readonly ITankFactory TankFactory;
			public readonly InputReader InputReader;

			public int SpawnLevel => GetSpawnLevel();
			public float LevelProgressNormalized => GetLevelProgressNormalized();
			public int TankPrice => GameConfig.TankPrice * (SpawnLevel + 1);

			private int TanksForFirstLevel => GameConfig.TanksForLevelUp * 2;

			public GameData(IGameConfig gameConfig, IUiConfig uiConfig)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();

				SaveService = new YGSaveService();
				LevelSetter = new LevelSetter(GameConfig);
				TankFactory = new TankFactory(GameConfig);

				InputMap inputMap = new();
				InputReader = new(inputMap);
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
