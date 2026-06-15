using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Init(IGameConfig gameConfig, IUiConfig uiConfig)
		{
			Data = new(gameConfig, uiConfig);
		}

		public class GameData
		{
			public readonly IGameConfig GameConfig;
			public readonly IUiConfig UiConfig;

			public GameData(IGameConfig gameConfig, IUiConfig uiConfig)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();
			}
		}
	}
}
