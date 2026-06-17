using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Init(IGameConfig gameConfig, IUiConfig uiConfig)
		{
			ISaveService saveService = new YGSaveService();

			Data = new(gameConfig, uiConfig, saveService);
		}

		public class GameData
		{
			public readonly IGameConfig GameConfig;
			public readonly IUiConfig UiConfig;
			public readonly ISaveService SaveService;

			public GameData(IGameConfig gameConfig, IUiConfig uiConfig, ISaveService saveService)
			{
				GameConfig = gameConfig.ThrowIfNull();
				UiConfig = uiConfig.ThrowIfNull();
				SaveService = saveService.ThrowIfNull();
			}
		}
	}
}
