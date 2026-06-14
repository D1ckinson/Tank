using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Init(GameConfig gameConfig, UiConfig uiConfig)
		{
			Data = new(gameConfig, uiConfig);
		}

		public class GameData
		{
			public readonly GameConfig GameConfig;
			public readonly IUiConfig UiConfig;

			public GameData(GameConfig gameConfig, IUiConfig uiConfig)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();
			}
		}
	}
}
