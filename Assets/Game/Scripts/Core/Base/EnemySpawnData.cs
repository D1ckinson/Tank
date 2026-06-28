using System;
using Assets.Game.Scripts.Enemies;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	[Serializable]
	public struct EnemySpawnData
	{
		public EnemyType EnemyType;
		public Transform Point;
		public Transform[] Path;
	}
}
