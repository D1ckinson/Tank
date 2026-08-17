using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class BattleMenu : UiElement
	{
		[field: SerializeField] public Button RestartButton { get; private set; }
		
		[field: SerializeField] public Button SettingButton { get; private set; }
	}
}
