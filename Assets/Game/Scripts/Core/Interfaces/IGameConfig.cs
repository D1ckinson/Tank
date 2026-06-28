using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IGameConfig : ILevelSetterData, ITankFactoryData
	{
		public MergePanel MergePanel { get; }
		public Tank[] Tanks { get; }
		public MergeItem MergeItem { get; }
		public int TankPrice { get; }
		public int TanksForLevelUp { get; }
		public Biome[] BiomeOrder { get; }
		public IReadOnlyDictionary<Biome, Transform> MenuEnvironment { get; }
		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons { get; }
		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons { get; }
		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons { get; }
		public IReadOnlyDictionary<Icon, Sprite> Icons { get; }
		public IReadOnlyDictionary<EnemyType, EnemyConfig> EnemyConfigs { get; }
	}
}
