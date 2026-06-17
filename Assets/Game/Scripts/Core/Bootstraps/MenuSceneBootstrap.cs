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

			Tank[] tanks = gameConfig.Tanks;

			int[] mergeGridLevels = saveService.MergeGridLevels;
			int tankLevel = saveService.TankLevel;

			tanks[tankLevel % tanks.Length].Instantiate(_mergePanel.TankPoint);

			for (int i = 0; i < mergeGridLevels.Length; i++)
			{
				tankLevel = saveService.MergeGridLevels[i];

				if (tankLevel < 0)
				{
					continue;
				}

				MergeItem mergeItem = gameConfig.MergeItem.Instantiate();
				TankPanel tankPanel = _mergePanel.Panels[i];

				mergeItem.Init(tanks, tankLevel, tankPanel);
				tankPanel.SetItem(mergeItem);
			}

			_mergePanel.PanelSetItem += UpdateBuyButtonView;
			_mergePanel.PanelSetItem += SaveField;
			_mergePanel.PanelCleaned += UpdateBuyButtonView;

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
				_mergePanel.PanelSetItem -= UpdateBuyButtonView;
				_mergePanel.PanelSetItem -= SaveField;
				_mergePanel.PanelCleaned -= UpdateBuyButtonView;
			}
		}

		private void CreateUi()
		{
			IUiConfig uiConfig = _gameData.UiConfig;
			ISaveService saveService = _gameData.SaveService;
			IGameConfig gameConfig = _gameData.GameConfig;

			MenuCanvas menuCanvas = uiConfig.Get<MenuCanvas>().Instantiate();

			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(menuCanvas.MenuContainer);
			_menuWindow.MoneyCountText.SetText(saveService.Money);

			BuyTankButton buyTankButton = _menuWindow.BuyTankButton;
			buyTankButton.Button.Subscribe(BuyTank);

			UpdateBuyButtonView();
		}

		private void SaveField()
		{
			_gameData.SaveService.SaveField(_mergePanel.Panels);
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

			item.Init(_gameData.GameConfig.Tanks, GetSpawnLevel(), panel);
			panel.SetItem(item);

			ISaveService saveService = _gameData.SaveService;

			saveService.SpendMoney(CalculatePrice());
			saveService.IncreaseBoughtTanksCount();
			saveService.SaveField(_mergePanel.Panels);

			UpdateBuyButtonView();
		}

		private void UpdateBuyButtonView()
		{
			BuyTankButton buyTankButton = _menuWindow.BuyTankButton;
			ISaveService saveService = _gameData.SaveService;

			int price = CalculatePrice();

			bool canBuy = _mergePanel.Panels.Any(panel => panel.IsEmpty)
				&& saveService.Money >= price;

			buyTankButton.Button.interactable = canBuy;
			buyTankButton.Notification.SetActive(canBuy);

			int levelProgress = saveService.BoughtTanksCount % _gameData.GameConfig.TanksForLevelUp;

			buyTankButton.LevelNumber.SetText(GetSpawnLevel());
			buyTankButton.LevelProgressBar.value = levelProgress;
			buyTankButton.PriceText.SetText(price);

			_menuWindow.MoneyCountText.SetText(saveService.Money);
		}

		private int GetSpawnLevel()
		{
			return _gameData.SaveService.BoughtTanksCount / _gameData.GameConfig.TanksForLevelUp;
		}
	}
}
