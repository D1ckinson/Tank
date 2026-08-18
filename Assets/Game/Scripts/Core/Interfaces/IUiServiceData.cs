using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Ui;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiServiceData
	{
		int Money { get; }

		Color ChargeIconColor { get; }

		IUiConfig UiConfig { get; }

		IBiomeService BiomeService { get; }

		ITankEconomyService TankEconomyService { get; }

		BattleUiController BattleUiController { get; }

		UiElementFactory UiElementFactory { get; }

		IReadOnlyDictionary<Icon, Sprite> Icons { get; }

		IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }

		IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }

		IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
	}
}
