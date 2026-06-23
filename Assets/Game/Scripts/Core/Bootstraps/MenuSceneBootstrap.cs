using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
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

			gameConfig.MenuEnvironment[_gameData.CurrentBiome].Instantiate();
			_mergePanel = gameConfig.MergePanel.Instantiate();

			UpdateTankView();

			int tankLevel;
			int[] mergeGridLevels = saveService.MergeGridLevels;

			for (int i = 0; i < mergeGridLevels.Length; i++)
			{
				tankLevel = saveService.MergeGridLevels[i];

				if (tankLevel < 0)
				{
					continue;
				}

				MergeItem mergeItem = gameConfig.MergeItem.Instantiate();
				TankPanel tankPanel = _mergePanel.Panels[i];

				mergeItem.Init(gameConfig.Tanks, tankLevel, tankPanel);
				tankPanel.SetItem(mergeItem);
			}

			_mergePanel.PanelSetItem += UpdateBuyButtonView;
			_mergePanel.PanelSetItem += SaveField;
			_mergePanel.PanelCleaned += UpdateBuyButtonView;
			_mergePanel.ItemIncreaseLevel += OnItemLevelIncrease;

			CreateUi();
		}

		private void OnDestroy()
		{
			if (_menuWindow != null)
			{
				_menuWindow.BuyTankButton.Button.Unsubscribe(BuyTank);
				_menuWindow.FightButton.Unsubscribe(LoadBattleScene);
			}

			if (_mergePanel != null)
			{
				_mergePanel.PanelSetItem -= UpdateBuyButtonView;
				_mergePanel.PanelSetItem -= SaveField;
				_mergePanel.PanelCleaned -= UpdateBuyButtonView;
				_mergePanel.ItemIncreaseLevel -= OnItemLevelIncrease;
			}
		}

		private void CreateUi()
		{
			IUiConfig uiConfig = _gameData.UiConfig;
			IGameConfig gameConfig = _gameData.GameConfig;

			MenuCanvas menuCanvas = uiConfig.Get<MenuCanvas>().Instantiate();
			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(menuCanvas.MenuContainer);

			_menuWindow.MoneyCountText.SetText(_gameData.SaveService.Money);
			_menuWindow.CurrentBiomeIcon.sprite = gameConfig.BiomeIcons[_gameData.CurrentBiome];
			_menuWindow.NextBiomeIcon.sprite = gameConfig.BiomeIcons[_gameData.NextBiome];

			int levelIndex = _gameData.CurrentLevelIndexInBiome;
			ILevelConfig[] levelConfigs = _gameData.CurrentBiomeConfigs;
			LevelView levelViewPrefab = uiConfig.Get<LevelView>();

			IReadOnlyDictionary<LevelStatus, Sprite> levelStatusIcons = gameConfig.LevelStatusIcons;
			IReadOnlyDictionary<LevelParameter, Sprite> levelParameterIcons = gameConfig.LevelParameterIcons;

			for (int i = 0; i < levelConfigs.Length; i++)
			{
				LevelView levelView = levelViewPrefab.Instantiate(_menuWindow.LevelProgressGroup);
				ILevelConfig levelConfig = levelConfigs[i];

				if (levelParameterIcons.TryGetValue(levelConfig.LevelParameter, out Sprite icon))
				{
					levelView.AdditionalIcon.sprite = icon;
					levelView.AdditionalIcon.Enable();
				}

				LevelStatus levelStatus;

				if (i < levelIndex)
				{
					levelStatus = LevelStatus.Done;
				}
				else if (i == levelIndex)
				{
					levelStatus = LevelStatus.Current;
				}
				else
				{
					levelStatus = LevelStatus.Locked;
				}

				levelView.LevelIcon.sprite = levelStatusIcons[levelStatus];
			}

			_menuWindow.FightButton.Subscribe(LoadBattleScene);
			_menuWindow.BuyTankButton.Button.Subscribe(BuyTank);

			UpdateBuyButtonView();
		}

		private void LoadBattleScene()
		{
			SceneName.Battle.Load();
		}

		private void SaveField()
		{
			_gameData.SaveService.SaveField(_mergePanel.Panels);
		}

		private void BuyTank()
		{
			TankPanel panel = _mergePanel.Panels.FirstOrDefault(panel => panel.IsEmpty);

			if (panel == null)
			{
				return;
			}

			MergeItem item = _gameData.GameConfig.MergeItem.Instantiate();

			item.Init(_gameData.GameConfig.Tanks, _gameData.SpawnLevel, panel);
			panel.SetItem(item);

			ISaveService saveService = _gameData.SaveService;

			saveService.SpendMoney(_gameData.TankPrice);
			saveService.IncreaseBoughtTanksCount();
			saveService.SaveField(_mergePanel.Panels);

			UpdateBuyButtonView();
		}

		private void OnItemLevelIncrease(int level)
		{
			level.ThrowIfNegative();

			ISaveService saveService = _gameData.SaveService;
			saveService.SaveField(_mergePanel.Panels);

			if (level <= saveService.TankLevel)
			{
				return;
			}

			saveService.SaveTankLevel(level);

			UpdateTankView();
		}

		private void UpdateTankView()
		{
			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

			Tank[] tanks = gameConfig.Tanks;

			int tankLevel = saveService.TankLevel;
			Tank tank = tanks.GetCyclic(tankLevel).Instantiate();

			_mergePanel.SetCurrentTankView(tank.transform);
			_mergePanel.TankLevelText.SetText(tankLevel);
		}

		private void UpdateBuyButtonView()
		{
			BuyTankButton buyTankButton = _menuWindow.BuyTankButton;
			ISaveService saveService = _gameData.SaveService;

			int price = _gameData.TankPrice;

			bool canBuy = _mergePanel.Panels.Any(panel => panel.IsEmpty)
				&& saveService.Money >= price;

			buyTankButton.Button.interactable = canBuy;
			buyTankButton.Notification.SetActive(canBuy);
			buyTankButton.LevelNumber.SetText(_gameData.SpawnLevel);
			buyTankButton.PriceText.SetText(price);
			buyTankButton.LevelProgressBar.value = _gameData.LevelProgressNormalized;

			_menuWindow.MoneyCountText.SetText(saveService.Money);
		}
	}
}
