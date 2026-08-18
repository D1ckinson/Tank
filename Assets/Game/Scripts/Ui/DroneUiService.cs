using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class DroneUiService : IDroneUiService
	{
		private IUiServiceData _data;
		private IconContainer[] _droneIcons;

		public void Init(IUiServiceData data)
		{
			_data = data.ThrowIfNull();
		}

		public void SetupDroneUI(int enemyCount, int droneCount)
		{
			BattleCanvas battleCanvas = _data.UiHelper.CreateBattleUI();
			UiElementFactory elementFactory = _data.UiElementFactory;

			elementFactory.Create<DroneHud>(battleCanvas.DroneHudContainer, false);

			HudWindow hudWindow = elementFactory.Get<HudWindow>();
			hudWindow.HealthBar.Disable();
			hudWindow.KillCountText.SetText(0);
			hudWindow.EnemiesCountText.SetText(enemyCount);

			_droneIcons = _data.UiHelper.CreateIconGroup(
				droneCount,
				Icon.Drone,
				hudWindow.DroneIconGroup,
				Color.white);
		}

		public void ShowDroneHud()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.DisableAll();
			elementFactory.Get<DroneHud>().Enable();
		}

		public void HideDroneHud(int droneCount)
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.Get<DroneHud>().Disable();
			elementFactory.Get<BattleMenu>().Enable();

			HudWindow hudWindow = elementFactory.Get<HudWindow>();
			hudWindow.KillCountView.Enable();
			hudWindow.Enable();

			_droneIcons.ForEach(ComponentAction.Disable);

			for (int i = 0; i < droneCount; i++)
			{
				_droneIcons[i].Enable();
			}
		}
	}
}
