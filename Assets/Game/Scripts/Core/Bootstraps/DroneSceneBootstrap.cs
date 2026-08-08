using Animations;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class DroneSceneBootstrap : MonoBehaviour
	{
		[SerializeField] private Drone _drone;
		[SerializeField] private Glitchier _glitchier;

		private GameDataHolder.GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private DroneOperator _operator;
		private LevelParameter _levelParameter;

		private int _killCount;
		private int _droneCount;
		private Camera _camera;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
			_camera = Camera.main;

			_glitchier.Disable();
		}

		private void Start()
		{
			ISaveService saveService = _gameData.SaveService;
			IGameConfig gameConfig = _gameData.GameConfig;

			_levelEnvironment = _gameData.LevelSetter.SetLevel(saveService.GameLevel);

			_droneCount = gameConfig.DroneCount;

			_operator = gameConfig.Operators[saveService.SkinIndex].Instantiate();
			_operator.SetPositionAndRotation(_levelEnvironment.PlayerPoint);
			_operator.Animator.SetBool(AnimatorParam.IsControllingDrone.ToString(), true);

			gameConfig.Glasses.Instantiate(_operator.GlassesPoint);
			gameConfig.Controller.Instantiate(_operator.ControllerPoint);

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);

			IInputReader inputReader = _gameData.InputReader;
			inputReader.Enable();
			inputReader.Move += RotateDrone;

			Enemy[] enemies = _levelEnvironment.Enemies;
			Material enemyMainMaterial = _gameData.EnemyMaterials[0];
			Material enemyAdditionalMaterial = _gameData.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Init(_operator);
				enemy.Health.Died += IncreaseEnemyCounter;

				MaterialReplacer[] materialReplacers = enemy.MaterialReplacers;

				if (materialReplacers != null && materialReplacers.Length > 0)
				{
					materialReplacers.ForEach(replacer => replacer.ApplyMaterials(enemyMainMaterial, enemyAdditionalMaterial));
				}
			}

			CreateUi();

			Transform dronePoint = _levelEnvironment.DronePoint;

			_drone.SetDefaultPoint(dronePoint.position);
			_drone.Exploded += OnDronesExplode;

			_glitchier.SetObjects(_drone.transform, dronePoint);
		}

		private void OnDestroy()
		{
			IInputReader inputReader = _gameData.InputReader;
			inputReader.Disable();
			inputReader.Move -= RotateDrone;

			_drone.Exploded -= OnDronesExplode;
			IUiService uiService = _gameData.UiService;

			HudWindow hudWindow = uiService.GetWindow<HudWindow>();

			if (hudWindow != null)
			{
				AimButton aimButton = hudWindow.AimButton;
				aimButton.PointerDown -= LaunchDrone;
			}

			BattleMenu battleMenu = uiService.GetWindow<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.SettingButton.Unsubscribe(OpenSettings);
				battleMenu.RestartButton.Unsubscribe(OpenRestartWindow);
			}

			VictoryWindow victoryWindow = uiService.GetWindow<VictoryWindow>();

			if (victoryWindow != null)
			{
				victoryWindow.AdRewardButton.Unsubscribe(Reward);
				victoryWindow.ContinueButton.Unsubscribe(LoadMenu);
				victoryWindow.SpeedometerContinueButton.Unsubscribe(LoadMenu);
			}

			LoseWindow loseWindow = uiService.GetWindow<LoseWindow>();

			if (loseWindow != null)
			{
				loseWindow.ReturnButton.Unsubscribe(LoadMenu);
				loseWindow.ContinueForAdButton.Unsubscribe(ShowReviveAd);
			}

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(_gameData.AudioService.ToggleAudio);
			}

			MenuWindow menuWindow = uiService.GetWindow<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.SettingsButton.Unsubscribe(OpenSettings);
			}

			RestartWindow restartWindow = uiService.GetWindow<RestartWindow>();

			if (restartWindow != null)
			{
				restartWindow.YesButton.Unsubscribe(RestartLevel);
				restartWindow.NoButton.Unsubscribe(CloseRestartWindow);
				restartWindow.ExitButton.Unsubscribe(CloseRestartWindow);
			}

			foreach (Enemy enemy in _levelEnvironment.Enemies)
			{
				if (enemy != null)
				{
					enemy.Health.Died -= IncreaseEnemyCounter;
				}
			}
		}

		private void CreateUi()
		{
			_levelParameter = _gameData.CurrentLevelConfigs.LevelParameter;

			IUiService uiService = _gameData.UiService;
			int enemyCount = _levelEnvironment.Enemies.Length;

			uiService.SetupDroneUI(enemyCount, _droneCount);
			uiService.GetWindow<MenuWindow>().SettingsButton.Subscribe(OpenSettings);

			AimButton aimButton = uiService.GetWindow<HudWindow>().AimButton;
			aimButton.PointerDown += LaunchDrone;

			BattleMenu battleMenu = uiService.GetWindow<BattleMenu>();
			battleMenu.SettingButton.Subscribe(OpenSettings);
			battleMenu.RestartButton.Subscribe(OpenRestartWindow);

			RestartWindow restartWindow = uiService.GetWindow<RestartWindow>();
			restartWindow.YesButton.Subscribe(RestartLevel);
			restartWindow.NoButton.Subscribe(CloseRestartWindow);
			restartWindow.ExitButton.Subscribe(CloseRestartWindow);

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();
			settingsWindow.MuteToggle.Subscribe(_gameData.AudioService.ToggleAudio);
			settingsWindow.ExitButton.Subscribe(CloseSettings);
		}

		private void OpenSettings()
		{
			Time.timeScale = 0f;

			_gameData.UiService.GetWindow<SettingsWindow>().Enable();
			LockInput();
		}

		private void CloseSettings()
		{
			Time.timeScale = 1f;

			_gameData.UiService.GetWindow<SettingsWindow>().Disable();
			UnlockInput();
		}

		private void OpenRestartWindow()
		{
			Time.timeScale = 0f;

			_gameData.UiService.GetWindow<RestartWindow>().Enable();
			LockInput();
		}

		private void CloseRestartWindow()
		{
			Time.timeScale = 1f;

			_gameData.UiService.GetWindow<RestartWindow>().Disable();
			UnlockInput();
		}

		private void LockInput()
		{
			_gameData.InputReader.Disable();
			_gameData.UiService.ToggleMenuButtons(false);
		}

		private void UnlockInput()
		{
			_gameData.InputReader.Enable();
			_gameData.UiService.ToggleMenuButtons(true);
		}

		private void RestartLevel()
		{
			Time.timeScale = 1f;
			SceneName.Drone.Load();
		}

		private void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

			_killCount++;
			_gameData.UiService.GetWindow<HudWindow>().KillCountText.SetText(_killCount);
		}

		private void ShowVictoryWindow()
		{
			_gameData.InputReader.Disable();

			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);
			int totalMoney = _gameData.SaveService.Money;
			int gameLevel = _gameData.SaveService.GameLevel;

			IUiService uiService = _gameData.UiService;
			uiService.ShowVictoryWindow(money, totalMoney, gameLevel, _levelParameter);

			VictoryWindow victoryWindow = uiService.GetWindow<VictoryWindow>();
			victoryWindow.AdRewardButton.Subscribe(Reward);
			victoryWindow.ContinueButton.Subscribe(LoadMenu);
			victoryWindow.SpeedometerContinueButton.Subscribe(LoadMenu);

			_gameData.SaveService.AddMoney(money);
			_gameData.SaveService.CompleteGameLevel();
		}

		private void Reward()
		{
			int money = _gameData.UiService.GetWindow<VictoryWindow>().RewardSpeedometer.Stop();
			YG2.RewardedAdvShow(nameof(AddRewardMoney), AddRewardMoney);

			void AddRewardMoney()
			{
				_gameData.SaveService.AddMoney(money);
				LoadMenu();
			}
		}

		private void LoadMenu()
		{
			//YG2.InterstitialAdvShow();
			SceneName.Menu.Load();
		}

		private void LaunchDrone()
		{
			_droneCount--;
			_drone.Fly();
			_operator.LaunchDrone();

			_gameData.UiService.ShowDroneHud();
			_levelEnvironment.OrbitCamera.enabled = false;

			Transform cameraPosition = _drone.CameraPosition;
			_camera.transform.SetParent(cameraPosition);
			_camera.SetPositionAndRotation(cameraPosition);

			_glitchier.Enable();
		}

		private void RotateDrone(Vector2 vector)
		{
			if (_drone.IsFlying == false)
			{
				return;
			}

			float rotX = -vector.y * 0.3f;
			float rotY = vector.x * 0.3f;

			_drone.transform.Rotate(Vector3.up, rotY, Space.World);
			_drone.transform.Rotate(Vector3.right, rotX, Space.Self);
		}

		private void OnDronesExplode()
		{
			_camera.transform.parent = null;
			_levelEnvironment.OrbitCamera.enabled = true;
			_glitchier.Disable();

			IUiService uiService = _gameData.UiService;
			uiService.HideDroneHud(_droneCount);

			if (_killCount == _levelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();

				return;
			}

			if (_droneCount > 0)
			{
				return;
			}

			_gameData.InputReader.Disable();
			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);

			_levelEnvironment.Enemies.ForEach(enemy => enemy.StopShooting());

			uiService.ShowLoseWindow(money, _gameData.GameConfig.ReviveAdTime);
			uiService.GetWindow<DroneHud>().Disable();

			LoseWindow loseWindow = uiService.GetWindow<LoseWindow>();
			loseWindow.ReturnButton.Subscribe(LoadMenu);
			loseWindow.ContinueForAdButton.Subscribe(ShowReviveAd);
		}

		private void ShowReviveAd()
		{
			YG2.RewardedAdvShow(nameof(AddDrones), AddDrones);
		}

		private void AddDrones()
		{
			_droneCount = _gameData.GameConfig.DroneCount;
			_gameData.InputReader.Enable();

			IUiService uiService = _gameData.UiService;

			uiService.ToggleMenuOptions(true);
			uiService.GetWindow<LoseWindow>().Disable();
			uiService.HideDroneHud(_droneCount);
		}
	}
}
