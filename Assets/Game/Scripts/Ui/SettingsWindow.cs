using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class SettingsWindow : UiElement
	{
		[field: SerializeField] public Toggle VibroToggle { get; private set; }
		
		[field: SerializeField] public Toggle MuteToggle { get; private set; }
		
		[field: SerializeField] public Button ExitButton { get; private set; }

		private void OnDestroy()
		{
			VibroToggle.UnsubscribeAll();
			MuteToggle.UnsubscribeAll();
			ExitButton.UnsubscribeAll();
		}
	}
}
