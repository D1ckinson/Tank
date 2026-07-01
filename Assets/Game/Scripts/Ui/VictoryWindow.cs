using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class VictoryWindow : UiElement
	{
		[field: SerializeField] public TMP_Text MoneyCountText { get; private set; }
		[field: SerializeField] public TMP_Text LevelNumberText { get; private set; }
		[field: SerializeField] public TMP_Text EarnedMoneyText { get; private set; }
		[field: SerializeField] public Button ContinueButton { get; private set; }

		private void OnDestroy()
		{
			if (ContinueButton != null)
			{
				ContinueButton.UnsubscribeAll();
			}
		}
	}
}
