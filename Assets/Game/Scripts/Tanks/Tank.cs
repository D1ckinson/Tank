using System;
using Animations;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public class Tank : MonoBehaviour
	{
		[SerializeField] private Transform[] _shootPoints;
		[SerializeField] private Animator _animator;

		private TankConfig _config;
		private Pool<Bullet> _bulletPool;
		private Transform _camera;

		public event Action<float> StartReload;

		public Transform ShootPoint => _shootPoints[0];
		public int ChargesCount { get; private set; }
		public int ShootCount { get; private set; }
		public bool IsSpecialShootReady => ChargesCount >= ShootsToCharge;
		public int MaxShootCount => _config != null ? _config.ShootCount : 1;
		public int ShootsToCharge => _config != null ? _config.ShootsToCharge : 1;

		private void Start()
		{
			_camera = Camera.main.transform;
		}

		public void Init(TankConfig config)
		{
			_config = config.ThrowIfNull();

			_bulletPool = new(_config.Bullet.Instantiate);
			ChargesCount = ShootsToCharge;
			ShootCount = MaxShootCount;
		}

		public void Shoot()
		{
			ShootCount--;
			ChargesCount++;

			Bullet bullet = _bulletPool.Get(ShootPoint);
			bullet.Fly(_camera.forward);
		}

		public void SpecialShoot()
		{
			ShootCount--;
			ChargesCount = 0;
			Shoot();//
		}

		public void Aim()
		{
			_animator.SetBool(AnimatorParam.IsAiming.ToString(), true);
		}

		public void CancelAim()
		{
			_animator.SetBool(AnimatorParam.IsAiming.ToString(), false);
		}
	}
}
