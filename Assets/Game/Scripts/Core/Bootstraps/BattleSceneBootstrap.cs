using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class BattleSceneBootstrap : MenuBootstrap
	{
		private GameDataHolder.GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private Tank _tank;

		private MenuWindow _menuWindow;
		private HudWindow _hudWindow;
		private AimWindow _aimWindow;
		private BattleMenu _battleMenu;

		private IconContainer[] _bulletIcons;
		private IconContainer[] _chargeIcons;

		private bool _isFireCanceled;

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

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);
			_gameData.InputReader.Enable();

			EnemySpawnData[] spawnData = _levelEnvironment.EnemySpawnData;
			IReadOnlyDictionary<EnemyType, EnemyConfig> enemyConfigs = _gameData.GameConfig.EnemyConfigs;

			EnemyBuilder enemyBuilder = new(_tank);

			//foreach (EnemySpawnData data in spawnData)
			//{
			//	EnemyConfig enemyConfig = enemyConfigs[data.EnemyType];

			//	Enemy enemy = enemyBuilder.Build(enemyConfig, data);
			//}

			EnemySpawnData data = spawnData[0];
			EnemyConfig enemyConfig = enemyConfigs[data.EnemyType];
			Enemy enemy = enemyBuilder.Build(enemyConfig, data);

			CreateUi();
		}

		private void OnDestroy()
		{
			_gameData.InputReader.Disable();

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
				_battleMenu.RestartButton.Unsubscribe(OpenRestartWindow);
				_battleMenu.SettingButton.Unsubscribe(OpenSettingsWindow);
			}
		}

		private void CreateUi()
		{
			IUiConfig uiConfig = _gameData.UiConfig;

			BattleCanvas battleCanvas = uiConfig.Get<BattleCanvas>().Instantiate();

			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(battleCanvas.MenuContainer);
			_hudWindow = uiConfig.Get<HudWindow>().Instantiate(battleCanvas.HudContainer);
			_aimWindow = uiConfig.Get<AimWindow>().Instantiate(battleCanvas.AimContainer);
			_battleMenu = uiConfig.Get<BattleMenu>().Instantiate(battleCanvas.BattleMenuContainer);

			SetMenuWindowView(_menuWindow, uiConfig.Get<LevelView>(), _gameData);

			_menuWindow.BuyTankButton.Disable();
			_menuWindow.FightButton.Disable();
			_menuWindow.CustomizationMenuButton.Disable();

			ILevelConfig levelConfig = _gameData.CurrentLevelConfigs;

			switch (levelConfig.LevelParameter)
			{
				case LevelParameter.None:
					break;
				case LevelParameter.Drone:
					_hudWindow.HealthBar.Disable();
					break;
				case LevelParameter.Speedometer:
					break;
				case LevelParameter.Boss:
					break;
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

			_battleMenu.RestartButton.Subscribe(OpenRestartWindow);
			_battleMenu.SettingButton.Subscribe(OpenSettingsWindow);

			_aimWindow.Disable();
			_battleMenu.Disable();
			_hudWindow.HealthBar.Disable();
			_hudWindow.KillCountView.Disable();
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

		private void OpenSettingsWindow()
		{
		}

		private void OpenRestartWindow()
		{
		}

		private void CancelFire()
		{
			_isFireCanceled = true;
			ZoomOut();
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
	}
}
