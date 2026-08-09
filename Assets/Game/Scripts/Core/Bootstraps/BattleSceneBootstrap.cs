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
		[SerializeField] private AudioSource _zoomIn;
		[SerializeField] private AudioSource _zoomOut;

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
			_tank.DamageReceived += ShowDamage;
			_tank.StartReload += ViewReload;

			_gameData.CustomizationService.Customize(_tank);

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);
			_gameData.InputReader.Enable();

			Enemy[] enemies = _levelEnvironment.Enemies;
			Material enemyMainMaterial = _gameData.EnemyMaterials[0];
			Material enemyAdditionalMaterial = _gameData.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Init(_tank);
				enemy.Health.Died += IncreaseEnemyCounter;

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
				_tank.DamageReceived -= ShowDamage;
				_tank.StartReload -= ViewReload;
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

		private void ShowDamage(Vector3 direction)
		{
			_gameData.UiService.GetWindow<AimWindow>().ScreenIndicator.OnDamage(direction);
		}

		private void CreateUi()
		{
			_levelParameter = _gameData.CurrentLevelConfigs.LevelParameter;

			IUiService uiService = _gameData.UiService;
			int enemyCount = _levelEnvironment.Enemies.Length;

			uiService.SetupTankUI(_tank.MaxAmmoCount, _tank.ShootsToCharge, enemyCount);
			uiService.GetWindow<AimWindow>().BackButton.Subscribe(CancelFire);
			uiService.GetWindow<MenuWindow>().SettingsButton.Subscribe(OpenSettings);

			AimButton aimButton = uiService.GetWindow<HudWindow>().AimButton;
			aimButton.PointerDown += ZoomIn;
			aimButton.PointerUp += Fire;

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
			SceneName.Battle.Load();
		}

		private void CancelFire()
		{
			_isFireCanceled = true;
			ZoomOut();
		}

		private void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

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

		private void Fire()
		{
			if (_isFireCanceled)
			{
				return;
			}

			IUiService uiService = _gameData.UiService;

			if (_tank.IsSpecialShootReady)
			{
				_tank.SpecialShoot();
				uiService.GetWindow<AimWindow>().SuperShootView.Unhighlight();
			}
			else
			{
				_tank.Shoot();
			}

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
			_zoomIn.Play();
		}

		private void ZoomOut()
		{
			_levelEnvironment.OrbitCamera.ZoomOut();
			_gameData.UiService.ShowZoomOut();

			_tank.CancelAim();
			_zoomOut.Play();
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
			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);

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

			IUiService uiService = _gameData.UiService;

			uiService.ShowReload(time);
			uiService.GetWindow<AimWindow>().SuperShootView.Highlight();
		}
	}
}
