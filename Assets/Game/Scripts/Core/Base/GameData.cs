using System.Collections.Generic;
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

namespace Assets.Game.Scripts.Core.Base
{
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
		public readonly IBiomeService BiomeService;
		public readonly IAudioService AudioService;
		public readonly ICustomizationService CustomizationService;

		public GameData(
			IGameConfig gameConfig,
			IUiConfig uiConfig,
			ISaveService saveService,
			ILevelSetter levelSetter,
			ITankFactory tankFactory,
			IUiService uiService,
			IAudioService audioService,
			ICustomizationService customizationService,
			UIBinder uIBinder,
			LevelRewardCalculator rewardCalculator,
			JuicyAnimator juicyAnimator,
			IInputReader inputReader,
			IBiomeService biomeService,
			ITankEconomyService tankEconomyService,
			UiElementFactory elementFactory,
			BattleUiController battleUiController)
		{
			GameConfig = gameConfig.ThrowIfNull();
			UiConfig = uiConfig.ThrowIfNull();
			SaveService = saveService.ThrowIfNull();
			LevelSetter = levelSetter.ThrowIfNull();
			TankFactory = tankFactory.ThrowIfNull();
			UiService = uiService.ThrowIfNull();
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

		IReadOnlySaveService ICustomizationServiceData.SaveService => SaveService;

		IGameConfig ICustomizationServiceData.GameConfig => GameConfig;

		ISaveService IUiBinderData.SaveService => SaveService;

		IInputReader IUiBinderData.InputReader => InputReader;

		IAudioService IUiBinderData.AudioService => AudioService;

		IBiomeService IUiServiceData.BiomeService => BiomeService;
	}
}
