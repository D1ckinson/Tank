using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Assets.Game.Scripts.Core.Base
{
	public class ResetProgressButton : MonoBehaviour
	{
		[SerializeField] private Button _button;

		private void Awake()
		{
			_button.Subscribe(ResetSave);
		}

		private void OnDestroy()
		{
			_button.Unsubscribe(ResetSave);
		}

		private void ResetSave()
		{
			YG2.saves = new();
			YG2.SaveProgress();

			FindObjectOfType<GameDataHolder>().DestroyGameObject();
			SceneName.Init.Load();
		}
	}
}
