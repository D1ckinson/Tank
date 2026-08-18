using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class UiHelper
	{
		private IUiHelperData _data;

		public void Init(IUiHelperData data)
		{
			_data = data.ThrowIfNull();
		}

		public IconContainer[] CreateIconGroup(int count, Icon icon, Transform parent, Color color)
		{
			IconContainer[] containers = new IconContainer[count];
			IconContainer prefab = _data.UiConfig.Get<IconContainer>();

			for (int i = 0; i < count; i++)
			{
				IconContainer container = prefab.Instantiate(parent);
				Image image = container.Icon;

				image.sprite = _data.Icons[icon];
				image.color = color;

				containers[i] = container;
			}

			return containers;
		}

		public void SetMenuWindowView()
		{
			MenuWindow menuWindow = _data.UiElementFactory.Get<MenuWindow>();
			menuWindow.MoneyCountText.SetText(_data.Money);
			menuWindow.CurrentBiomeIcon.sprite = _data.BiomeIcons[_data.BiomeService.CurrentBiome];
			menuWindow.NextBiomeIcon.sprite = _data.BiomeIcons[_data.BiomeService.NextBiome];

			int levelIndex = _data.BiomeService.CurrentLevelIndexInBiome;
			ILevelConfig[] levelConfigs = _data.BiomeService.CurrentBiomeConfigs;

			IReadOnlyDictionary<LevelStatus, Sprite> levelStatusIcons = _data.LevelStatusIcons;
			IReadOnlyDictionary<LevelParameter, Sprite> levelParameterIcons = _data.LevelParameterIcons;
			LevelView levelViewPrefab = _data.UiConfig.Get<LevelView>();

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

		public BattleCanvas CreateBattleUI()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			BattleCanvas battleCanvas = elementFactory.Create<BattleCanvas>();
			HudWindow hudWindow = elementFactory.Create<HudWindow>(battleCanvas.HudContainer);
			MenuWindow menuWindow = elementFactory.Create<MenuWindow>(battleCanvas.MenuContainer);

			_data.UiHelper.SetMenuWindowView();

			elementFactory.Create<AimWindow>(battleCanvas.AimContainer, false);
			elementFactory.Create<BattleMenu>(battleCanvas.BattleMenuContainer, false);
			elementFactory.Create<LoseWindow>(battleCanvas.LoseWindowContainer, false);
			elementFactory.Create<SettingsWindow>(battleCanvas.SettingsContainer, false);
			elementFactory.Create<RestartWindow>(battleCanvas.RestartWindowContainer, false);
			elementFactory.Create<VictoryWindow>(battleCanvas.VictoryWindowContainer, false);

			menuWindow.FightButton.Disable();
			menuWindow.BuyTankButton.Disable();
			menuWindow.CustomizationMenuButton.Disable();

			hudWindow.HealthBar.Disable();
			hudWindow.ReloadView.Disable();
			hudWindow.KillCountView.Disable();

			return battleCanvas;
		}
	}
}
