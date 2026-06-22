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

	[CreateAssetMenu(menuName = "Configs/Tank Config")]
	public class TankConfig : ScriptableObject
	{
		[field: SerializeField]
		public Bullet Bullet { get; private set; }

		[field: SerializeField]
		public Bullet SpecialBullet { get; private set; }

		[field: SerializeField]
		[field: Min(1)]
		public int ShootCount { get; private set; } = 4;

		[field: SerializeField]
		[field: Min(1f)]
		public float ReloadTime { get; private set; } = 2f;

		private void OnEnable()
		{
			if (SpecialBullet == null)
			{
				SpecialBullet = Bullet;
			}
		}
	}

	public abstract class Bullet : MonoBehaviour
	{

	}
}
