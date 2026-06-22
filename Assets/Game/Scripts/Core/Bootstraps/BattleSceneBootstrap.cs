using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class BattleSceneBootstrap : MonoBehaviour
	{
		private GameDataHolder.GameData _gameData;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
		}

		private void Start()
		{
			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;
			ILevelSetter levelSetter = _gameData.LevelSetter;

			LevelEnvironment levelEnvironment = levelSetter.SetLevel(saveService.GameLevel);
			Tank tank = _gameData.TankFactory.Create(saveService.TankLevel);

			tank.SetPosition(levelEnvironment.PlayerPoint);

			levelEnvironment.OrbitCamera.Init(_gameData.InputReader);
			_gameData.InputReader.Enable();
		}

		private void OnDestroy()
		{
			_gameData.InputReader.Disable();
		}
	}
}
