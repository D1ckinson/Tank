using System.Collections.Generic;
using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Submarine : Enemy
	{
		[SerializeField] private SplineMovement _movement;
		[SerializeField] private Shooter[] _shooters;

		private readonly List<Shooter> _aliveShooters = new();
		private int _currentShooterIndex;
		private bool _isAttacking;
		private bool _tankFired;
		private bool _isDead;

		private void Awake()
		{
			Destroyed += Cleanup;
		}

		private void Start()
		{
			Health.Died += OnDeath;
			_movement.StartMoving();

			// Собираем живых шутеров
			foreach (Shooter shooter in _shooters)
			{
				if (shooter != null)
				{
					shooter.BurstEnd += OnBurstEnd;
					_aliveShooters.Add(shooter);
				}
			}

			// Если шутеров нет - умираем
			if (_aliveShooters.Count == 0)
			{
				_isDead = true;
				Health.TakeDamage(float.MaxValue);
			}
		}

		private void Update()
		{
			if (_isDead || _isAttacking == false || _tankFired == false)
			{
				return;
			}

			// Проверяем, жив ли текущий шутер
			if (_currentShooterIndex >= _aliveShooters.Count || _aliveShooters[_currentShooterIndex] == null)
			{
				RemoveDeadShooters();

				if (_aliveShooters.Count == 0)
				{
					_isAttacking = false;
					Health.TakeDamage(float.MaxValue);
					return;
				}

				if (_currentShooterIndex >= _aliveShooters.Count)
				{
					_currentShooterIndex = 0;
				}
			}

			_aliveShooters[_currentShooterIndex].StartShooting();
			_isAttacking = false;
		}

		public override void StopShooting()
		{
			foreach (Shooter shooter in _aliveShooters)
			{
				if (shooter != null)
				{
					shooter.StopShooting();
				}
			}

			_isAttacking = false;
			_tankFired = false;
		}

		protected override void OnTankFire()
		{
			if (_isDead)
			{
				return;
			}

			_tankFired = true;

			foreach (Shooter shooter in _aliveShooters)
			{
				if (shooter != null)
				{
					shooter.SetTarget(TankPosition);
				}
			}

			RemoveDeadShooters();

			if (_aliveShooters.Count == 0)
			{
				Health.TakeDamage(float.MaxValue);
				return;
			}

			_currentShooterIndex = 0;
			_isAttacking = true;
		}

		private void OnDeath(Health _)
		{
			if (_isDead) return;

			_isDead = true;
			StopShooting();
			_movement.StopMoving();
		}

		private void OnBurstEnd(Shooter shooter)
		{
			if (_isDead || _tankFired == false)
			{
				return;
			}

			RemoveDeadShooters();

			if (_aliveShooters.Count == 0)
			{
				Health.TakeDamage(float.MaxValue);
				return;
			}

			// Переключаемся на следующий живой шутер
			_currentShooterIndex++;

			if (_currentShooterIndex >= _aliveShooters.Count)
			{
				_currentShooterIndex = 0;
			}

			_isAttacking = true;
		}

		private void RemoveDeadShooters()
		{
			for (int i = _aliveShooters.Count - 1; i >= 0; i--)
			{
				if (_aliveShooters[i] == null)
				{
					_aliveShooters.RemoveAt(i);
				}
			}
		}

		private void Cleanup()
		{
			Destroyed -= Cleanup;

			foreach (Shooter shooter in _aliveShooters)
			{
				if (shooter != null)
				{
					shooter.BurstEnd -= OnBurstEnd;
				}
			}

			_aliveShooters.Clear();
		}
	}
}