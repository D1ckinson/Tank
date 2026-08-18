using System;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using YG;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class UIBinder
	{
		private IUiBinderData _data;
		private Action _reloadAction;
		private Action _reviveAction;
		private Action _setMenuState;

		public void Init(IUiBinderData data, Action setMenuState)
		{
			_data = data.ThrowIfNull();
			_setMenuState = setMenuState.ThrowIfNull();
		}

		public void Bind(Action reloadAction, Action reviveAction)
		{
			UiElementFactory elementFactory = _data.UiElementFactory;

			_reviveAction = reviveAction.ThrowIfNull();
			_reloadAction = reloadAction;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.SettingsButton.Subscribe(OpenSettings);
			}

			BattleMenu battleMenu = elementFactory.Get<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.SettingButton.Subscribe(OpenSettings);
				battleMenu.RestartButton.Subscribe(OpenRestartWindow);
			}

			RestartWindow restartWindow = elementFactory.Get<RestartWindow>();

			if (restartWindow != null)
			{
				restartWindow.YesButton.Subscribe(RestartLevel);
				restartWindow.NoButton.Subscribe(CloseRestartWindow);
				restartWindow.ExitButton.Subscribe(CloseRestartWindow);
			}

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Subscribe(CloseSettings);
				settingsWindow.MuteToggle.Subscribe(_data.AudioService.ToggleAudio);
			}

			VictoryWindow victoryWindow = elementFactory.Get<VictoryWindow>();

			if (victoryWindow != null)
			{
				victoryWindow.AdRewardButton.Subscribe(Reward);
				victoryWindow.ContinueButton.Subscribe(LoadMenu);
				victoryWindow.SpeedometerContinueButton.Subscribe(LoadMenu);
			}

			LoseWindow loseWindow = elementFactory.Get<LoseWindow>();

			if (loseWindow != null)
			{
				loseWindow.ReturnButton.Subscribe(LoadMenu);
				loseWindow.ContinueForAdButton.Subscribe(ShowReviveAd);
			}
		}

		public void Unbind()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();

			if (menuWindow != null)
			{
				menuWindow.SettingsButton.Unsubscribe(OpenSettings);
			}

			BattleMenu battleMenu = elementFactory.Get<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.SettingButton.Unsubscribe(OpenSettings);
				battleMenu.RestartButton.Unsubscribe(OpenRestartWindow);
			}

			RestartWindow restartWindow = elementFactory.Get<RestartWindow>();

			if (restartWindow != null)
			{
				restartWindow.YesButton.Unsubscribe(RestartLevel);
				restartWindow.NoButton.Unsubscribe(CloseRestartWindow);
				restartWindow.ExitButton.Unsubscribe(CloseRestartWindow);
			}

			SettingsWindow settingsWindow = elementFactory.Get<SettingsWindow>();

			if (settingsWindow != null)
			{
				settingsWindow.ExitButton.Unsubscribe(CloseSettings);
				settingsWindow.MuteToggle.Unsubscribe(_data.AudioService.ToggleAudio);
			}

			VictoryWindow victoryWindow = elementFactory.Get<VictoryWindow>();

			if (victoryWindow != null)
			{
				victoryWindow.AdRewardButton.Unsubscribe(Reward);
				victoryWindow.ContinueButton.Unsubscribe(LoadMenu);
				victoryWindow.SpeedometerContinueButton.Unsubscribe(LoadMenu);
			}

			LoseWindow loseWindow = elementFactory.Get<LoseWindow>();

			if (loseWindow != null)
			{
				loseWindow.ReturnButton.Unsubscribe(LoadMenu);
				loseWindow.ContinueForAdButton.Unsubscribe(ShowReviveAd);
			}
		}

		private void OpenSettings()
		{
			Time.timeScale = 0f;
			_data.UiElementFactory.Get<SettingsWindow>().Enable();
			LockInput();
		}

		private void CloseSettings()
		{
			Time.timeScale = 1f;
			_data.UiElementFactory.Get<SettingsWindow>().Disable();
			UnlockInput();
		}

		private void OpenRestartWindow()
		{
			Time.timeScale = 0f;
			_data.UiElementFactory.Get<RestartWindow>().Enable();
			LockInput();
		}

		private void CloseRestartWindow()
		{
			Time.timeScale = 1f;
			_data.UiElementFactory.Get<RestartWindow>().Disable();
			UnlockInput();
		}

		private void LockInput()
		{
			_data.InputReader.Disable();
			_data.BattleUiController.ToggleMenuButtons(false);
		}

		private void UnlockInput()
		{
			_data.InputReader.Enable();
			_data.BattleUiController.ToggleMenuButtons(true);
		}

		private void RestartLevel()
		{
			Time.timeScale = 1f;
			_reloadAction?.Invoke();
		}

		private void LoadMenu()
		{
			YG2.InterstitialAdvShow();
			_setMenuState?.Invoke();
		}

		private void Reward()
		{
			int money = _data.UiElementFactory.Get<VictoryWindow>().RewardSpeedometer.Stop();
			YG2.RewardedAdvShow(nameof(AddRewardMoney), AddRewardMoney);
		}

		private void AddRewardMoney()
		{
			int money = _data.UiElementFactory.Get<VictoryWindow>().RewardSpeedometer.Stop();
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
			_data.BattleUiController.ToggleMenuOptions(true);
			_data.UiElementFactory.Get<LoseWindow>().Disable();
			_reviveAction?.Invoke();
		}
	}
}
