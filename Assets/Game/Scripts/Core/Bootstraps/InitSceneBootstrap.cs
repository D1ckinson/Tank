using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class InitSceneBootstrap : MonoBehaviour
	{
		[SerializeField] private GameConfig _gameConfig;
		[SerializeField] private UiConfig _uiConfig;

#if UNITY_EDITOR
		private void OnValidate()
		{
			this.WarnIfFieldsNull();
		}
#endif

		public void Awake()
		{
			GameDataHolder dataHolder = new GameObject(nameof(GameDataHolder)).AddComponent<GameDataHolder>();

			dataHolder.Init(_gameConfig, _uiConfig);
			DontDestroyOnLoad(dataHolder);
		}

		private void Start()
		{
			SceneManager.LoadScene((int)SceneName.Menu);
		}
	}
}
