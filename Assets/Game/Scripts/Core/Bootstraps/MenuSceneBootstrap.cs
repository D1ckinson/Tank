using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class MenuSceneBootstrap : MonoBehaviour
	{
		private GameDataHolder.GameData _gameData;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
		}

		private void Start()
		{
			MenuCanvas menuCanvas = _gameData.UiConfig.Get<MenuCanvas>().Instantiate();
			_gameData.UiConfig.Get<MenuWindow>().Instantiate(menuCanvas.MenuContainer);

			_gameData.GameConfig.MergePanel.Instantiate();
			_gameData.GameConfig.MenuEnvironment[Biome.Winter].Instantiate();
		}
	}
}
