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
		public MergeItem MergeItem { get; }
		public MergePanel MergePanel { get; }
		public AudioMixer AudioMixer { get; }
		public Tank[] Tanks { get; }
		public int TankPrice { get; }
		public int DroneCount { get; }
		public int TanksForLevelUp { get; }
		public float ReviveAdTime { get; }
		public Biome[] BiomeOrder { get; }
		public IReadOnlyDictionary<Icon, Sprite> Icons { get; }
		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
		public IReadOnlyDictionary<Biome, Material[]> EnemyMaterials { get; }
		public IReadOnlyDictionary<Biome, Transform> MenuEnvironment { get; }
		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
	}
}
