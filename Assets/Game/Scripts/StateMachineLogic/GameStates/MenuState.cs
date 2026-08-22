using System;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Generated;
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
		private readonly MergeService _mergeService;

		private Tank _tank;
		private CustomizationView _customizationView;

		public MenuState(GameData gameData, StateMachine stateMachine)
		{
			_gameData = gameData.ThrowIfNull();
			_stateMachine = stateMachine.ThrowIfNull();
			_mergeService = new(_gameData);
		}

		public override void Enter()
		{
			SceneName.Menu.Load();
			SceneManager.sceneLoaded += OnSceneLoad;
		}

		public override void Exit()
		{
			SceneManager.sceneLoaded -= OnSceneLoad;
			_mergeService.Dispose();
			_mergeService.TankUpdated -= OnTankUpdated;

			if (_gameData == null || _gameData.UiElementFactory == null)
			{
				return;
			}

			UiElementFactory elementFactory = _gameData.UiElementFactory;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.BuyTankButton.Button.Unsubscribe(_mergeService.BuyTank);
				menuWindow.FightButton.Unsubscribe(LoadBattleScene);
				menuWindow.SettingsButton.Unsubscribe(_gameData.MenuUiService.OpenSettings);
				menuWindow.CustomizationMenuButton.Button.Unsubscribe(OpenCustomization);
			}

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(_gameData.MenuUiService.CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(_gameData.AudioService.ToggleAudio);
			}

			CustomizationWindow customizationWindow = elementFactory.Get<CustomizationWindow>();

			if (customizationWindow != null)
			{
				customizationWindow.BackButton.Unsubscribe(CloseCustomization);
			}
		}

		public void Dispose()
		{
			Exit();
		}

		private void OnSceneLoad(Scene _, LoadSceneMode _1)
		{
			SceneManager.sceneLoaded -= OnSceneLoad;

			_customizationView = _gameData.GameConfig.CustomizationView.Instantiate();
			_gameData.GameConfig.MenuEnvironment[_gameData.BiomeService.CurrentBiome].Instantiate();

			CreateUi();

			_customizationView.Init(_gameData);
			_mergeService.CreatePanel();
			_mergeService.RefreshUi();
			_mergeService.TankUpdated += OnTankUpdated;

			UpdateTankView();
		}

		private void CreateUi()
		{
			_gameData.MenuUiService.CreateMenuUI(_mergeService.HasEmpty);
			UiElementFactory elementFactory = _gameData.UiElementFactory;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.FightButton.Subscribe(LoadBattleScene);
				menuWindow.BuyTankButton.Button.Subscribe(_mergeService.BuyTank);
				menuWindow.SettingsButton.Subscribe(_gameData.MenuUiService.OpenSettings);
				menuWindow.CustomizationMenuButton.Button.Subscribe(OpenCustomization);
			}

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Subscribe(_gameData.MenuUiService.CloseSettings);
				settingsWindow.MuteToggle.Subscribe(_gameData.AudioService.ToggleAudio);
			}

			CustomizationWindow customizationWindow = elementFactory.Get<CustomizationWindow>();

			if (customizationWindow != null)
			{
				customizationWindow.BackButton.Subscribe(CloseCustomization);
			}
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

		private void OpenCustomization()
		{
			_customizationView.UpdateView();
			_gameData.MenuUiService.OpenCustomizationWindow();
		}

		private void CloseCustomization()
		{
			UpdateTankView();
			_mergeService.RefreshUi();
			_gameData.MenuUiService.CloseCustomizationWindow();
		}

		private void UpdateTankView(bool isAnimated = false)
		{
			int tankLevel = _gameData.SaveService.TankLevel;
			_tank = _gameData.TankFactory.Create(tankLevel);
			_mergeService.UpdateTankView(_tank, isAnimated);
		}

		private void OnTankUpdated(Tank tank)
		{
			_tank = tank;
		}
	}
}
