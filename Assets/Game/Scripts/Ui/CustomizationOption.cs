using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class CustomizationOption : UiElement
	{
		[SerializeField] private Image _icon;
		[SerializeField] private Image _selectIcon;
		[SerializeField] private Image _selectFrame;
		[SerializeField] private RawImage _rawIcon;

		public bool CanHighlight = true;

		[field: SerializeField] public Transform LockView { get; private set; }
		
		[field: SerializeField] public Button Button { get; private set; }
		
		[field: SerializeField] public Button AdUnlockButton { get; private set; }

		private void OnDestroy()
		{
			if (AdUnlockButton != null)
			{
				AdUnlockButton.UnsubscribeAll();
			}

			if (Button != null)
			{
				Button.UnsubscribeAll();
			}
		}

		public void SetIcon(Sprite sprite)
		{
			_icon.sprite = sprite.ThrowIfNull();
			_rawIcon.Disable();
		}

		public void SetIcon(Texture texture)
		{
			_rawIcon.texture = texture.ThrowIfNull();
			_icon.Disable();
		}

		public void DisableSelection()
		{
			ToggleSelection(false);
		}

		public void EnableSelection()
		{
			ToggleSelection(true);
		}

		private void ToggleSelection(bool isOn)
		{
			if (CanHighlight == false)
			{
				return;
			}

			_selectFrame.SetActive(isOn);
			_selectIcon.SetActive(isOn);
		}
	}
}
