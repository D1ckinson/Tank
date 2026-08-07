using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Barrel : MonoBehaviour
	{
		[SerializeField] private Health _health;
		[SerializeField] private float _damage = 10f;
		[SerializeField] private float _damageRadius = 5f;

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			Gizmos.DrawWireSphere(transform.position, _damageRadius);
		}
#endif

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
			Collider[] colliders = Physics.OverlapSphere(transform.position, _damageRadius);

			foreach (Collider collider in colliders)
			{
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
