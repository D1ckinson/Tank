using Assets.Game.Scripts.Tanks;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	[CreateAssetMenu(menuName = "Configs/Enemy Config")]
	public class EnemyConfig : ScriptableObject
	{
		[field: SerializeField] public EnemyType EnemyType { get; private set; }
		[field: SerializeField] public Enemy EnemyPrefab { get; private set; }
		[field: SerializeField] public Bullet Bullet { get; private set; }
		[field: SerializeField][field: Min(0.1f)] public float Health { get; private set; } = 10f;
		[field: SerializeField][field: Min(0.1f)] public float MoveSpeed { get; private set; } = 1.5f;
		[field: SerializeField] public bool IsMoving { get; private set; }
		[field: SerializeField][field: Min(1)] public int ShootCount { get; private set; } = 4;
		[field: SerializeField][field: Min(1)] public int BurstCount { get; private set; } = 2;
		[field: SerializeField][field: Min(0.1f)] public float ShootDelay { get; private set; } = 0.2f;
		[field: SerializeField][field: Min(0.1f)] public float BurstDelay { get; private set; } = 1f;
	}
}
