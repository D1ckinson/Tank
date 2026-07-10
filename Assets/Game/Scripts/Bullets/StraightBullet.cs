using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public abstract class StraightBullet : Bullet
	{
		private Vector3 _direction;

		private void Update()
		{
			if (_direction == Vector3.zero)
			{
				return;
			}

			float distanceThisFrame = FlySpeed * Time.deltaTime;

			if (Physics.Raycast(transform.position, _direction, out RaycastHit hit, distanceThisFrame, MaskToHit) == false)
			{
				transform.position += _direction * distanceThisFrame;

				return;
			}

			transform.position = hit.point;
			_direction = Vector3.zero;

			OnHit(hit);
			ShowHitEffect();
		}

		public sealed override void Fly(Vector3 to)
		{
			_direction = (to - transform.position).normalized;
			transform.rotation = Quaternion.LookRotation(_direction);
		}

		protected abstract void OnHit(RaycastHit hit);
	}
}
