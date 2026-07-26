using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class CustomizationWindow : UiElement
	{
		[field: SerializeField] public TMP_Text TankNameText { get; private set; }
		[field: SerializeField] public TMP_Text TankLevelText { get; private set; }
		[field: SerializeField] public Button BackButton { get; private set; }
	}
}
