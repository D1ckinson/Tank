using System;
using System.Linq;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public class Tank : MonoBehaviour
	{
		[SerializeField] private Transform[] _shootPoints;

		private TankConfig _config;
		private Pool<Bullet> _bulletPool;
		private int _shootCount;

		public event Action<float> StartReload;

		public Vector3 ShootPoint { get; private set; }
		public Vector3[] ShootPoints { get; private set; }
		public int ShootCount => _config != null ? _config.ShootCount : 1;
		public int ShootsToCharge => _config != null ? _config.ShootsToCharge : 1;

		private void Awake()
		{
			ShootPoint = _shootPoints[0].position;
			ShootPoints = _shootPoints.Select(point => point.position).ToArray();
		}

		public void Init(TankConfig config)
		{
			_config = config.ThrowIfNull();

			_bulletPool = new(_config.Bullet.Instantiate);
			_shootCount = _config.ShootCount;
		}

		public void Shoot()
		{

		}

		public void SpecialShoot()
		{

		}
	}
}
