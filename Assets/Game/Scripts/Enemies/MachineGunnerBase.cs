using Animations;
using Assets.Game.Scripts.Bullets;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class MachineGunnerBase : Enemy
	{
		[SerializeField] private Bullet _bullet;
		[SerializeField] private Transform _shootPoint;
		[SerializeField] private Rotator _rotator;
		[SerializeField] private ParticleSystem _shootEffect;
		[SerializeField][Min(0.1f)] private float _deathDelay = 1f;

		[SerializeField][Min(DelayRandomValue * 2)] private float _shootDelay = 0.2f;
		[SerializeField][Min(DelayRandomValue * 2)] private float _burstDelay = 3f;
		[SerializeField][Min(1)] private int _shootCount = 4;
		[SerializeField][Min(1)] private int _burstCount = 2;

		private Pool<Bullet> _bulletsPool;

		private float _nextTimeShoot;
		private float _nextTimeBurst;
		private int _currentShootCount;
		private int _currentBurstCount;
		private bool _isShooting;

		[field: SerializeField] public Animator Animator { get; private set; }

		private void Awake()
		{
			_bulletsPool = new(_bullet.Instantiate);
			Destroyed += Cleanup;

			OnAwake();
		}

		private void Update()
		{
			if (_isShooting == false)
			{
				OnIdle();

				return;
			}

			_rotator.RotateTo(TankPosition, transform.DirectionTo(_shootPoint));

			if (_rotator.IsFacingTarget(TankPosition, transform.DirectionTo(_shootPoint)) == false)
			{
				return;
			}

			if (_currentBurstCount >= _burstCount)
			{
				_currentBurstCount = 0;
				_currentShootCount = 0;
				_nextTimeBurst = 0f;
			}

			float time = Time.time;

			if (time < _nextTimeBurst || time < _nextTimeShoot)
			{
				return;
			}

			Shoot();
			_currentShootCount++;

			if (_currentShootCount < _shootCount)
			{
				_nextTimeShoot = time + _shootDelay;

				return;
			}

			_currentBurstCount++;
			_currentShootCount = 0;
			_nextTimeBurst = time + _burstDelay;
		}

		public sealed override void TakeDamage(float _)
		{
			Animator.enabled = false;
			_isShooting = false;

			CallDied();
			Destroy(gameObject, _deathDelay);
		}

		public sealed override void StopShooting()
		{
			_isShooting = false;
		}

		protected sealed override void OnTankFire()
		{
			if (_isShooting)
			{
				return;
			}

			_isShooting = true;
			Animator.SetBool(AnimatorParam.IsShooted.ToString(), true);
		}

		protected virtual void Shoot()
		{
			Animator.SetTrigger(AnimatorParam.Shoot.ToString());
			PlayShootEffect();

			Bullet bullet = _bulletsPool.Get(_shootPoint);
			bullet.Fly(TankPosition.position);
		}

		protected virtual void OnAwake()
		{
		}

		protected virtual void OnIdle()
		{
		}

		private void Cleanup()
		{
			_bulletsPool?.Dispose();
			Destroyed -= Cleanup;
		}

		private void PlayShootEffect()
		{
			_shootEffect.Play();
		}
	}
}
