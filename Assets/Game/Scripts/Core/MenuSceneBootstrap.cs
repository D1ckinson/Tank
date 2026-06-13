using UnityEngine;

namespace Assets.Game.Scripts.Core
{
	public class MenuSceneBootstrap : MonoBehaviour
	{
		public GameDataHolder gameDataHolder;

		private void Awake()
		{
			gameDataHolder = FindObjectOfType<GameDataHolder>();
		}
	}
}
