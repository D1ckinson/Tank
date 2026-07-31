using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationService : ICustomizationService
	{
		private readonly ICustomizationServiceData _data;

		public CustomizationService(ICustomizationServiceData data)
		{
			_data = data.ThrowIfNull();
		}

		public void Customize(Tank tank)
		{
			tank.ThrowIfNull();

			ApplyDecal(tank);
			ApplyPaint(tank);
		}

		private void ApplyDecal(Tank tank)
		{
			int decalIndex = _data.SaveService.DecalIndex;

			if (decalIndex >= 0)
			{
				Sprite decal = _data.GameConfig.Decals[decalIndex];
				tank.SetDecal(decal);
			}
			else
			{
				tank.SetDecal();
			}
		}

		private void ApplyPaint(Tank tank)
		{
			int paintIndex = _data.SaveService.PaintIndex;
			Texture paint = paintIndex >= 0 ? _data.GameConfig.Paints[paintIndex] : null;

			if (tank.MaterialApplier != null)
			{
				tank.MaterialApplier.ApplyPaint(paint);
			}
		}
	}
}
