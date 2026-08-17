using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class MenuRicochetBullet : Bullet
	{
		private const float RaycastOffset = 0.01f;

		[SerializeField][Min(0)] private int _maxBounces = 3;
		[SerializeField][Min(0.01f)] private float _wallOffset = 0.02f;
		[SerializeField][Range(0f, 45f)] private float _maxRandomAngle = 15f;

		private int _currentBounces;
		private Vector3 _moveDirection;
		private bool _isFlying;

		public override void Fly(Vector3 to)
		{
			_currentBounces = 0;
			_isFlying = true;
			_moveDirection = (to - transform.position).normalized;
			transform.forward = _moveDirection;
		}

		private void Update()
		{
			if (_isFlying == false)
			{
				return;
			}

			float distanceLeft = FlySpeed * Time.deltaTime;

			while (distanceLeft > 0f && _isFlying)
			{
				bool isHit = Physics.Raycast(
					transform.position,
					_moveDirection,
					out RaycastHit hit,
					distanceLeft + RaycastOffset,
					MaskToHit);

				if (isHit)
				{
					float distanceToHit = Mathf.Max(0f, hit.distance - RaycastOffset);

					transform.position += _moveDirection * distanceToHit;
					distanceLeft -= distanceToHit;

					Bounce(hit);
				}
				else
				{
					transform.position += _moveDirection * distanceLeft;
					distanceLeft = 0f;
				}
			}
		}

		private void Bounce(RaycastHit hit)
		{
			_currentBounces++;

			if (_currentBounces > _maxBounces)
			{
				_isFlying = false;
				ShowHitEffect();

				return;
			}

			Vector3 reflectDirection = Vector3.Reflect(_moveDirection, hit.normal).normalized;
			float randomAngle = Random.Range(-_maxRandomAngle, _maxRandomAngle);

			_moveDirection = Quaternion.AngleAxis(randomAngle, hit.normal) * reflectDirection;
			_moveDirection.Normalize();

			transform.forward = _moveDirection;
			transform.position += hit.normal * _wallOffset;
		}
	}
}
