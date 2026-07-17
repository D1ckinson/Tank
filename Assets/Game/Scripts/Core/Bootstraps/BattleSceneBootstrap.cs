using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class BattleSceneBootstrap : MonoBehaviour
	{
		private GameDataHolder.GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private Tank _tank;
		private LevelParameter _levelParameter;

		private bool _isFireCanceled;
		private int _killCount;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
		}

		private void Start()
		{
			ISaveService saveService = _gameData.SaveService;
			ILevelSetter levelSetter = _gameData.LevelSetter;

			_levelEnvironment = levelSetter.SetLevel(saveService.GameLevel);

			_tank = _gameData.TankFactory.Create(saveService.TankLevel);
			_tank.SetPositionAndRotation(_levelEnvironment.PlayerPoint);
			_tank.HealthChanged += OnTankDamage;
			_tank.StartReload += ViewReload;

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);
			_gameData.InputReader.Enable();

			Enemy[] enemies = _levelEnvironment.Enemies;
			Material enemyMainMaterial = _gameData.EnemyMaterials[0];
			Material enemyAdditionalMaterial = _gameData.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Init(_tank);
				enemy.Died += IncreaseEnemyCounter;

				MaterialReplacer[] materialReplacers = enemy.MaterialReplacers;

				if (materialReplacers != null && materialReplacers.Length > 0)
				{
					materialReplacers.ForEach(replacer => replacer.ApplyMaterials(enemyMainMaterial, enemyAdditionalMaterial));
				}
			}

			CreateUi();
		}

		private void OnDestroy()
		{
			_gameData.InputReader.Disable();
			IUiService uiService = _gameData.UiService;

			HudWindow hudWindow = uiService.GetWindow<HudWindow>();

			if (hudWindow != null)
			{
				AimButton aimButton = hudWindow.AimButton;

				aimButton.PointerDown -= ZoomIn;
				aimButton.PointerUp -= Fire;
			}

			AimWindow aimWindow = uiService.GetWindow<AimWindow>();

			if (aimWindow != null)
			{
				aimWindow.BackButton.Unsubscribe(CancelFire);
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

			if (_tank != null)
			{
				_tank.HealthChanged -= OnTankDamage;
			}

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(ToggleAudio);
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
					enemy.Died -= IncreaseEnemyCounter;
				}
			}
		}

		private void CreateUi()
		{
			_levelParameter = _gameData.CurrentLevelConfigs.LevelParameter;
			IUiService uiService = _gameData.UiService;
			int enemyCount = _levelEnvironment.Enemies.Length;

			switch (_levelParameter)
			{
				case LevelParameter.Drone:
					SetupDroneUI(enemyCount);
					break;

				default:
					SetupTankUI(enemyCount);
					break;
			}

			uiService.GetWindow<AimWindow>().BackButton.Subscribe(CancelFire);
			uiService.GetWindow<MenuWindow>().SettingsButton.Subscribe(OpenSettings);

			BattleMenu battleMenu = uiService.GetWindow<BattleMenu>();
			battleMenu.SettingButton.Subscribe(OpenSettings);
			battleMenu.RestartButton.Subscribe(OpenRestartWindow);

			RestartWindow restartWindow = uiService.GetWindow<RestartWindow>();
			restartWindow.YesButton.Subscribe(RestartLevel);
			restartWindow.NoButton.Subscribe(CloseRestartWindow);
			restartWindow.ExitButton.Subscribe(CloseRestartWindow);

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();
			settingsWindow.MuteToggle.Subscribe(ToggleAudio);
			settingsWindow.ExitButton.Subscribe(CloseSettings);
		}

		private void SetupTankUI(int enemyCount)
		{
			IUiService uiService = _gameData.UiService;
			uiService.SetupTankUI(_tank.MaxAmmoCount, _tank.ShootsToCharge, enemyCount);

			AimButton aimButton = uiService.GetWindow<HudWindow>().AimButton;
			aimButton.PointerDown += ZoomIn;
			aimButton.PointerUp += Fire;
		}

		private void SetupDroneUI(int enemyCount)
		{
			_gameData.UiService.SetupDroneUI();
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
			SceneName.Battle.Load();
		}

		private void CancelFire()
		{
			_isFireCanceled = true;
			ZoomOut();
		}

		private void IncreaseEnemyCounter(Enemy enemy)
		{
			enemy.Died -= IncreaseEnemyCounter;

			_killCount++;
			_gameData.UiService.GetWindow<HudWindow>().KillCountText.SetText(_killCount);

			if (_killCount == _levelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();
			}
		}

		private void ShowVictoryWindow()
		{
			ZoomOut();
			_gameData.InputReader.Disable();

			int money = 1000;//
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
			YG2.InterstitialAdvShow();
			SceneName.Menu.Load();
		}

		private void Fire()
		{
			if (_isFireCanceled)
			{
				return;
			}

			if (_tank.IsSpecialShootReady)
			{
				_tank.SpecialShoot();
			}
			else
			{
				_tank.Shoot();
			}

			IUiService uiService = _gameData.UiService;
			uiService.UpdateAmmoView(_tank.AmmoCount);
			uiService.UpdateChargeView(_tank.ChargesCount);

			ZoomOut();
		}

		private void ZoomIn()
		{
			_isFireCanceled = false;
			_levelEnvironment.OrbitCamera.ZoomIn();

			_gameData.UiService.ShowZoomIn();
			_tank.Aim();
		}

		private void ZoomOut()
		{
			_levelEnvironment.OrbitCamera.ZoomOut();
			_gameData.UiService.ShowZoomOut();

			_tank.CancelAim();
		}

		private void OnTankDamage(float health, float maxHealth)
		{
			_gameData.UiService.GetWindow<HudWindow>().HealthBar.value = health / maxHealth;

			if (health <= 0f)
			{
				OnTankDeath();
			}
		}

		private void OnTankDeath()
		{
			ZoomOut();
			_gameData.InputReader.Disable();

			int money = 1000;//

			_gameData.UiService.ShowLoseWindow(money, _gameData.GameConfig.ReviveAdTime);
			_levelEnvironment.Enemies.ForEach(enemy => enemy.StopShooting());

			LoseWindow loseWindow = _gameData.UiService.GetWindow<LoseWindow>();
			loseWindow.ReturnButton.Subscribe(LoadMenu);
			loseWindow.ContinueForAdButton.Subscribe(ShowReviveAd);
		}

		private void ShowReviveAd()
		{
			YG2.RewardedAdvShow(nameof(Revive), Revive);
		}

		private void Revive()
		{
			_tank.Revive();
			_gameData.InputReader.Enable();

			_gameData.UiService.ToggleMenuOptions(true);
			_gameData.UiService.GetWindow<LoseWindow>().Disable();
		}

		private void ViewReload(float time)
		{
			time.ThrowIfNegative();

			ZoomOut();
			_gameData.UiService.ShowReload(time);
		}

		private void ToggleAudio(bool isOn)
		{
			const float MaxAudio = 80f;
			const float MinAudio = 0f;

			float value = isOn ? MaxAudio : MinAudio;

			_gameData.AudioMixer.SetFloat(GameDataHolder.GameData.VolumeId, value);
		}
	}
}
