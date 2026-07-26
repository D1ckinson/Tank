using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class CustomizationOption : UiElement
	{
		[SerializeField] private Image _selectFrame;
		[SerializeField] private Image _selectIcon;

		[field: SerializeField] public Image Icon { get; private set; }
		[field: SerializeField] public Transform LockView { get; private set; }
		[field: SerializeField] public Button Button { get; private set; }

		private void Awake()
		{
			DisableSelection();
			Button.Subscribe(EnableSelection);
		}

		private void OnDestroy()
		{
			Button.Unsubscribe(EnableSelection);
			Button.UnsubscribeAll();
		}

		public void DisableSelection()
		{
			ToggleSelection(false);
		}

		private void EnableSelection()
		{
			ToggleSelection(true);
		}

		private void ToggleSelection(bool isOn)
		{
			_selectFrame.SetActive(isOn);
			_selectIcon.SetActive(isOn);
		}
	}
}
