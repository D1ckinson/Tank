using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class TankCustomizer
	{
		private readonly GameData _gameData;
		private readonly Transform _tankPoint;

		public TankCustomizer(GameData gameData, Transform tankPoint)
		{
			_gameData = gameData.ThrowIfNull();
			_tankPoint = tankPoint.ThrowIfNull();
		}

		public Tank Tank { get; private set; }

		public void Spawn()
		{
			if (Tank != null)
			{
				Tank.DestroyGameObject();
			}

			int tankLevel = _gameData.SaveService.TankLevel;
			TankConfig tankConfig = _gameData.GameConfig.TankConfigs.GetCyclic(tankLevel);
			Tank = tankConfig.Tank.Instantiate(_tankPoint);

			_gameData.CustomizationService.Customize(Tank);

			CustomizationWindow customizationWindow = _gameData.UiElementFactory.Get<CustomizationWindow>();
			customizationWindow.TankLevelText.SetText(tankLevel);
			customizationWindow.TankNameText.SetText(tankConfig.Name);
		}

		public void ApplyCustomization()
		{
			if (Tank != null)
			{
				_gameData.CustomizationService.Customize(Tank);
			}
		}
	}
}