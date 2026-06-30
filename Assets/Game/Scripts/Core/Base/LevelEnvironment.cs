using Assets.Game.Scripts.Enemies;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class LevelEnvironment : MonoBehaviour
	{
		[field: SerializeField] public EnemySpawnData[] EnemySpawnData { get; private set; }
		[field: SerializeField] public Transform PlayerPoint { get; private set; }
		[field: SerializeField] public OrbitCamera OrbitCamera { get; private set; }
		[field: SerializeField] public NewEnemy[] NewEnemy { get; private set; }
	}
}
