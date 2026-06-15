using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.MergeLogic;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IGameConfig
	{
		IReadOnlyDictionary<Biome, Transform> MenuEnvironment { get; }
		MergePanel MergePanel { get; }
	}
}
