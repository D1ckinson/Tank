using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class RicochetBullet : Bullet
	{
		[SerializeField][Min(1)] private int _maxRicochets = 3;
		[SerializeField][Min(0.1f)] private float _startOffset = 2f;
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

			Vector3 position = Vector3.MoveTowards(
				transform.position,
				_targetPosition,
				FlySpeed * Time.deltaTime);

			transform.position = position;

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
			if (_ricochetCount >= _maxRicochets)
			{
				Explode();
				_direction = Vector3.zero;

				return;
			}

			_ricochetCount++;

			Explode(false);

			Vector3 randomDirection = Random.insideUnitSphere.normalized;
			randomDirection.y = 0;

			bool isHit = Physics.Raycast(
				transform.position + randomDirection * _startOffset,
				randomDirection,
				out RaycastHit randomHit,
				_searchRadius);

			if (isHit)
			{
				_target = null;
				_targetPosition = randomHit.point;
				_direction = randomDirection;
				transform.rotation = Quaternion.LookRotation(_direction);
				ShowHitEffect();

				return;
			}

			_direction = Vector3.zero;
		}
	}
}
