using System;
using Assets.Game.Scripts.Generated;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class UIBinder
	{
		private readonly IUiBinderData _data;

		private SceneName _scene;
		private Action _reviveAction;

		public UIBinder(IUiBinderData data)
		{
			_data = data.ThrowIfNull();
		}

		public void Bind(SceneName scene, Action reviveAction)
		{
			IUiService uiService = _data.UiService;

			_reviveAction = reviveAction.ThrowIfNull();
			_scene = scene;

			MenuWindow menuWindow = uiService.GetWindow<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.SettingsButton.Subscribe(OpenSettings);
			}

			BattleMenu battleMenu = uiService.GetWindow<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.SettingButton.Subscribe(OpenSettings);
				battleMenu.RestartButton.Subscribe(OpenRestartWindow);
			}

			RestartWindow restartWindow = uiService.GetWindow<RestartWindow>();

			if (restartWindow != null)
			{
				restartWindow.YesButton.Subscribe(RestartLevel);
				restartWindow.NoButton.Subscribe(CloseRestartWindow);
				restartWindow.ExitButton.Subscribe(CloseRestartWindow);
			}

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Subscribe(CloseSettings);
				settingsWindow.MuteToggle.Subscribe(_data.AudioService.ToggleAudio);
			}

			VictoryWindow victoryWindow = uiService.GetWindow<VictoryWindow>();

			if (victoryWindow != null)
			{
				victoryWindow.AdRewardButton.Subscribe(Reward);
				victoryWindow.ContinueButton.Subscribe(LoadMenu);
				victoryWindow.SpeedometerContinueButton.Subscribe(LoadMenu);
			}

			LoseWindow loseWindow = uiService.GetWindow<LoseWindow>();

			if (loseWindow != null)
			{
				loseWindow.ReturnButton.Subscribe(LoadMenu);
				loseWindow.ContinueForAdButton.Subscribe(ShowReviveAd);
			}
		}

		public void Unbind()
		{
			IUiService uiService = _data.UiService;

			MenuWindow menuWindow = uiService.GetWindow<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.SettingsButton.Unsubscribe(OpenSettings);
			}

			BattleMenu battleMenu = uiService.GetWindow<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.SettingButton.Unsubscribe(OpenSettings);
				battleMenu.RestartButton.Unsubscribe(OpenRestartWindow);
			}

			RestartWindow restartWindow = uiService.GetWindow<RestartWindow>();

			if (restartWindow != null)
			{
				restartWindow.YesButton.Unsubscribe(RestartLevel);
				restartWindow.NoButton.Unsubscribe(CloseRestartWindow);
				restartWindow.ExitButton.Unsubscribe(CloseRestartWindow);
			}

			SettingsWindow settingsWindow = uiService.GetWindow<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(_data.AudioService.ToggleAudio);
			}

			VictoryWindow victoryWindow = uiService.GetWindow<VictoryWindow>();

			if (victoryWindow != null)
			{
				victoryWindow.AdRewardButton.Unsubscribe(Reward);
				victoryWindow.ContinueButton.Unsubscribe(LoadMenu);
				victoryWindow.SpeedometerContinueButton.Unsubscribe(LoadMenu);
			}

			LoseWindow loseWindow = uiService.GetWindow<LoseWindow>();

			if (loseWindow != null)
			{
				loseWindow.ReturnButton.Unsubscribe(LoadMenu);
				loseWindow.ContinueForAdButton.Unsubscribe(ShowReviveAd);
			}
		}

		private void OpenSettings()
		{
			Time.timeScale = 0f;
			_data.UiService.GetWindow<SettingsWindow>().Enable();
			LockInput();
		}

		private void CloseSettings()
		{
			Time.timeScale = 1f;
			_data.UiService.GetWindow<SettingsWindow>().Disable();
			UnlockInput();
		}

		private void OpenRestartWindow()
		{
			Time.timeScale = 0f;
			_data.UiService.GetWindow<RestartWindow>().Enable();
			LockInput();
		}

		private void CloseRestartWindow()
		{
			Time.timeScale = 1f;
			_data.UiService.GetWindow<RestartWindow>().Disable();
			UnlockInput();
		}

		private void LockInput()
		{
			_data.InputReader.Disable();
			_data.UiService.ToggleMenuButtons(false);
		}

		private void UnlockInput()
		{
			_data.InputReader.Enable();
			_data.UiService.ToggleMenuButtons(true);
		}

		private void RestartLevel()
		{
			Time.timeScale = 1f;
			_scene.Load();
		}

		private void LoadMenu()
		{
			YG2.InterstitialAdvShow();
			SceneName.Menu.Load();
		}

		private void Reward()
		{
			int money = _data.UiService.GetWindow<VictoryWindow>().RewardSpeedometer.Stop();
			YG2.RewardedAdvShow(nameof(AddRewardMoney), AddRewardMoney);
		}

		private void AddRewardMoney()
		{
			int money = _data.UiService.GetWindow<VictoryWindow>().RewardSpeedometer.Stop();
			_data.SaveService.AddMoney(money);
			LoadMenu();
		}

		private void ShowReviveAd()
		{
			YG2.RewardedAdvShow(nameof(Revive), Revive);
		}

		private void Revive()
		{
			_data.InputReader.Enable();
			_data.UiService.ToggleMenuOptions(true);
			_data.UiService.GetWindow<LoseWindow>().Disable();
			_reviveAction?.Invoke();
		}
	}
}
