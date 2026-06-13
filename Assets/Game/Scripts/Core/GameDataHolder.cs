using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Init(GameConfig gameConfig, UiConfig uiConfig)
		{
			Data = new(gameConfig, uiConfig);
		}

		public class GameData : IGameData, ISomeData
		{
			private readonly GameConfig _gameConfig;
			private readonly UiConfig _uiConfig;

			public GameData(GameConfig gameConfig, UiConfig uiConfig)
			{
				_gameConfig = gameConfig.ThrowIfNull();
				_uiConfig = uiConfig.ThrowIfNull();
			}
		}
	}
}
