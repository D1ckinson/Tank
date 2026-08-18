using System;
using System.Linq;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
	[Preserve]
	public class MenuState : State, IDisposable
	{
		private readonly GameData _gameData;
		private readonly StateMachine _stateMachine;

		private Tank _tank;
		private MergePanel _mergePanel;
		private CustomizationView _customizationView;

		public MenuState(GameData gameData, StateMachine stateMachine)
		{
			_gameData = gameData.ThrowIfNull();
			_stateMachine = stateMachine.ThrowIfNull();
		}

		public override void Enter()
		{
			SceneName.Menu.Load();
			SceneManager.sceneLoaded += OnSceneLoad;
		}

		public override void Exit()
		{
			SceneManager.sceneLoaded -= OnSceneLoad;

			if (_gameData == null || _gameData.UiElementFactory == null)
			{
				return;
			}

			UiElementFactory elementFactory = _gameData.UiElementFactory;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.BuyTankButton.Button.Unsubscribe(BuyTank);
				menuWindow.FightButton.Unsubscribe(LoadBattleScene);
				menuWindow.SettingsButton.Unsubscribe(OpenSettings);
				menuWindow.CustomizationMenuButton.Button.Unsubscribe(OpenCustomization);
			}

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(_gameData.AudioService.ToggleAudio);
			}

			CustomizationWindow customizationWindow = elementFactory.Get<CustomizationWindow>();

			if (customizationWindow != null)
			{
				customizationWindow.BackButton.Unsubscribe(CloseCustomization);
			}

			if (_mergePanel != null)
			{
				_mergePanel.PanelItemSet -= UpdateBuyButtonView;
				_mergePanel.PanelItemSet -= SaveField;
				_mergePanel.PanelCleaned -= UpdateBuyButtonView;
				_mergePanel.ItemLevelIncreased -= OnItemLevelIncrease;
				_mergePanel.MouseDownCallback.Clicked -= OnTankClick;
			}
		}

		public void Dispose()
		{
			Exit();
		}

		private void OnSceneLoad(Scene _, LoadSceneMode _1)
		{
			SceneManager.sceneLoaded -= OnSceneLoad;

			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;
			_customizationView = _gameData.GameConfig.CustomizationView.Instantiate();

			gameConfig.MenuEnvironment[_gameData.BiomeService.CurrentBiome].Instantiate();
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

			_mergePanel.PanelItemSet += UpdateBuyButtonView;
			_mergePanel.PanelItemSet += SaveField;
			_mergePanel.PanelCleaned += UpdateBuyButtonView;
			_mergePanel.ItemLevelIncreased += OnItemLevelIncrease;
			_mergePanel.MouseDownCallback.Clicked += OnTankClick;

			CreateUi();

			_customizationView.Init(_gameData);

			UpdateTankView();
		}

		private void CreateUi()
		{
			_gameData.MenuUiService.CreateMenuUI(_mergePanel.HasEmpty);
			UiElementFactory elementFactory = _gameData.UiElementFactory;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();
			menuWindow.FightButton.Subscribe(LoadBattleScene);
			menuWindow.BuyTankButton.Button.Subscribe(BuyTank);
			menuWindow.SettingsButton.Subscribe(OpenSettings);
			menuWindow.CustomizationMenuButton.Button.Subscribe(OpenCustomization);

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();
			settingsWindow.ExitButton.Subscribe(CloseSettings);
			settingsWindow.MuteToggle.Subscribe(_gameData.AudioService.ToggleAudio);

			CustomizationWindow customizationWindow = elementFactory.Get<CustomizationWindow>();
			customizationWindow.BackButton.Subscribe(CloseCustomization);
		}

		private void LoadBattleScene()
		{
			switch (_gameData.BiomeService.CurrentLevelConfig.LevelParameter)
			{
				case LevelParameter.Drone:
					_stateMachine.SetState<DroneState>();
					break;

				default:
					_stateMachine.SetState<TankState>();
					break;
			}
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
			item.Init(_gameData.GameConfig.Tanks, _gameData.TankEconomyService.SpawnLevel, panel);
			panel.SetItem(item);

			ISaveService saveService = _gameData.SaveService;
			saveService.SpendMoney(_gameData.TankEconomyService.TankPrice);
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

			UpdateTankView(true);
		}

		private void AnimateView()
		{
			_gameData.JuicyAnimator.Drop(
				_tank.transform,
				onComplete: () => _gameData.JuicyAnimator.Play(_tank.transform, onComplete: OnTankClick));
		}

		private void OnTankClick()
		{
			_tank.MenuShoot();
		}

		private void UpdateTankView(bool isAnimated = false)
		{
			int tankLevel = _gameData.SaveService.TankLevel;
			_tank = _gameData.TankFactory.Create(tankLevel);

			_gameData.CustomizationService.Customize(_tank);
			_mergePanel.SetCurrentTankView(_tank.transform);
			_mergePanel.TankLevelText.SetText(tankLevel);

			if (isAnimated)
			{
				AnimateView();
			}
		}

		private void UpdateBuyButtonView()
		{
			_gameData.MenuUiService.UpdateBuyButtonView(_mergePanel.HasEmpty);
		}

		private void CloseSettings()
		{
			_gameData.MenuUiService.ToggleMenuSettings(false);
		}

		private void OpenSettings()
		{
			_gameData.MenuUiService.ToggleMenuSettings(true);
		}

		private void OpenCustomization()
		{
			UiElementFactory elementFactory = _gameData.UiElementFactory;

			_customizationView.UpdateView();
			elementFactory.Get<MenuWindow>().Disable();
			elementFactory.Get<CustomizationWindow>().Enable();
		}

		private void CloseCustomization()
		{
			UiElementFactory elementFactory = _gameData.UiElementFactory;

			UpdateTankView();
			elementFactory.Get<MenuWindow>().Enable();
			elementFactory.Get<CustomizationWindow>().Disable();
		}
	}
}
