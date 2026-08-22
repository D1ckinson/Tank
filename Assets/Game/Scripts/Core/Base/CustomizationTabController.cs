using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationTabController : IDisposable
	{
		private readonly GameData _gameData;
		private readonly CustomizationViewRotator _rotator;

		private CustomizationTab _tab;

		public CustomizationTabController(GameData gameData, CustomizationViewRotator rotator)
		{
			_gameData = gameData.ThrowIfNull();
			_rotator = rotator.ThrowIfNull();

			CustomizationWindow window = _gameData.UiElementFactory.Get<CustomizationWindow>();
			window.TabsController.TabClicked += OnTabClick;

			SwitchTab(CustomizationTab.Tank);
		}

		public void Dispose()
		{
			CustomizationWindow window = _gameData.UiElementFactory.Get<CustomizationWindow>();

			if (window != null)
			{
				window.TabsController.TabClicked -= OnTabClick;
			}
		}

		private void OnTabClick(CustomizationTab tab)
		{
			SwitchTab(tab);
		}

		private void SwitchTab(CustomizationTab tab)
		{
			if (_tab == tab)
			{
				return;
			}

			_tab = tab;

			CustomizationWindow window = _gameData.UiElementFactory.Get<CustomizationWindow>();

			foreach (KeyValuePair<CustomizationTab, Transform> pair in window.ContentScrolls)
			{
				bool isOn = pair.Key == tab;
				pair.Value.SetActive(isOn);
			}

			_rotator.Rotate(tab);
		}
	}
}
