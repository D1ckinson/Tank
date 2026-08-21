using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class InitSceneBootstrap : MonoBehaviour
	{
		[SerializeField] private GameConfig _gameConfig;
		[SerializeField] private UiConfig _uiConfig;

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif

		public void Start()
		{
			ISaveService saveService = new YGSaveService();
			ILevelSetter levelSetter = new LevelSetter(_gameConfig);
			ITankFactory tankFactory = new TankFactory(_gameConfig);
			IAudioService audioService = new AudioService(_gameConfig.AudioMixer);
			IBiomeService biomeService = new BiomeService(_gameConfig, saveService);
			ITankEconomyService tankEconomyService = new TankEconomyService(_gameConfig, saveService);

			UIBinder uIBinder = new();
			UiHelper uiHelper = new();
			TankUiService tankUiService = new();
			MenuUiService menuUiService = new();
			DroneUiService droneUiService = new();
			GameOverUiService gameOverUiService = new();
			LevelRewardCalculator rewardCalculator = new();
			CustomizationService customizationService = new();

			JuicyAnimator juicyAnimator = new(_gameConfig);
			UiElementFactory elementFactory = new(_uiConfig);
			BattleUiController battleUiController = new(elementFactory);

			InputMap inputMap = new();
			IInputReader inputReader = YG2.envir.isDesktop ?
				new DesktopInputReader(inputMap) :
				new MobileInputReader(inputMap);

			GameData data = new(
				_gameConfig,
				_uiConfig,
				saveService,
				levelSetter,
				tankFactory,
				tankUiService,
				audioService,
				customizationService,
				uIBinder,
				rewardCalculator,
				juicyAnimator,
				inputReader,
				biomeService,
				tankEconomyService,
				elementFactory,
				battleUiController,
				menuUiService,
				uiHelper,
				droneUiService,
				gameOverUiService);

			uiHelper.Init(data);
			tankUiService.Init(data);
			menuUiService.Init(data);
			droneUiService.Init(data);
			rewardCalculator.Init(data);
			gameOverUiService.Init(data);
			customizationService.Init(data);

			StateMachine gameStateMachine = new();
			gameStateMachine.Add(new MenuState(data, gameStateMachine));
			gameStateMachine.Add(new TankState(data, gameStateMachine));
			gameStateMachine.Add(new DroneState(data, gameStateMachine));

			uIBinder.Init(data, () => gameStateMachine.SetState<MenuState>());

			gameStateMachine.SetState<MenuState>();
		}
	}
}
