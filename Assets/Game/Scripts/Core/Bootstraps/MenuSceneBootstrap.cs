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
			CreateUi();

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

				if (tankLevel <= 0)
				{
					continue;
				}

				MergeItem mergeItem = gameConfig.MergeItem.Instantiate();
				TankPanel tankPanel = _mergePanel.Panels[i];

				mergeItem.Init(tanks, tankLevel, tankPanel);
				tankPanel.SetItem(mergeItem);
			}
		}

		private void OnDestroy()
		{
			if (_menuWindow != null)
			{
				_menuWindow.BuyTankButton.Button.Unsubscribe(BuyTank);
			}
		}

		private void CreateUi()
		{
			IUiConfig uiConfig = _gameData.UiConfig;
			MenuCanvas menuCanvas = uiConfig.Get<MenuCanvas>().Instantiate();

			_menuWindow = uiConfig.Get<MenuWindow>().Instantiate(menuCanvas.MenuContainer);

			BuyTankButton buyTankButton = _menuWindow.BuyTankButton;
			buyTankButton.Button.Subscribe(BuyTank);
			//buyTankButton.PriceText.SetText();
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
		}
	}
}
