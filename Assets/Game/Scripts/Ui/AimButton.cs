using System;
using UnityEngine.EventSystems;

namespace Assets.Game.Scripts.Ui
{
	public class AimButton : UiElement, IPointerDownHandler, IPointerUpHandler
	{
		public event Action PointerDown;
		public event Action PointerUp;

		private void OnDestroy()
		{
			PointerDown = null;
			PointerUp = null;
		}

		public void OnPointerDown(PointerEventData _)
		{
			PointerDown?.Invoke();
		}

		public void OnPointerUp(PointerEventData _)
		{
			PointerUp?.Invoke();
		}
	}
}
