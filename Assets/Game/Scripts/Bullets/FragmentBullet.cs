using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class FragmentBullet : Bullet
	{
		[Header("Fragment Settings")]
		[SerializeField] private float _explosionDelay = 1f;

		[SerializeField] private Rigidbody _rigidbody;
		private bool _hasExploded;

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (_rigidbody != null)
			{
				_rigidbody.isKinematic = true;
			}
		}
#endif

		private void OnCollisionEnter(Collision collision)
		{
			if (_hasExploded || collision.collider.isTrigger)
			{
				return;
			}

			Explode();
		}

		public override void Fly(Vector3 to)
		{
			_rigidbody.isKinematic = false;
			_rigidbody.useGravity = true;

			if (to != Vector3.zero)
			{
				_rigidbody.AddForce(to, ForceMode.Impulse);
			}
		}

		private void Explode()
		{
			if (_hasExploded)
			{
				return;
			}

			_hasExploded = true;

			Collider[] colliders = Physics.OverlapSphere(transform.position, DamageRadius);

			foreach (Collider collider in colliders)
			{
				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage);
				}
			}

			ShowHitEffect();

			_rigidbody.isKinematic = true;
			_rigidbody.velocity = Vector3.zero;
		}
	}
}