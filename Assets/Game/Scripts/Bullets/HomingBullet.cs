using Assets.Game.Scripts.Enemies;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class HomingBullet : Bullet
	{
		[SerializeField][Min(0.1f)] private float _homingSpeed = 5f;
		[SerializeField][Min(0.1f)] private float _brakingSensitivity = 2f;
		[SerializeField][Range(0.1f, 0.9f)] private float _minSpeedPercent = 0.3f;

		private Vector3 _direction;
		private Transform _target;

		private void Update()
		{
			if (_direction == Vector3.zero)
			{
				return;
			}

			float speed = FlySpeed;

			if (_target != null)
			{
				Vector3 toTarget = _target.position - transform.position;
				Vector3 targetDirection = toTarget.normalized;

				float dot = Vector3.Dot(_direction, targetDirection);

				float angleDeviation = Mathf.Clamp01((1f - dot) / 2f);
				float brakingFactor = Mathf.Pow(angleDeviation, _brakingSensitivity);

				speed = Mathf.Lerp(FlySpeed, FlySpeed * _minSpeedPercent, brakingFactor);

				_direction = Vector3.Lerp(_direction, targetDirection, _homingSpeed * Time.deltaTime).normalized;
				transform.rotation = Quaternion.LookRotation(_direction);
			}

			float distance = speed * Time.deltaTime;

			if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, distance, MaskToHit))
			{
				transform.position = hit.point;
				Explode();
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
	}
}
