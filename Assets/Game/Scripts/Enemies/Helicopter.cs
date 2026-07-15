using Assets.Game.Scripts.Movements;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Helicopter : Enemy
	{
		[SerializeField] private HelicopterMovement _movement;
		[SerializeField] private Shooter[] _shooters;
		[SerializeField] private Propeller[] _propellers;
		[SerializeField] private Health _health;
		[SerializeField] private Rotator _rotator;

		private int _currentShooterIndex;
		private bool _isAttacking;
		private bool _tankFired;

		private void Awake()
		{
			Destroyed += Cleanup;
		}

		private void Start()
		{
			_health.Died += OnDeath;
			_movement.StoppedAtNode += OnStoppedAtNode;

			_shooters.ForEach(shooter => shooter.BurstEnd += OnBurstEnd);
		}

		private void Update()
		{
			if (_isAttacking == false || _movement.IsMoving)
			{
				return;
			}

			_rotator.RotateTo(TankPosition);

			if (_rotator.IsFacingTarget(TankPosition) == false)
			{
				return;
			}

			_shooters[_currentShooterIndex].StartShooting();
			_isAttacking = false;
		}

		public override void StopShooting()
		{
			_shooters.ForEach(shooter => shooter.StopShooting());
			_isAttacking = false;
			_tankFired = false;
		}

		protected override void OnTankFire()
		{
			_tankFired = true;
			_shooters.ForEach(shooter => shooter.SetTarget(TankPosition));
		}

		private void OnDeath()
		{
			StopShooting();
			CallDied();
			_propellers.ForEach(propeller => propeller.Disable());
		}

		private void OnBurstEnd(Shooter shooter)
		{
			shooter.StopShooting();

			_currentShooterIndex++;

			if (_currentShooterIndex >= _shooters.Length)
			{
				_currentShooterIndex = 0;
				_movement.StartMoving();

				return;
			}

			_isAttacking = true;
		}

		private void OnStoppedAtNode()
		{
			if (_tankFired == false)
			{
				return;
			}

			if (_movement.IsMoving)
			{
				_movement.StopMoving();
			}

			_currentShooterIndex = 0;
			_isAttacking = true;
		}

		private void Cleanup()
		{
			Destroyed -= Cleanup;

			_movement.StoppedAtNode -= OnStoppedAtNode;
			_shooters.ForEach(shooter => shooter.BurstEnd -= OnBurstEnd);
		}
	}
}
