using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class UiElementFactory
	{
		private readonly Dictionary<Type, UiElement> _uiElements;
		private readonly IUiConfig _uiConfig;

		public UiElementFactory(IUiConfig uiConfig)
		{
			_uiConfig = uiConfig.ThrowIfNull();
			_uiElements = new();
		}

		public T Create<T>(Transform parent = null, bool isActive = true)
			where T : UiElement
		{
			T uiElement = parent != null
				? _uiConfig.Get<T>().Instantiate(parent, isActive)
				: _uiConfig.Get<T>().Instantiate(isActive);

			Type type = typeof(T);

			if (_uiElements.TryGetValue(type, out UiElement previous) && previous != null)
			{
				previous.DestroyGameObject();
			}

			_uiElements[type] = uiElement;

			return uiElement;
		}

		public T Get<T>()
			where T : UiElement
		{
			if (_uiElements.TryGetValue(typeof(T), out UiElement element))
			{
				return element as T;
			}

			return default;
		}

		public void DisableAll()
		{
			foreach (UiElement element in _uiElements.Values)
			{
				if (element != null)
				{
					element.Disable();
				}
			}

			BattleCanvas battleCanvas = Get<BattleCanvas>();

			if (battleCanvas != null)
			{
				battleCanvas.Enable();
			}
		}
	}
}
