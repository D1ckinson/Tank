using UnityEngine;

namespace Assets.Game.Scripts.Core
{
	public class GameDataHolder : MonoBehaviour
	{
		public GameData Data { get; private set; }

		public void Method()
		{
			Data = new();
		}

		public class GameData : IGameData, ISomeData
		{

		}
	}
}
