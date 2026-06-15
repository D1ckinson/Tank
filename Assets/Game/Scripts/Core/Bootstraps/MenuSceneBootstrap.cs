using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.MergeLogic;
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

			_gameData.GameConfig.MenuEnvironment[Biome.Winter].Instantiate();
			MergePanel mergePanel = _gameData.GameConfig.MergePanel.Instantiate();

			int[] mergeGridLevels = _gameData.SaveService.MergeGridLevels;

			for (int i = 0; i < mergeGridLevels.Length; i++)
			{
				if (mergeGridLevels[i] <= 0)
				{
					continue;
				}

				//mergePanel.GridTankPoints[i];
			}
		}
	}
}
