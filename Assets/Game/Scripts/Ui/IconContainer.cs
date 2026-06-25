using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class IconContainer : UiElement
	{
		[field: SerializeField] public Image Icon { get; private set; }
	}
}
