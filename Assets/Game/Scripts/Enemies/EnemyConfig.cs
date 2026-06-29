using Assets.Game.Scripts.Tanks;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	[CreateAssetMenu(menuName = "Configs/Enemy Config")]
	public class EnemyConfig : ScriptableObject
	{
		private const float DelayRandomValue = 0.1f;

		[SerializeField][Min(DelayRandomValue * 2)] private float _shootDelay = 0.2f;
		[SerializeField][Min(DelayRandomValue * 2)] private float _burstDelay = 1f;

		[field: SerializeField] public EnemyType EnemyType { get; private set; }
		[field: SerializeField] public Enemy EnemyPrefab { get; private set; }
		[field: SerializeField] public Bullet Bullet { get; private set; }
		[field: SerializeField][field: Min(0.1f)] public float Health { get; private set; } = 10f;
		[field: SerializeField][field: Min(0.1f)] public float MoveSpeed { get; private set; } = 1.5f;
		[field: SerializeField][field: Min(1)] public int ShootCount { get; private set; } = 4;
		[field: SerializeField][field: Min(1)] public int BurstCount { get; private set; } = 2;

		public float ShootDelay => _shootDelay + Random.Range(-DelayRandomValue, DelayRandomValue);
		public float BurstDelay => _burstDelay + Random.Range(-DelayRandomValue, DelayRandomValue);
	}
}
