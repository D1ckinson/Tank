using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class AimButton : UiElement, IPointerDownHandler, IPointerUpHandler
	{
		[SerializeField] private Image _image;

		public event Action PointerPressed;

		public event Action PointerReleased;

		private void OnDestroy()
		{
			PointerPressed = null;
			PointerReleased = null;
		}

		public void OnPointerDown(PointerEventData _)
		{
			PointerPressed?.Invoke();
		}

		public void OnPointerUp(PointerEventData _)
		{
			PointerReleased?.Invoke();
		}

		public void Show()
		{
			Color color = _image.color;
			color.a = 1f;
			_image.color = color;
		}

		public void Hide()
		{
			Color color = _image.color;
			color.a = 0f;
			_image.color = color;
		}
	}
}
