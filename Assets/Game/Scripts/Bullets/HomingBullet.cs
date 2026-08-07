using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Enemies;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class HomingBullet : Bullet
	{
		[Header("Homing Settings")]
		[SerializeField][Min(0.1f)] private float _homingSpeed = 5f;

		private Vector3 _direction;
		private Transform _target;

		private void Update()
		{
			if (_direction == Vector3.zero)
			{
				return;
			}

			if (_target != null)
			{
				Vector3 targetDirection = (_target.position - transform.position).normalized;
				_direction = Vector3.Lerp(_direction, targetDirection, _homingSpeed * Time.deltaTime).normalized;
				transform.rotation = Quaternion.LookRotation(_direction);
			}

			float distance = FlySpeed * Time.deltaTime;

			if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, distance, MaskToHit))
			{
				transform.position = hit.point;
				OnHit();
				ShowHitEffect();
				_direction = Vector3.zero;

				return;
			}

			transform.position += _direction * distance;
		}

		private void OnTriggerEnter(Collider other)
		{
			if (_target != null || other.TryGetComponent(out Enemy enemy) == false)
			{
				return;
			}

			_target = enemy.transform;
		}

		public override void Fly(Vector3 to)
		{
			_direction = (to - transform.position).normalized;
			transform.rotation = Quaternion.LookRotation(_direction);

			_target = null;
		}

		private void OnHit()
		{
			Collider[] colliders = Physics.OverlapSphere(transform.position, DamageRadius);

			foreach (Collider collider in colliders)
			{
				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage, transform.position);
				}
			}
		}
	}
}
