using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MouseDownCallback : MonoBehaviour
	{
		public event Action Clicked;

		private void OnDestroy()
		{
			Clicked = null;
		}

		private void OnMouseDown()
		{
			if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}

			Clicked?.Invoke();
		}
	}
}
