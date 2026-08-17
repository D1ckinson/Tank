using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class RestartWindow : UiElement
	{
		[field: SerializeField] public Button ExitButton { get; private set; }
		
		[field: SerializeField] public Button YesButton { get; private set; }
		
		[field: SerializeField] public Button NoButton { get; private set; }

		private void OnDestroy()
		{
			ExitButton.UnsubscribeAll();
			YesButton.UnsubscribeAll();
			NoButton.UnsubscribeAll();
		}
	}
}
