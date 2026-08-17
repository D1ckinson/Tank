using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class LoseWindow : UiElement
	{
		[field: SerializeField] public TMP_Text MoneyCountText { get; private set; }
		
		[field: SerializeField] public TMP_Text TimerText { get; private set; }
		
		[field: SerializeField] public Image AdTimerOutline { get; private set; }
		
		[field: SerializeField] public Button ReturnButton { get; private set; }
		
		[field: SerializeField] public Button ContinueForAdButton { get; private set; }

		private void OnDestroy()
		{
			if (ContinueForAdButton != null)
			{
				ContinueForAdButton.UnsubscribeAll();
			}

			if (ReturnButton != null)
			{
				ReturnButton.UnsubscribeAll();
			}
		}
	}
}
