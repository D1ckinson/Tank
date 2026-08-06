using UnityEngine;

namespace Assets.Game.Scripts.Movements
{
	public class RandomMovement : Movement
	{
		[Header("Random Settings")]
		[SerializeField] private float _radius = 5f;
		[SerializeField] private float _delay = 2f;
		[SerializeField] private bool _rotateToTarget = true;
		[SerializeField] private float _rotationSpeed = 10f;

		private Vector3 _origin;
		private Vector3 _currentTarget;
		private float _timer;

		private void Update()
		{
			if (IsMoving == false)
			{
				return;
			}

			if (HasArrived)
			{
				_timer -= Time.deltaTime;

				if (_timer <= 0f)
				{
					SetHasArrived(false);
					SetRandomTarget();
				}

				return;
			}

			Vector3 direction = _currentTarget - transform.position;
			float sqrDistance = direction.sqrMagnitude;

			if (sqrDistance <= SqrStopDistance)
			{
				transform.position = _currentTarget;
				_timer = _delay;

				OnArrived();

				return;
			}

			SetMoveDirection(direction.normalized);
			transform.position += MoveSpeed * Time.deltaTime * MoveDirection;

			if (_rotateToTarget && MoveDirection != Vector3.zero)
			{
				Quaternion targetRotation = Quaternion.LookRotation(MoveDirection);
				transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
			}
		}

		protected override void OnStart()
		{
			_origin = transform.position;

			SetRandomTarget();
			StartMoving();
		}

		private void SetRandomTarget()
		{
			Vector2 randomOffset = Random.insideUnitCircle * _radius;

			_currentTarget = new Vector3(
				_origin.x + randomOffset.x,
				_origin.y,
				_origin.z + randomOffset.y
			);

			StartMoveAnimation();
		}
	}
}
