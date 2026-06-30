using Animations;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class MachineGunnerBase : NewEnemy
	{
		[field: SerializeField] public Animator _animator;
		[field: SerializeField] public Transform _shootPoint;
		[field: SerializeField] public Rotator _rotator;
		[field: SerializeField] public Bullet _bullet;
		[field: SerializeField][field: Min(0.1f)] protected float _deathDelay = 1f;

		[field: SerializeField][field: Min(DelayRandomValue * 2)] public float ShootDelay { get; private set; } = 0.2f;
		[field: SerializeField][field: Min(DelayRandomValue * 2)] public float BurstDelay { get; private set; } = 1f;
		[field: SerializeField][field: Min(1)] public int ShootCount { get; private set; } = 4;
		[field: SerializeField][field: Min(1)] public int BurstCount { get; private set; } = 2;

		public float NextTimeShoot { get; private set; }
		public float NextTimeBurst { get; private set; }
		public int CurrentShootCount { get; private set; }
		public int CurrentBurstCount { get; private set; }

		protected Pool<Bullet> _bulletsPool;
		protected bool _isShooting;

		private void Awake()
		{
			_bulletsPool = new(_bullet.Instantiate);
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

			if (CurrentBurstCount >= BurstCount)
			{
				CurrentBurstCount = 0;
				CurrentShootCount = 0;
				NextTimeBurst = 0f;
			}

			float time = Time.time;

			if (time < NextTimeBurst || time < NextTimeShoot)
			{
				return;
			}

			Shoot();
			CurrentShootCount++;

			if (CurrentShootCount < ShootCount)
			{
				NextTimeShoot = time + ShootDelay;
				return;
			}

			CurrentBurstCount++;
			CurrentShootCount = 0;
			NextTimeBurst = time + BurstDelay;
		}

		public sealed override void TakeDamage(float _)
		{
			_animator.enabled = false;
			_isShooting = false;
			Destroy(gameObject, _deathDelay);
		}

		protected sealed override void OnTankFire()
		{
			if (_isShooting)
			{
				return;
			}

			_isShooting = true;
			_animator.SetBool(AnimatorParam.IsShooted.ToString(), true);
		}

		protected sealed override void OnDestroyAction()
		{
			_bulletsPool?.Dispose();
		}

		protected virtual void Shoot()
		{
			_animator.SetTrigger(AnimatorParam.Shoot.ToString());

			Bullet bullet = _bulletsPool.Get(_shootPoint);
			bullet.Fly(TankPosition.position);
		}

		protected virtual void OnAwake()
		{
		}

		protected virtual void OnIdle()
		{
		}
	}
}
