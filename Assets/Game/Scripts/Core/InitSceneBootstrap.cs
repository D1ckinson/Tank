using UnityEngine;

namespace Assets.Game.Scripts.Core
{
	public class InitSceneBootstrap : MonoBehaviour
	{
		[SerializeField] private GameConfig _gameConfig;
		[SerializeField] private UiConfig _uiConfig;

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (_gameConfig == null)
			{
				Debug.LogWarning($"{nameof(_gameConfig)} field is null!");
			}

			if (_uiConfig == null)
			{
				Debug.LogWarning($"{nameof(_uiConfig)} field is null!");
			}
		}
#endif

		public void Awake()
		{
			GameDataHolder dataHolder = new GameObject(nameof(GameDataHolder)).AddComponent<GameDataHolder>();

			dataHolder.Init(_gameConfig, _uiConfig);
			DontDestroyOnLoad(dataHolder);
		}
	}
}
