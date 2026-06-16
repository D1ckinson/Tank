#if UNITY_EDITOR
using Assets.Game.Scripts.Extensions;
#endif
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class TankLevelView : MonoBehaviour
	{
		[SerializeField] private TMP_Text _levelText;

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif

		private void Awake()
		{
			this.Disable();
		}

		public void SetLevel(int level)
		{
			_levelText.SetText(level.ThrowIfNegative());
			this.Enable();
		}
	}
}
