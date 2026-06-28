using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class AttackState : EnemyState
	{
		private readonly Enemy _enemy;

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
			int shootCount,
			int burstCount,
			float shootDelay,
			float burstDelay)
			: base(stateMachine)
		{
			_enemy = enemy.ThrowIfNull();

			_shootCount = shootCount.ThrowIfZeroOrLess();
			_burstCount = burstCount.ThrowIfZeroOrLess();
			_shootDelay = shootDelay.ThrowIfZeroOrLess();
			_burstDelay = burstDelay.ThrowIfZeroOrLess();
		}

		public override void Enter()
		{
			_currentShootCount = 0;
			_currentBurstCount = 0;
		}

		public override void Update()
		{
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
	}
}
