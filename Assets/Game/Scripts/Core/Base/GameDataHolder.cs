using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Core.Bootstraps;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using YG;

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

		public class GameData : IUiServiceData, ICustomizationServiceData, ILevelRewardCalculatorData, IUiBinderData
		{
			public const string VolumeId = "Volume";

			public readonly LevelRewardCalculator LevelRewardCalculator;
			public readonly JuicyAnimator JuicyAnimator;
			public readonly UIBinder UiBinder;
			public readonly IUiService UiService;
			public readonly IGameConfig GameConfig;
			public readonly IInputReader InputReader;
			public readonly ISaveService SaveService;
			public readonly ILevelSetter LevelSetter;
			public readonly ITankFactory TankFactory;
			public readonly IAudioService AudioService;
			public readonly ICustomizationService CustomizationService;

			private readonly Dictionary<Biome, ILevelConfig[]> _biomeLevels;

			public GameData(IGameConfig gameConfig, IUiConfig uiConfig)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();

				SaveService = new YGSaveService();
				LevelSetter = new LevelSetter(GameConfig);
				TankFactory = new TankFactory(GameConfig);
				UiService = new UiService(this);
				AudioService = new AudioService(GameConfig.AudioMixer);
				CustomizationService = new CustomizationService(this);

				UiBinder = new(this);
				LevelRewardCalculator = new(this);
				JuicyAnimator = new(GameConfig);

				InputMap inputMap = new();
				InputReader = YG2.envir.isDesktop ? new DesktopInputReader(inputMap) : new MobileInputReader(inputMap);

				_biomeLevels = SetBiomeLevels();
			}
			
			public int Money => SaveService.Money;
			
			public int SpawnLevel => GetSpawnLevel();
			
			public int GameLevel => SaveService.GameLevel;
			
			public int TankPrice => GameConfig.TankPrice * (SpawnLevel + 1);
			
			public int CurrentLevelIndexInBiome => GetCurrentLevelIndexInBiome();
			
			private int TanksForFirstLevel => GameConfig.TanksForLevelUp * 2;
			
			public float MoneyPerEnemy => GameConfig.MoneyPerEnemy;
			
			public float MultiplierForLevel => GameConfig.MultiplierForLevel;
			
			public float LevelProgressNormalized => GetLevelProgressNormalized();
			
			public Color ChargeIconColor => GameConfig.ChargeIconColor;
			
			public IUiConfig UiConfig { get; private set; }
			
			public Biome NextBiome => GetNextBiome();
			
			public Biome CurrentBiome => GetCurrentBiome();
			
			public ILevelConfig CurrentLevelConfigs => CurrentBiomeConfigs[CurrentLevelIndexInBiome];
			
			public Material[] EnemyMaterials => GameConfig.EnemyMaterials[CurrentBiome].ToArray();
			
			public ILevelConfig[] CurrentBiomeConfigs => _biomeLevels[GetCurrentBiome()];
			
			public IReadOnlyDictionary<Icon, Sprite> Icons => GameConfig.Icons;
			
			public IReadOnlyDictionary<Biome, Sprite> BiomeIcons => GameConfig.BiomeIcons;
			
			public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons => GameConfig.LevelStatusIcons;
			
			public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons => GameConfig.LevelParameterIcons;

			IReadOnlySaveService ICustomizationServiceData.SaveService => SaveService;
			
			IGameConfig ICustomizationServiceData.GameConfig => GameConfig;
			
			IUiService IUiBinderData.UiService => UiService;
			
			ISaveService IUiBinderData.SaveService => SaveService;
			
			IInputReader IUiBinderData.InputReader => InputReader;
			
			IAudioService IUiBinderData.AudioService => AudioService;

			public int GetTankLevelByIndex(int index)
			{
				index.ThrowIfNegative();

				int tanksCount = GameConfig.TankConfigs.Length;
				int maxTankLevel = SaveService.MaxTankLevel;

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

			private Biome GetNextBiome()
			{
				Biome[] biomes = GameConfig.BiomeOrder;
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
						biomeLevels[biome] = GameConfig.LevelConfigs.Where(config => config.Biome == biome).ToArray();
					}
				}

				return biomeLevels;
			}

			private int GetCurrentLevelIndexInBiome()
			{
				ILevelConfig[] currentConfigs = GetCurrentBiomeLevelConfigs();
				int levelIndex = SaveService.GameLevel % GameConfig.LevelConfigs.Length;

				foreach (Biome biome in GameConfig.BiomeOrder)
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
				int levelIndex = SaveService.GameLevel % GameConfig.LevelConfigs.Length;

				foreach (Biome biome in GameConfig.BiomeOrder)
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

				return _biomeLevels[GameConfig.BiomeOrder[0]];
			}
		}
	}
}
