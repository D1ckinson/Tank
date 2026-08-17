#if UNITY_EDITOR
using Assets.Game.Scripts.Extensions;
#endif
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class NotificationButton : UiElement
	{
		[field: SerializeField] public Button Button { get; private set; }
		
		[field: SerializeField] public Transform Notification { get; private set; }

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif
	}
}