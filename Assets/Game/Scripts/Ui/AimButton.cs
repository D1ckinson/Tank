using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class AimButton : UiElement, IPointerDownHandler, IPointerUpHandler
	{
		[SerializeField] private Image _image;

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
