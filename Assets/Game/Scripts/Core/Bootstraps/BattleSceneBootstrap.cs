using System.Runtime.CompilerServices;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class BattleSceneBootstrap : MenuBootstrap
	{
		private GameDataHolder.GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private Tank _tank;
		private LevelParameter _levelParameter;

		private HudWindow _hudWindow;
		private AimWindow _aimWindow;
		private MenuWindow _menuWindow;
		private BattleMenu _battleMenu;
		private LoseWindow _loseWindow;
		private VictoryWindow _victoryWindow;
		private RestartWindow _restartWindow;
		private SettingsWindow _settingsWindow;

		private Tween _adTween;
		private Tween _reloadTween;

		private IconContainer[] _bulletIcons;
		private IconContainer[] _chargeIcons;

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

			_adTween?.Kill();
			_reloadTween?.Kill();

			if (_hudWindow != null)
			{
				AimButton aimButton = _hudWindow.AimButton;

				aimButton.PointerDown -= ZoomIn;
				aimButton.PointerUp -= Fire;
			}

			if (_aimWindow != null)
			{
				_aimWindow.BackButton.Unsubscribe(CancelFire);
			}

			if (_battleMenu != null)
			{
				_battleMenu.SettingButton.Unsubscribe(OpenSettings);
				_battleMenu.RestartButton.Unsubscribe(OpenRestartWindow);
			}

			if (_victoryWindow != null)
			{
				_victoryWindow.AdRewardButton.Unsubscribe(Reward);
				_victoryWindow.ContinueButton.Unsubscribe(LoadMenu);
				_victoryWindow.SpeedometerContinueButton.Unsubscribe(LoadMenu);
			}

			if (_loseWindow != null)
			{
				_loseWindow.ReturnButton.Unsubscribe(LoadMenu);
				_loseWindow.ContinueForAdButton.Unsubscribe(ShowReviveAd);
			}

			if (_tank != null)
			{
				_tank.HealthChanged -= OnTankDamage;
			}

			if (_settingsWindow != null)
			{
				_settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				_settingsWindow.MuteToggle.Unsubscribe(ToggleAudio);
			}

			if (_menuWindow != null)
			{
				_menuWindow.SettingsButton.Unsubscribe(OpenSettings);
			}

			if (_restartWindow != null)
			{
				_restartWindow.YesButton.Unsubscribe(RestartLevel);
				_restartWindow.NoButton.Unsubscribe(CloseRestartWindow);
				_restartWindow.ExitButton.Unsubscribe(CloseRestartWindow);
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
			IUiConfig uiConfig = _gameData.UiConfig;

			BattleCanvas battleCanvas = uiConfig.Get<BattleCanvas>().Instantiate();

			_hudWindow = uiConfig.Get<HudWindow>().Instantiate(battleCanvas.HudContainer);
			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(battleCanvas.MenuContainer);
			_aimWindow = uiConfig.Get<AimWindow>().Instantiate(battleCanvas.AimContainer, false);
			_battleMenu = uiConfig.Get<BattleMenu>().Instantiate(battleCanvas.BattleMenuContainer, false);
			_loseWindow = uiConfig.Get<LoseWindow>().Instantiate(battleCanvas.LoseWindowContainer, false);
			_settingsWindow = uiConfig.Get<SettingsWindow>().Instantiate(battleCanvas.SettingsContainer, false);
			_restartWindow = uiConfig.Get<RestartWindow>().Instantiate(battleCanvas.RestartWindowContainer, false);
			_victoryWindow = uiConfig.Get<VictoryWindow>().Instantiate(battleCanvas.VictoryWindowContainer, false);

			SetMenuWindowView(_menuWindow, uiConfig.Get<LevelView>(), _gameData);

			_menuWindow.BuyTankButton.Disable();
			_menuWindow.FightButton.Disable();
			_menuWindow.CustomizationMenuButton.Disable();

			_levelParameter = _gameData.CurrentLevelConfigs.LevelParameter;

			switch (_levelParameter)
			{
				case LevelParameter.Drone:
					_hudWindow.HealthBar.Disable();
					break;

				case LevelParameter.None:
				case LevelParameter.Speedometer:
				case LevelParameter.Boss:
				default:
					break;
			}

			AimButton aimButton = _hudWindow.AimButton;

			aimButton.PointerDown += ZoomIn;
			aimButton.PointerUp += Fire;

			_aimWindow.BackButton.Subscribe(CancelFire);

			IconContainer iconContainerPrefab = uiConfig.Get<IconContainer>();

			_bulletIcons = CreateIconGroup(_tank.MaxAmmoCount, Icon.Bullet, _aimWindow.BulletsIconsGroup);
			_chargeIcons = CreateIconGroup(_tank.ShootsToCharge, Icon.Charge, _aimWindow.ChargeIconsGroup);

			_battleMenu.SettingButton.Subscribe(OpenSettings);
			_battleMenu.RestartButton.Subscribe(OpenRestartWindow);

			_restartWindow.YesButton.Subscribe(RestartLevel);
			_restartWindow.NoButton.Subscribe(CloseRestartWindow);
			_restartWindow.ExitButton.Subscribe(CloseRestartWindow);

			_settingsWindow.MuteToggle.Subscribe(ToggleAudio);
			_settingsWindow.ExitButton.Subscribe(CloseSettings);
			_menuWindow.SettingsButton.Subscribe(OpenSettings);

			_hudWindow.HealthBar.Disable();
			_hudWindow.KillCountView.Disable();
			_hudWindow.ReloadView.Disable();

			_hudWindow.EnemiesCountText.SetText(_levelEnvironment.Enemies.Length);
			_hudWindow.KillCountText.SetText(_killCount);
			_hudWindow.HealthBar.value = 1f;
		}

		private IconContainer[] CreateIconGroup(int count, Icon icon, Transform parent)
		{
			IconContainer[] iconContainers = new IconContainer[count];
			IconContainer iconContainerPrefab = _gameData.UiConfig.Get<IconContainer>();

			for (int i = 0; i < count; i++)
			{
				IconContainer iconContainer = iconContainerPrefab.Instantiate(parent);
				iconContainer.Icon.sprite = _gameData.GameConfig.Icons[icon];

				iconContainers[i] = iconContainer;
			}

			return iconContainers;
		}

		private void OpenSettings()
		{
			Time.timeScale = 0f;

			_settingsWindow.Enable();
			LockInput();
		}

		private void CloseSettings()
		{
			Time.timeScale = 1f;

			_settingsWindow.Disable();
			UnlockInput();
		}

		private void OpenRestartWindow()
		{
			Time.timeScale = 0f;

			_restartWindow.Enable();
			LockInput();
		}

		private void CloseRestartWindow()
		{
			Time.timeScale = 1f;

			_restartWindow.Disable();
			UnlockInput();
		}

		private void LockInput()
		{
			_gameData.InputReader.Disable();

			_battleMenu.RestartButton.Disable();
			_battleMenu.SettingButton.Disable();
			_menuWindow.SettingsButton.Disable();
		}

		private void UnlockInput()
		{
			_gameData.InputReader.Enable();

			_battleMenu.RestartButton.Enable();
			_battleMenu.SettingButton.Enable();
			_menuWindow.SettingsButton.Enable();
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
			_hudWindow.KillCountText.SetText(_killCount);

			if (_killCount == _levelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();
			}
		}

		private void ShowVictoryWindow()
		{
			int money = 1000;//

			_gameData.SaveService.AddMoney(money);
			_gameData.SaveService.CompleteGameLevel();

			_victoryWindow.EarnedMoneyText.SetText(money);
			_victoryWindow.EarnedMoneySpeedometerText.SetText(money);
			_victoryWindow.MoneyCountText.SetText(_gameData.SaveService.Money);
			_victoryWindow.LevelNumberText.SetText(_gameData.SaveService.GameLevel);

			if (_levelParameter == LevelParameter.Speedometer)
			{
				_victoryWindow.ContinueButton.Disable();
				_victoryWindow.RewardSpeedometer.Enable();
				_victoryWindow.RewardSpeedometer.Spin(money);
			}

			_victoryWindow.AdRewardButton.Subscribe(Reward);
			_victoryWindow.ContinueButton.Subscribe(LoadMenu);
			_victoryWindow.SpeedometerContinueButton.Subscribe(LoadMenu);

			_gameData.InputReader.Disable();

			ZoomOut();

			_hudWindow.Disable();
			_battleMenu.Disable();
			_victoryWindow.Enable();
		}

		private void Reward()
		{
			int money = _victoryWindow.RewardSpeedometer.Stop();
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

			UpdateAimView();
			ZoomOut();
		}

		private void UpdateAimView()
		{
			_bulletIcons.ForEach(ComponentAction.Disable);

			for (int i = 0; i < _tank.AmmoCount; i++)
			{
				_bulletIcons[i].Enable();
			}

			_chargeIcons.ForEach(container => container.Icon.color = Color.black);

			for (int i = 0; i < _tank.ChargesCount; i++)
			{
				_chargeIcons[i].Icon.color = Color.white;
			}
		}

		private void ZoomIn()
		{
			_isFireCanceled = false;
			_levelEnvironment.OrbitCamera.ZoomIn();

			_aimWindow.Enable();
			_menuWindow.Disable();
			_battleMenu.Disable();
			_hudWindow.HealthBar.Enable();
			_hudWindow.KillCountView.Enable();
			_hudWindow.AimButton.Hide();

			_tank.Aim();
		}

		private void ZoomOut()
		{
			_levelEnvironment.OrbitCamera.ZoomOut();

			_aimWindow.Disable();
			_hudWindow.AimButton.Show();
			_battleMenu.Enable();

			_tank.CancelAim();
		}

		private void OnTankDamage(float health, float maxHealth)
		{
			_hudWindow.HealthBar.value = health / maxHealth;

			if (health <= 0f)
			{
				OnTankDeath();
			}
		}

		private void OnTankDeath()
		{
			ZoomOut();
			_gameData.InputReader.Disable();

			_hudWindow.Disable();
			_battleMenu.Disable();
			_loseWindow.Enable();

			_levelEnvironment.Enemies.ForEach(enemy => enemy.StopShooting());

			_loseWindow.MoneyCountText.SetText(1000);//
			_loseWindow.AdTimerOutline.fillAmount = 1f;

			_adTween?.Kill();
			float reviveAdTime = _gameData.GameConfig.ReviveAdTime;

			_adTween = _loseWindow.AdTimerOutline
				.DOFillAmount(0f, reviveAdTime)
				.OnUpdate(() => _loseWindow.TimerText.SetText(Mathf.CeilToInt(reviveAdTime - _adTween.Elapsed())));

			_loseWindow.ReturnButton.Subscribe(LoadMenu);
			_loseWindow.ContinueForAdButton.Subscribe(ShowReviveAd);
		}

		private void ShowReviveAd()
		{
			YG2.RewardedAdvShow(nameof(Revive), Revive);
		}

		private void Revive()
		{
			_tank.Revive();
			_gameData.InputReader.Enable();
			_adTween?.Kill();

			_hudWindow.Enable();
			_battleMenu.Enable();
			_loseWindow.Disable();
		}

		private void ViewReload(float time)
		{
			time.ThrowIfNegative();

			ZoomOut();

			_hudWindow.AimButton.Disable();
			_hudWindow.ReloadView.Enable();

			SlicedFilledImage reloadFilling = _hudWindow.ReloadFilling;

			reloadFilling.fillAmount = 0f;
			_reloadTween?.Kill();

			_reloadTween = DOTween.To(
					() => reloadFilling.fillAmount,
					value => reloadFilling.fillAmount = value,
					1f,
					time)
				.OnComplete(OnComplete);

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			void OnComplete()
			{
				_hudWindow.AimButton.Enable();
				_hudWindow.ReloadView.Disable();
			}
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
