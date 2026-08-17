using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Barrel : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _damage = 10f;
		[SerializeField][Min(0.1f)] private float _damageRadius = 5f;
		[SerializeField][Min(1)] private int _hitCount = 10;
		[SerializeField] private Health _health;

		private Collider[] _colliders;

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, _damageRadius);
		}
#endif

		private void Awake()
		{
			_colliders = new Collider[_hitCount];
		}

		private void Start()
		{
			_health.Died += Explode;
		}

		private void OnDestroy()
		{
			if (_health != null)
			{
				_health.Died -= Explode;
			}
		}

		private void Explode(Health _)
		{
			int count = Physics.OverlapSphereNonAlloc(transform.position, _damageRadius, _colliders);

			for (int i = 0; i < count; i++)
			{
				Collider collider = _colliders[i];

				if (collider.gameObject == gameObject)
				{
					return;
				}

				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(_damage, transform.position);
				}
			}
		}
	}
}
