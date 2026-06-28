using System;
using Animations;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public class Tank : MonoBehaviour
	{
		[SerializeField] private Animator _animator;
		[SerializeField] private Transform[] _shootPoints;

		private TankConfig _config;
		private Transform _camera;
		private Pool<Bullet> _bulletPool;
		private Pool<Bullet> _specialBulletPool;

		public event Action<float> StartReload;
		public event Action Fired;

		public int ChargesCount { get; private set; }
		public int AmmoCount { get; private set; }
		public bool IsSpecialShootReady => ChargesCount >= ShootsToCharge;
		public int MaxAmmoCount => _config != null ? _config.AmmoCount : 1;
		public int ShootsToCharge => _config != null ? _config.ShootsToCharge : 1;

		private void Start()
		{
			_camera = Camera.main.transform;
		}

		private void OnDestroy()
		{
			StartReload = null;
			Fired = null;
		}

		public void Init(TankConfig config)
		{
			_config = config.ThrowIfNull();

			_bulletPool = new(_config.Bullet.Instantiate);
			_specialBulletPool = new(_config.SpecialBullet.Instantiate);

			ChargesCount = ShootsToCharge;
			AmmoCount = MaxAmmoCount;
		}

		public void Shoot()
		{
			AmmoCount--;
			ChargesCount++;

			ExecuteShoot(_config.ShootCount, _bulletPool);
		}

		public void SpecialShoot()
		{
			AmmoCount--;
			ChargesCount = 0;

			ExecuteShoot(_config.SpecialShootCount, _specialBulletPool);
		}

		public void Aim()
		{
			_animator.SetBool(AnimatorParam.IsAiming.ToString(), true);
		}

		public void CancelAim()
		{
			_animator.SetBool(AnimatorParam.IsAiming.ToString(), false);
		}

		private void ExecuteShoot(int count, Pool<Bullet> bulletsPool)
		{
			Fired?.Invoke();

			for (int i = 0; i < count; i++)
			{
				Transform position = _shootPoints.GetCyclic(i);
				Bullet bullet = bulletsPool.Get(position);

				Vector3 direction = _camera.forward;
				bullet.Fly(direction);
			}
		}
	}
}
