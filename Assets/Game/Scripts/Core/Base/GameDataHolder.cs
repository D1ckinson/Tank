using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		private void OnDestroy()
		{
			Data?.InputReader.Dispose();
		}

		public void Init(GameData data)
		{
			Data = data.ThrowIfNull();
		}
	}
}
