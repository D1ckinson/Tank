using System;
using System.Collections.Generic;
using Assets.Scripts.Tools.Base;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class CustomizationTabsController : MonoBehaviour
	{
		[SerializeField] private TMP_Text _tabNameText;
		[SerializeField] private SerializedDictionary<CustomizationTab, Toggle> _tabs;
		[SerializeField] private SerializedDictionary<CustomizationTab, string> _tabsNames;

		private bool _isUpdating;

		public event Action<CustomizationTab> TabClicked;

		private void Awake()
		{
			foreach (KeyValuePair<CustomizationTab, Toggle> pair in _tabs)
			{
				Toggle toggle = pair.Value;
				CustomizationTab tab = pair.Key;

				toggle.Subscribe(ToggleTab);

				if (tab == CustomizationTab.Tank)
				{
					ToggleTab(true);
				}

				void ToggleTab(bool isOn)
				{
					if (_isUpdating || isOn == false)
					{
						return;
					}

					_isUpdating = true;

					try
					{
						DisableTabs();

						toggle.isOn = true;
						toggle.interactable = false;

						_tabNameText.SetText(_tabsNames[tab]);

						TabClicked?.Invoke(tab);
					}
					finally
					{
						_isUpdating = false;
					}
				}
			}
		}

		private void OnDestroy()
		{
			_tabs.ForEachValues(toggle => toggle.UnsubscribeAll());
		}

		private void DisableTabs()
		{
			foreach (Toggle toggle in _tabs.Values)
			{
				toggle.isOn = false;
				toggle.interactable = true;
			}
		}
	}
}
