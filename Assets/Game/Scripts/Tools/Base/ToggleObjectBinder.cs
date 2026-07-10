using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Tools.Base
{
	[RequireComponent(typeof(Toggle))]
	public class ToggleObjectBinder : MonoBehaviour
	{
		[SerializeField] private Transform _onObject;

		private Toggle _toggle;

		private void Awake()
		{
			_toggle = GetComponent<Toggle>();
		}

		private void Start()
		{
			_onObject.SetActive(_toggle.isOn);
			_toggle.Subscribe(ToggleObject);
		}

		private void OnDestroy()
		{
			_toggle.Unsubscribe(ToggleObject);
		}

		private void ToggleObject(bool isOn)
		{
			_onObject.SetActive(isOn);
		}
	}
}
