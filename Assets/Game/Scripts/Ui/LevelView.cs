using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class LevelView : UiElement
	{
		[field: SerializeField] public Image LevelIcon { get; private set; }
		
		[field: SerializeField] public Image AdditionalIcon { get; private set; }
	}
}
