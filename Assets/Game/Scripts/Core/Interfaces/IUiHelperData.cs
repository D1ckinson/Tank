using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiHelperData : IUiServiceData
	{
		IUiConfig UiConfig { get; }

		IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }

		IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }

		IReadOnlyDictionary<Icon, Sprite> Icons { get; }

		IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
	}
}
