#if UNITY_EDITOR
using Assets.Game.Scripts.Extensions;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class BuyTankButton : NotificationButton
	{
		[field: SerializeField] public TMP_Text LevelNumber { get; private set; }
		
		[field: SerializeField] public Slider LevelProgressBar { get; private set; }
		
		[field: SerializeField] public TMP_Text PriceText { get; private set; }

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif
	}
}
