using System;
using Animations;
using Assets.Game.Scripts.Bullets;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Enemies
{
	public class Shooter : MonoBehaviour
	{
		[SerializeField] private Bullet _bullet;
		[SerializeField] private Transform _shootPoint;
		[SerializeField] private ParticleSystem _shootEffect;
		[SerializeField] private Rotator _rotator;
		[SerializeField] private Animator _animator;
		[SerializeField] private AudioSource _audio;

		[SerializeField][Min(01f)] private float _shootMaxRandomDelay = 0.2f;
		[SerializeField][Min(0.1f)] private float _shootDelay = 0.2f;
		[SerializeField][Min(0.1f)] private float _burstDelay = 3f;
		[SerializeField][Min(1)] private int _shootCount = 4;
		[SerializeField][Min(1)] private int _burstCount = 2;

		private Pool<Bullet> _bulletsPool;
		private float _nextTimeShoot;
		private float _nextTimeBurst;
		private int _currentShootCount;
		private int _currentBurstCount;

		private Transform _target;

		public event Action<Shooter> BurstEnd;

		public bool IsShooting { get; private set; }

		private void Awake()
		{
			_bulletsPool = new(_bullet.Instantiate);
		}

		private void Update()
		{
			if (IsShooting == false || _target == null)
			{
				return;
			}

			if (_rotator != null && _rotator.IsFacingTarget(_target) == false)
			{
				_rotator.RotateTo(_target);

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
				_nextTimeShoot = time + _shootDelay + Random.Range(0f, _shootMaxRandomDelay);

				return;
			}

			_currentBurstCount++;
			_currentShootCount = 0;
			_nextTimeBurst = time + _burstDelay;
			BurstEnd?.Invoke(this);
		}

		private void OnDestroy()
		{
			_bulletsPool?.Dispose();
			BurstEnd = null;
		}

		public void SetTarget(Transform target)
		{
			_target = target;
		}

		public void StartShooting()
		{
			IsShooting = true;

			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsShooted.ToString(), true);
			}
		}

		public void StopShooting()
		{
			IsShooting = false;

			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsShooted.ToString(), false);
			}
		}

		private void Shoot()
		{
			if (_animator != null)
			{
				_animator.SetTrigger(AnimatorParam.Shoot.ToString());
			}

			_shootEffect.Play();

			if (_audio != null)//
			{
				_audio.Play();
			}

			if (_bulletsPool == null || _shootPoint == null || _target == null)
			{
				return;
			}

			Bullet bullet = _bulletsPool.Get(_shootPoint);
			bullet.Fly(_target.position);
		}
	}
}
