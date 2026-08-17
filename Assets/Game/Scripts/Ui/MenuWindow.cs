#if UNITY_EDITOR
using Assets.Game.Scripts.Extensions;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class MenuWindow : UiElement
	{
		[field: SerializeField] public TMP_Text MoneyCountText { get; private set; }
		
		[field: SerializeField] public Button RemoveAdButton { get; private set; }
		
		[field: SerializeField] public Button SettingsButton { get; private set; }
		
		[field: SerializeField] public Image CurrentBiomeIcon { get; private set; }
		
		[field: SerializeField] public Image NextBiomeIcon { get; private set; }
		
		[field: SerializeField] public Transform LevelProgressGroup { get; private set; }
		
		[field: SerializeField] public NotificationButton CustomizationMenuButton { get; private set; }
		
		[field: SerializeField] public Button FightButton { get; private set; }
		
		[field: SerializeField] public BuyTankButton BuyTankButton { get; private set; }

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif
	}
}
