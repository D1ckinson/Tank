using System;
using System.Linq;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class MergeService : IDisposable
	{
		private readonly GameData _gameData;

		private MergePanel _mergePanel;

		public MergeService(GameData gameData)
		{
			_gameData = gameData.ThrowIfNull();
		}

		public event Action<Tank> TankUpdated;

		public bool HasEmpty => _mergePanel != null && _mergePanel.HasEmpty;

		public void CreatePanel()
		{
			Dispose();

			GameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

			_mergePanel = gameConfig.MergePanel.Instantiate();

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

			_mergePanel.PanelItemSet += OnPanelItemSet;
			_mergePanel.PanelCleaned += OnPanelCleaned;
			_mergePanel.ItemLevelIncreased += OnItemLevelIncrease;
		}

		public void Dispose()
		{
			if (_mergePanel != null)
			{
				_mergePanel.PanelItemSet -= OnPanelItemSet;
				_mergePanel.PanelCleaned -= OnPanelCleaned;
				_mergePanel.ItemLevelIncreased -= OnItemLevelIncrease;
			}
		}

		public void BuyTank()
		{
			TankPanel panel = _mergePanel.Panels.FirstOrDefault(panel => panel.IsEmpty);

			if (panel == null)
			{
				Debug.LogWarning("MergeService: No empty panel found");

				return;
			}

			MergeItem item = _gameData.GameConfig.MergeItem.Instantiate();
			item.Init(_gameData.GameConfig.Tanks, _gameData.TankEconomyService.SpawnLevel, panel);
			panel.SetItem(item);

			ISaveService saveService = _gameData.SaveService;
			saveService.SpendMoney(_gameData.TankEconomyService.TankPrice);
			saveService.IncreaseBoughtTanksCount();
			saveService.SaveField(_mergePanel.Panels);

			UpdateBuyButtonView();
		}

		public void UpdateTankView(Tank tank, bool isAnimated = false)
		{
			tank.ThrowIfNull();

			_gameData.CustomizationService.Customize(tank);
			_mergePanel.SetCurrentTankView(tank.transform);
			_mergePanel.TankLevelText.SetText(_gameData.SaveService.TankLevel);

			if (isAnimated)
			{
				AnimateView(tank);
			}
		}

		public void SaveField()
		{
			_gameData.SaveService.SaveField(_mergePanel.Panels);
		}

		public void RefreshUi()
		{
			UpdateBuyButtonView();
		}

		private void UpdateBuyButtonView()
		{
			_gameData.MenuUiService.UpdateBuyButtonView(_mergePanel.HasEmpty);
		}

		private void AnimateView(Tank tank)
		{
			tank.ThrowIfNull();

			_gameData.JuicyAnimator.Drop(
				tank.transform,
				onComplete: () => _gameData.JuicyAnimator.Play(tank.transform, onComplete: () => tank.MenuShoot()));
		}

		private void OnPanelItemSet()
		{
			UpdateBuyButtonView();
			SaveField();
		}

		private void OnPanelCleaned()
		{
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

			int tankLevel = saveService.TankLevel;
			Tank tank = _gameData.TankFactory.Create(tankLevel);
			UpdateTankView(tank, true);

			TankUpdated?.Invoke(tank);
		}
	}
}
