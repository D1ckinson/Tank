using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IGameConfig : ILevelSetterData, ITankFactoryData
	{
		int TankPrice { get; }
		int DroneCount { get; }
		int TanksForLevelUp { get; }
		float ReviveAdTime { get; }
		Sprite NoPaintIcon { get; }
		MergeItem MergeItem { get; }
		MergePanel MergePanel { get; }
		AudioMixer AudioMixer { get; }
		Tank[] Tanks { get; }
		Sprite[] Decals { get; }
		Texture[] Paints { get; }
		Transform[] Skins { get; }
		Sprite[] SkinIcons { get; }
		Material[] TankMaterials { get; }
		Biome[] BiomeOrder { get; }
		IReadOnlyDictionary<Icon, Sprite> Icons { get; }
		IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
		IReadOnlyDictionary<Biome, Material[]> EnemyMaterials { get; }
		IReadOnlyDictionary<Biome, Transform> MenuEnvironment { get; }
		IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
	}
}
