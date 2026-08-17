using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class AimWindow : UiElement
	{
		[field: SerializeField] public DamageScreenIndicator ScreenIndicator { get; private set; }
		
		[field: SerializeField] public SuperShootView SuperShootView { get; private set; }
		
		[field: SerializeField] public Transform BulletsIconsGroup { get; private set; }
		
		[field: SerializeField] public Transform ChargeIconsGroup { get; private set; }
		
		[field: SerializeField] public Button BackButton { get; private set; }

		private void OnDestroy()
		{
			if (BackButton != null)
			{
				BackButton.UnsubscribeAll();
			}
		}
	}
}
