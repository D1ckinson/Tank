using System.Linq;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class MenuSceneBootstrap : MonoBehaviour
	{
		private GameDataHolder.GameData _gameData;
		private MenuWindow _menuWindow;
		private MergePanel _mergePanel;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
		}

		private void Start()
		{
			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

			gameConfig.MenuEnvironment[Biome.Winter].Instantiate();

			_mergePanel = gameConfig.MergePanel.Instantiate();
			_mergePanel.PanelFreed += ToggleBuyButton;

			Tank[] tanks = gameConfig.Tanks;

			int[] mergeGridLevels = saveService.MergeGridLevels;
			int tankLevel = saveService.TankLevel;

			tanks[tankLevel % tanks.Length].Instantiate(_mergePanel.TankPoint);

			for (int i = 0; i < mergeGridLevels.Length; i++)
			{
				tankLevel = saveService.MergeGridLevels[i];

				if (tankLevel <= 0)
				{
					continue;
				}

				MergeItem mergeItem = gameConfig.MergeItem.Instantiate();
				TankPanel tankPanel = _mergePanel.Panels[i];

				mergeItem.Init(tanks, tankLevel, tankPanel);
				tankPanel.SetItem(mergeItem);
			}

			CreateUi();
		}

		private void OnDestroy()
		{
			if (_menuWindow != null)
			{
				_menuWindow.BuyTankButton.Button.Unsubscribe(BuyTank);
			}

			if (_mergePanel != null)
			{
				_mergePanel.PanelFreed -= ToggleBuyButton;
			}
		}

		private void CreateUi()
		{
			IUiConfig uiConfig = _gameData.UiConfig;
			ISaveService saveService = _gameData.SaveService;
			IGameConfig gameConfig = _gameData.GameConfig;

			int price = CalculatePrice();

			MenuCanvas menuCanvas = uiConfig.Get<MenuCanvas>().Instantiate();

			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(menuCanvas.MenuContainer);
			_menuWindow.MoneyCountText.SetText(saveService.Money);

			BuyTankButton buyTankButton = _menuWindow.BuyTankButton;

			buyTankButton.Button.Subscribe(BuyTank);
			buyTankButton.PriceText.SetText(price);
			buyTankButton.LevelProgressBar.value = saveService.BoughtTanksCount % gameConfig.TanksForLevelUp;

			ToggleBuyButton();
		}

		private int CalculatePrice()
		{
			if (_gameData == null)
			{
				return 0;
			}

			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

			return gameConfig.TankPrice * ((saveService.BoughtTanksCount / gameConfig.TanksForLevelUp) + 1);
		}

		private void BuyTank()
		{
			TankPanel panel = _mergePanel.Panels.FirstOrDefault(panel => panel.IsEmpty);

			if (panel == null)
			{
				return;
			}

			MergeItem item = _gameData.GameConfig.MergeItem.Instantiate();
			item.Init(_gameData.GameConfig.Tanks, 0, panel);

			panel.SetItem(item);
			ToggleBuyButton();
		}

		private void ToggleBuyButton()
		{
			//BuyTankButton buyTankButton = _menuWindow.BuyTankButton;

			//bool canBuy = _mergePanel.Panels.Any(panel => panel.IsEmpty)
			//	&& _gameData.SaveService.Money >= CalculatePrice();

			//buyTankButton.Button.interactable = canBuy;
			//buyTankButton.Notification.SetActive(canBuy);
		}
	}
}
