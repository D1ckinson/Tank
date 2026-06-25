using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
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

			CreateUi();
		}

		private void OnDestroy()
		{
			_gameData.InputReader.Disable();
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

			aimButton.PointerDown += Zoom;//
			aimButton.PointerUp += Fire;//

			_aimWindow.BackButton.Subscribe(CancelFire);//

			IconContainer iconContainerPrefab = uiConfig.Get<IconContainer>();

			Transform bulletsIconsParent = _aimWindow.BulletsIconsGroup;
			_bulletIcons = new IconContainer[_tank.ShootCount];

			for (int i = 0; i < _bulletIcons.Length; i++)//
			{
				IconContainer iconContainer = iconContainerPrefab.Instantiate(bulletsIconsParent);
				iconContainer.Icon.sprite = _gameData.GameConfig.Icons[Icon.Bullet];

				_bulletIcons[i] = iconContainer;
			}

			Transform chargeIconsParent = _aimWindow.ChargeIconsGroup;
			_chargeIcons = new IconContainer[_tank.ShootsToCharge];

			for (int i = 0; i < _chargeIcons.Length; i++)//
			{
				IconContainer iconContainer = iconContainerPrefab.Instantiate(chargeIconsParent);
				iconContainer.Icon.sprite = _gameData.GameConfig.Icons[Icon.Charge];

				_bulletIcons[i] = iconContainer;
			}

			_battleMenu.RestartButton.Subscribe(OpenRestartWindow);//
			_battleMenu.SettingButton.Subscribe(OpenSettingsWindow);//

			_aimWindow.Disable();
			_battleMenu.Disable();
			_hudWindow.HealthBar.Disable();
			_hudWindow.KillCountView.Disable();
		}

		private void OpenSettingsWindow()
		{
		}

		private void OpenRestartWindow()
		{
		}

		private void CancelFire()
		{
		}

		private void Fire()
		{
		}

		private void Zoom()
		{
			_levelEnvironment.OrbitCamera.ZoomIn();
		}
	}
}
