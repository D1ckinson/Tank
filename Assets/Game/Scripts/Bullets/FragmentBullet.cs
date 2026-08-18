using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class FragmentBullet : Bullet
	{
		[SerializeField][Min(0.1f)] private float _enableDelay = 0.2f;
		[SerializeField] private Rigidbody _rigidbody;
		[SerializeField] private Collider _collider;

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
			if (collision.collider.isTrigger)
			{
				return;
			}

			Explode();
			_rigidbody.isKinematic = true;
			_rigidbody.velocity = Vector3.zero;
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
	}
}
