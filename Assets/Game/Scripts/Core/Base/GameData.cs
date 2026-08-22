using System.Collections.Generic;
using Assets.Game.Scripts.Core.Bootstraps;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameData :
		ICustomizationServiceData,
		ILevelRewardCalculatorData,
		ITankUiServiceData,
		IUiHelperData,
		IUiBinderData
	{
		public const string VolumeId = "Volume";

		public readonly LevelRewardCalculator LevelRewardCalculator;
		public readonly JuicyAnimator JuicyAnimator;
		public readonly UIBinder UiBinder;
		public readonly ITankUiService TankUiService;
		public readonly IDroneUiService DroneUiService;

		public readonly GameConfig GameConfig;
		public readonly YGSaveService SaveService;
		public readonly IInputReader InputReader;
		public readonly ILevelSetter LevelSetter;
		public readonly ITankFactory TankFactory;
		public readonly IBiomeService BiomeService;
		public readonly IAudioService AudioService;
		public readonly ICustomizationService CustomizationService;

		public GameData(
			GameConfig gameConfig,
			IUiConfig uiConfig,
			YGSaveService saveService,
			ILevelSetter levelSetter,
			ITankFactory tankFactory,
			ITankUiService tankUiService,
			IAudioService audioService,
			ICustomizationService customizationService,
			UIBinder uIBinder,
			LevelRewardCalculator rewardCalculator,
			JuicyAnimator juicyAnimator,
			IInputReader inputReader,
			IBiomeService biomeService,
			ITankEconomyService tankEconomyService,
			UiElementFactory elementFactory,
			BattleUiController battleUiController,
			IMenuUiService menuUiService,
			UiHelper uiHelper,
			IDroneUiService droneUiService,
			IGameOverUiService gameOverUiService)
		{
			GameConfig = gameConfig.ThrowIfNull();
			UiConfig = uiConfig.ThrowIfNull();
			SaveService = saveService.ThrowIfNull();
			LevelSetter = levelSetter.ThrowIfNull();
			TankFactory = tankFactory.ThrowIfNull();
			TankUiService = tankUiService.ThrowIfNull();
			AudioService = audioService.ThrowIfNull();
			CustomizationService = customizationService.ThrowIfNull();
			UiBinder = uIBinder.ThrowIfNull();
			LevelRewardCalculator = rewardCalculator.ThrowIfNull();
			JuicyAnimator = juicyAnimator.ThrowIfNull();
			InputReader = inputReader.ThrowIfNull();
			BiomeService = biomeService.ThrowIfNull();
			TankEconomyService = tankEconomyService.ThrowIfNull();
			UiElementFactory = elementFactory.ThrowIfNull();
			BattleUiController = battleUiController.ThrowIfNull();
			MenuUiService = menuUiService.ThrowIfNull();
			UiHelper = uiHelper.ThrowIfNull();
			DroneUiService = droneUiService.ThrowIfNull();
			GameOverUiService = gameOverUiService.ThrowIfNull();
		}

		public int Money => SaveService.Money;

		public int GameLevel => SaveService.GameLevel;

		public float MoneyPerEnemy => GameConfig.MoneyPerEnemy;

		public float MultiplierForLevel => GameConfig.MultiplierForLevel;

		public Color ChargeIconColor => GameConfig.ChargeIconColor;

		public IUiConfig UiConfig { get; }

		public ITankEconomyService TankEconomyService { get; }

		public IReadOnlyDictionary<Icon, Sprite> Icons => GameConfig.Icons;

		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons => GameConfig.BiomeIcons;

		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons => GameConfig.LevelStatusIcons;

		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons => GameConfig.LevelParameterIcons;

		public UiElementFactory UiElementFactory { get; }

		public BattleUiController BattleUiController { get; }

		public IGameOverUiService GameOverUiService { get; }

		public IMenuUiService MenuUiService { get; }

		public UiHelper UiHelper { get; }

		GameConfig ICustomizationServiceData.GameConfig => GameConfig;

		IReadOnlySaveService ICustomizationServiceData.SaveService => SaveService;

		YGSaveService IUiBinderData.SaveService => SaveService;

		IInputReader IUiBinderData.InputReader => InputReader;

		IAudioService IUiBinderData.AudioService => AudioService;

		IBiomeService IUiServiceData.BiomeService => BiomeService;
	}
}
