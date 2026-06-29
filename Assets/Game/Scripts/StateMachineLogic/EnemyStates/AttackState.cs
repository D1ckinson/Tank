using System;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	[Preserve]
	public class AttackState : EnemyState, IDisposable
	{
		private readonly Enemy _enemy;
		private readonly Transform _target;

		private readonly int _shootCount;
		private readonly int _burstCount;
		private readonly float _shootDelay;
		private readonly float _burstDelay;

		private float _nextTimeShoot;
		private float _nextTimeBurst;
		private int _currentShootCount;
		private int _currentBurstCount;

		public AttackState(
			StateMachine stateMachine,
			Enemy enemy,
			Transform target,
			int shootCount,
			int burstCount,
			float shootDelay,
			float burstDelay)
			: base(stateMachine)
		{
			_enemy = enemy.ThrowIfNull();
			_target = target.ThrowIfNull();

			_shootCount = shootCount.ThrowIfZeroOrLess();
			_burstCount = burstCount.ThrowIfZeroOrLess();
			_shootDelay = shootDelay.ThrowIfZeroOrLess();
			_burstDelay = burstDelay.ThrowIfZeroOrLess();
		}

		public override void Enter()
		{
			_currentShootCount = 0;
			_currentBurstCount = 0;
			_nextTimeShoot = 0f;
			_nextTimeBurst = 0f;

			_enemy.HealthChanged += OnHealthChange;
		}

		public override void Update()
		{
			if (_enemy.Rotator.IsFacingTarget(_target) == false)
			{
				_enemy.Rotator.RotateTo(_target);

				return;
			}

			if (_currentBurstCount >= _burstCount)
			{
				if (TrySetState<MoveState>())
				{
					return;
				}

				_currentBurstCount = 0;
				_currentShootCount = 0;
				_nextTimeBurst = 0f;
			}

			float time = Time.time;

			if (time < _nextTimeBurst || time < _nextTimeShoot)
			{
				return;
			}

			_enemy.Shoot();
			_currentShootCount++;

			if (_currentShootCount < _shootCount)
			{
				_nextTimeShoot = time + _shootDelay;

				return;
			}

			_currentBurstCount++;
			_currentShootCount = 0;
			_nextTimeBurst = time + _burstDelay;
		}

		public override void Exit()
		{
			_enemy.HealthChanged -= OnHealthChange;
		}

		public void Dispose()
		{
			_enemy.HealthChanged -= OnHealthChange;
		}
	}
}