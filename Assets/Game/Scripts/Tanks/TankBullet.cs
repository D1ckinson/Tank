using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public class TankBullet : Bullet
	{
		[SerializeField] private LayerMask _bulletLayer;

		private Vector3 _direction;
		private LayerMask _maskToHit;

		private void Awake()
		{
			_maskToHit = ~_bulletLayer;
		}

		private void Update()
		{
			if (_direction == Vector3.zero)
			{
				return;
			}

			float distanceThisFrame = FlySpeed * Time.deltaTime;

			if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, distanceThisFrame, _maskToHit))
			{
				transform.position = hit.point;
				Explode();

				return;
			}

			transform.position += _direction * distanceThisFrame;
		}

		private void Explode()
		{
			Collider[] colliders = Physics.OverlapSphere(transform.position, DamageRadius);

			foreach (Collider collider in colliders)
			{
				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage);
				}
			}

			_direction = Vector3.zero;
			this.Disable();
		}

		public override void Fly(Vector3 to)
		{
			_direction = (to - transform.position).normalized;
		}
	}
}
