using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Robot : Enemy
	{
		[SerializeField] private Collider _hitZone;
		[SerializeField] private ArmorPart[] _armorParts;
		[SerializeField] private PathMovement _movement;
		[SerializeField] private LaserShooter _laserShooter;
		[SerializeField] private Rotator _rotator;
		[SerializeField] private Animator _animator;

		[SerializeField][Min(0.1f)] private float _shootDuration = 3f;
		[SerializeField][Min(0.1f)] private float _idleDuration = 8f;

		private bool _tankFired;
		private bool _isShootingCycle;
		private float _cycleTimer;

		private void Start()
		{
			Health.Died += OnDeath;
			_movement.ArrivedAtTarget += OnArrivedAtTarget;
		}

		private void Update()
		{
			if (_tankFired == false)
			{
				return;
			}

			_cycleTimer += Time.deltaTime;

			if (_isShootingCycle == false)
			{
				_laserShooter.StopShooting();

				if (_cycleTimer >= _idleDuration)
				{
					_isShootingCycle = true;
					_cycleTimer = 0f;
					_laserShooter.SetTarget(TankPosition);
					_movement.StopMoving();
				}

				return;
			}

			_rotator.RotateTo(TankPosition);

			if (_rotator.IsFacingTarget(TankPosition) == false)
			{
				_laserShooter.StopShooting();

				return;
			}

			_laserShooter.StartShooting();

			if (_cycleTimer >= _shootDuration)
			{
				_laserShooter.StopShooting();
				_isShootingCycle = false;
				_cycleTimer = 0f;
				_movement.StartMoving();
			}
		}

		private void OnDestroy()
		{
			if (_movement != null)
			{
				_movement.ArrivedAtTarget -= OnArrivedAtTarget;
			}

			if (Health != null)
			{
				Health.Died -= OnDeath;
			}
		}

		public override void StopShoot()
		{
			_laserShooter.StopShooting();
			_tankFired = false;
			_isShootingCycle = false;
			_cycleTimer = 0f;
		}

		protected override void OnTankFire()
		{
			if (_tankFired)
			{
				return;
			}

			_tankFired = true;
			_isShootingCycle = false;
			_cycleTimer = 0f;
		}

		private void OnArrivedAtTarget()
		{
			if (_tankFired == false || _isShootingCycle)
			{
				return;
			}

			_movement.StartMoving();
		}

		private void OnDeath(Health _)
		{
			StopShoot();
			_movement.StopMoving();
			_hitZone.isTrigger = true;
			_animator.enabled = false;

			foreach (ArmorPart part in _armorParts)
			{
				if (part != null)
				{
					part.TakeDamage(default, default);
				}
			}
		}
	}
}
