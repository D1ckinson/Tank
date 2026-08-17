using Assets.Game.Scripts.Core.Interfaces;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class ArcBullet : Bullet
	{
		[SerializeField][Min(0f)] private float _arcHeight = 5f;
		[SerializeField] private Ease _flyEase = Ease.Linear;

		private Tween _flyTween;
		private Vector3 _startPosition;
		private Vector3 _targetPosition;

		private void OnDestroy()
		{
			_flyTween?.Kill();
		}

		public override void Fly(Vector3 to)
		{
			_startPosition = transform.position;
			_targetPosition = to;

			_flyTween?.Kill();

			float distance = Vector3.Distance(_startPosition, _targetPosition);
			float duration = distance / FlySpeed;

			_flyTween = transform.DOJump(to, _arcHeight, 1, duration)
				.SetEase(_flyEase)
				.OnUpdate(RotateTowardsTarget)
				.OnComplete(Strike);
		}

		private void RotateTowardsTarget()
		{
			Vector3 direction = (_targetPosition - transform.position).normalized;

			if (direction != Vector3.zero)
			{
				Quaternion targetRotation = Quaternion.LookRotation(direction);
				transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
			}
		}

		private void Strike()
		{
			int count = Physics.OverlapSphereNonAlloc(transform.position, DamageRadius, Colliders);

			for (int i = 0; i < count; i++)
			{
				Collider collider = Colliders[i];

				if (collider.TryGetComponent(out IDamageable damageable))
				{
					damageable.TakeDamage(Damage, transform.position);
				}
			}

			ShowHitEffect();
		}
	}
}