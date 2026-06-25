using System.Collections.Generic;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class MenuBootstrap : MonoBehaviour
	{
		protected void SetMenuWindowView(MenuWindow menuWindow, LevelView levelViewPrefab, IMenuWindowViewData data)
		{
			menuWindow.MoneyCountText.SetText(data.Money);
			menuWindow.CurrentBiomeIcon.sprite = data.BiomeIcons[data.CurrentBiome];
			menuWindow.NextBiomeIcon.sprite = data.BiomeIcons[data.NextBiome];

			int levelIndex = data.CurrentLevelIndexInBiome;
			ILevelConfig[] levelConfigs = data.CurrentBiomeConfigs;

			IReadOnlyDictionary<LevelStatus, Sprite> levelStatusIcons = data.LevelStatusIcons;
			IReadOnlyDictionary<LevelParameter, Sprite> levelParameterIcons = data.LevelParameterIcons;

			for (int i = 0; i < levelConfigs.Length; i++)
			{
				LevelView levelView = levelViewPrefab.Instantiate(menuWindow.LevelProgressGroup);
				ILevelConfig levelConfig = levelConfigs[i];

				if (levelParameterIcons.TryGetValue(levelConfig.LevelParameter, out Sprite icon))
				{
					levelView.AdditionalIcon.sprite = icon;
					levelView.AdditionalIcon.Enable();
				}

				LevelStatus levelStatus;

				if (i < levelIndex)
				{
					levelStatus = LevelStatus.Done;
				}
				else if (i == levelIndex)
				{
					levelStatus = LevelStatus.Current;
				}
				else
				{
					levelStatus = LevelStatus.Locked;
				}

				levelView.LevelIcon.sprite = levelStatusIcons[levelStatus];
			}
		}
	}
}
