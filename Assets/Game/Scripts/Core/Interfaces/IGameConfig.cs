using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Bootstraps;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IGameConfig : ILevelSetterData, ITankFactoryData, IJuicyAnimatorData
	{
		int TankPrice { get; }
		
		int DroneCount { get; }
		
		int TanksForLevelUp { get; }
		
		float ReviveAdTime { get; }
		
		float MoneyPerEnemy { get; }
		
		float MultiplierForLevel { get; }
		
		Color ChargeIconColor { get; }
		
		Transform Glasses { get; }
		
		Sprite NoPaintIcon { get; }
		
		MergeItem MergeItem { get; }
		
		Transform Controller { get; }
		
		MergePanel MergePanel { get; }
		
		AudioMixer AudioMixer { get; }
		
		Tank[] Tanks { get; }
		
		Sprite[] Decals { get; }
		
		Texture[] Paints { get; }
		
		DroneOperator[] Operators { get; }
		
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
