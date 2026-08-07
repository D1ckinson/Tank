using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class FragmentBullet : Bullet
	{
		[SerializeField][Min(0.1f)] private float _enableDelay = 0.2f;
		[SerializeField] private Rigidbody _rigidbody;
		[SerializeField] private Collider _collider;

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

		private void OnDestroy()
		{
			CancelInvoke();
		}

		public override void Fly(Vector3 to)
		{
			_rigidbody.isKinematic = false;
			_rigidbody.useGravity = true;
			_collider.enabled = false;

			if (to != Vector3.zero)
			{
				_rigidbody.AddForce(to, ForceMode.Impulse);
			}

			Invoke(nameof(EnableCollider), _enableDelay);
		}

		private void EnableCollider()
		{
			_collider.enabled = true;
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
					damageable.TakeDamage(Damage, transform.position);
				}
			}

			ShowHitEffect();

			_rigidbody.velocity = Vector3.zero;
			_rigidbody.isKinematic = true;
		}
	}
}