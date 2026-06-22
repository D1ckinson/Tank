using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IGameConfig : ILevelSetterData, ITankFactoryData
	{
		public IReadOnlyDictionary<Biome, Transform> MenuEnvironment { get; }
		public MergePanel MergePanel { get; }
		public Tank[] Tanks { get; }
		public MergeItem MergeItem { get; }
		public int TankPrice { get; }
		public int TanksForLevelUp { get; }
	}
}
