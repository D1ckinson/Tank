using System;
using System.Collections;
using Assets.Game.Scripts.Bullets;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Generated;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Tanks
{
	public class Tank : MonoBehaviour, IDamageable, IPlayer
	{
		[SerializeField][Min(0.1f)] private float _shootDelay = 0.2f;
		[SerializeField][Min(0.1f)] private float _maxShootDistance = 500f;
		[SerializeField] private LayerMask _bulletLayer;
		[SerializeField] private Animator _animator;
		[SerializeField] private ParticleSystem _shootEffect;
		[SerializeField] private AudioSource _shootSound;
		[SerializeField] private AudioSource _specialShootSound;
		[SerializeField] private Image[] _decals;
		[SerializeField] private Transform[] _shootPoints;

		private float _fireTime;
		private bool _isInvincible;
		private LayerMask _maskToHit;
		private Camera _camera;
		private TankConfig _config;
		private Coroutine _shootCoroutine;
		private WaitForSeconds _shootWait;
		private Pool<Bullet> _bulletPool;
		private Pool<Bullet> _specialBulletPool;
		private Pool<Bullet> _menuBulletPool;

		public event Action<float> Reloading;

		public event Action Fired;

		public event Action Revived;

		/// <summary>
		/// <para>First parameter (<see cref="float"/>) - Current health value.</para>
		/// <para>Second parameter (<see cref="float"/>) - Maximum health value.</para>
		/// </summary>
		public event Action<float, float> HealthChanged;
		public event Action<Vector3> DamageReceived;

		[field: SerializeField][field: Min(0.1f)] public float MaxHealth { get; private set; } = 100f;

		[field: SerializeField] public TankMaterialApplier MaterialApplier { get; private set; }

		[field: SerializeField] public Transform DecalParent { get; private set; }

		public float Health { get; private set; }

		public int ChargesCount { get; private set; }

		public int AmmoCount { get; private set; }

		public bool IsSpecialShootReady => ChargesCount >= ShootsToCharge;

		public int MaxAmmoCount => _config != null ? _config.AmmoCount : 1;

		public int ShootsToCharge => _config != null ? _config.ShootsToCharge : 1;

		public Transform Position => transform;

		private void Awake()
		{
			Health = MaxHealth;
			SetDecal();

			_shootWait = new(_shootDelay);
			_maskToHit = ~_bulletLayer;
		}

		private void Start()
		{
			_camera = Camera.main;
		}

		private void OnDestroy()
		{
			if (_shootCoroutine != null)
			{
				StopCoroutine(_shootCoroutine);
			}

			Reloading = null;
			Fired = null;
			Revived = null;
			HealthChanged = null;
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
			ChargesCount++;
			AmmoCount--;
			ExecuteShoot(_config.ShootCount, _bulletPool, _shootSound);
		}

		public void MenuShoot()
		{
			if (_fireTime > Time.time)
			{
				return;
			}

			if (_shootCoroutine != null)
			{
				StopCoroutine(_shootCoroutine);
			}

			_shootCoroutine = StartCoroutine(MenuShootSequence());
		}

		private IEnumerator MenuShootSequence()
		{
			_menuBulletPool ??= new(_config.MenuBullet.Instantiate, 1);

			for (int i = 0; i < _config.SpecialShootCount; i++)
			{
				Transform point = _shootPoints.GetCyclic(i);
				Bullet bullet = _menuBulletPool.Get(point);
				Vector3 targetPoint = transform.position + transform.forward * _maxShootDistance;

				bullet.Fly(targetPoint);

				_animator.SetTrigger(AnimatorParams.Shoot);
				_shootEffect.transform.position = point.position;
				_shootEffect.Play();
				_shootSound.Play();

				yield return _shootWait;
			}
		}

		public void SpecialShoot()
		{
			ChargesCount = 0;
			AmmoCount--;
			ExecuteShoot(_config.SpecialShootCount, _specialBulletPool, _specialShootSound);
		}

		public void Aim()
		{
			_animator.SetBool(AnimatorParams.IsAiming, true);
			_isInvincible = false;
		}

		public void CancelAim()
		{
			_animator.SetBool(AnimatorParams.IsAiming, false);
			_isInvincible = true;
		}

		public void TakeDamage(float damage, Vector3 damageSourcePosition)
		{
			if (_isInvincible)
			{
				return;
			}

			damage.ThrowIfNegative();

			float resultHealth = (Health - damage).ClampMin(0f);
			Health = resultHealth;

			HealthChanged?.Invoke(Health, MaxHealth);
			DamageReceived?.Invoke(transform.position.DirectionTo(damageSourcePosition).normalized);
		}

		public void Revive()
		{
			Health = MaxHealth;
			HealthChanged?.Invoke(Health, MaxHealth);
			Revived?.Invoke();
		}

		public void SetDecal(Sprite decal = null)
		{
			Color color = new(1f, 1f, 1f, 0f);

			if (decal != null)
			{
				color.a = 1f;
				_decals.ForEach(image => image.sprite = decal);
			}
			else
			{
				_decals.ForEach(image => image.sprite = null);
			}

			_decals.ForEach(image => image.color = color);
		}

		private void ExecuteShoot(int count, Pool<Bullet> bulletsPool, AudioSource audio)
		{
			if (_fireTime > Time.time)
			{
				return;
			}

			if (_shootCoroutine != null)
			{
				StopCoroutine(_shootCoroutine);
			}

			_shootCoroutine = StartCoroutine(ShootSequence(count, bulletsPool, audio));
		}

		private IEnumerator ShootSequence(int count, Pool<Bullet> bulletsPool, AudioSource audio)
		{
			Fired?.Invoke();

			for (int i = 0; i < count; i++)
			{
				Transform bulletPoint = _shootPoints.GetCyclic(i);
				Bullet bullet = bulletsPool.Get(bulletPoint);

				SendBullet(bullet);
				audio.Play();

				if (i < count - 1)
				{
					yield return _shootWait;
				}
			}

			if (AmmoCount <= 0)
			{
				Reload();
			}
		}

		private void Reload()
		{
			float reloadTime = _config.ReloadTime;

			_fireTime = Time.time + reloadTime;
			AmmoCount = MaxAmmoCount;

			Reloading?.Invoke(reloadTime);
		}

		private void SendBullet(Bullet bullet)
		{
			Ray cameraRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

			Vector3 targetPoint = Physics.Raycast(cameraRay, out RaycastHit cameraHit, _maxShootDistance, _maskToHit)
				? cameraHit.point
				: cameraRay.GetPoint(_maxShootDistance);

			bullet.Fly(targetPoint);
		}
	}
}
