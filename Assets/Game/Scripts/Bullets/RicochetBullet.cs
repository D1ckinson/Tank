using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Enemies;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class RicochetBullet : Bullet
	{
		[Header("Ricochet Settings")]
		[SerializeField][Min(1)] private int _maxRicochets = 3;
		[SerializeField][Min(0.1f)] private float _searchRadius = 10f;
		[SerializeField][Min(0.1f)] private float _arriveDistance = 0.3f;

		private int _ricochetCount;
		private Vector3 _direction;
		private Vector3 _targetPosition;
		private Transform _target;

		private void Update()
		{
			if (_direction == Vector3.zero)
			{
				return;
			}

			if (_target != null)
			{
				_targetPosition = _target.position;
				_direction = (_targetPosition - transform.position).normalized;
				transform.rotation = Quaternion.LookRotation(_direction);
			}

			transform.position = Vector3.MoveTowards(transform.position, _targetPosition, FlySpeed * Time.deltaTime);

			if (Vector3.Distance(transform.position, _targetPosition) <= _arriveDistance)
			{
				OnReachTarget();
			}
		}

		public override void Fly(Vector3 to)
		{
			_targetPosition = to;
			_direction = (to - transform.position).normalized;
			transform.rotation = Quaternion.LookRotation(_direction);
			_target = null;
			_ricochetCount = 0;
		}

		private void OnReachTarget()
		{
			DealDamage();

			if (_ricochetCount >= _maxRicochets)
			{
				Explode();

				return;
			}

			_ricochetCount++;

			Collider[] colliders = Physics.OverlapSphere(transform.position, _searchRadius);

			foreach (Collider collider in colliders)
			{
				if (collider.TryGetComponent(out Enemy enemy))
				{
					_target = enemy.transform;
					_targetPosition = _target.position;
					ShowHitEffect();

					return;
				}
			}

			Vector3 randomDirection = Random.insideUnitSphere.normalized;
			randomDirection.y = 0;

			if (Physics.Raycast(transform.position + randomDirection * 2f, randomDirection, out RaycastHit randomHit, _searchRadius))
			{
				_target = null;
				_targetPosition = randomHit.point;
				_direction = randomDirection;
				transform.rotation = Quaternion.LookRotation(_direction);
				ShowHitEffect();

				return;
			}

			Explode();
		}

		private void DealDamage()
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

		private void Explode()
		{
			DealDamage();
			ShowHitEffect();
			_direction = Vector3.zero;
		}
	}
}