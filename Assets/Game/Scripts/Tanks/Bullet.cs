using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public abstract class Bullet : MonoBehaviour
	{
		[field: SerializeField][field: Min(0.1f)] public float FlySpeed { get; private set; } = 5f;
		[field: SerializeField][field: Min(0.1f)] public float Damage { get; private set; } = 10f;
		[field: SerializeField][field: Min(0.1f)] public float DamageRadius { get; private set; } = 5f;

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, DamageRadius);
		}
#endif

		protected abstract void OnTriggerEnter(Collider other);

		public abstract void Fly(Vector3 direction);
	}
}
