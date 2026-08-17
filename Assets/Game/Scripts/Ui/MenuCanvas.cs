#if UNITY_EDITOR
using Assets.Game.Scripts.Extensions;
#endif
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class MenuCanvas : UiElement
	{
		[field: SerializeField] public Transform MenuContainer { get; private set; }
		
		[field: SerializeField] public Transform SettingsContainer { get; private set; }
		
		[field: SerializeField] public Transform CustomizationContainer { get; private set; }

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif
	}
}
