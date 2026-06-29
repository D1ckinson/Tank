using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class AttackState : EnemyState
	{
		private readonly Enemy _enemy;
		private readonly Transform _target;

		private readonly int _shootCount;
		private readonly int _burstCount;
		private readonly float _shootDelay;
		private readonly float _burstDelay;
		private readonly float _rotationSpeed;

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
			float burstDelay,
			float rotationSpeed = 180f)
			: base(stateMachine)
		{
			_enemy = enemy.ThrowIfNull();
			_target = target.ThrowIfNull();

			_shootCount = shootCount.ThrowIfZeroOrLess();
			_burstCount = burstCount.ThrowIfZeroOrLess();
			_shootDelay = shootDelay.ThrowIfZeroOrLess();
			_burstDelay = burstDelay.ThrowIfZeroOrLess();
			_rotationSpeed = rotationSpeed.ThrowIfNegative();
		}

		public override void Enter()
		{
			_currentShootCount = 0;
			_currentBurstCount = 0;
			_nextTimeShoot = 0f;
			_nextTimeBurst = 0f;
		}

		public override void Update()
		{
			if (ShouldTurn())
			{
				RotateTowardsTarget();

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

		private bool ShouldTurn()
		{
			Quaternion targetRotation = GetTargetRotation();
			float angle = Quaternion.Angle(_enemy.transform.rotation, targetRotation);

			return angle > 5f;
		}

		private void RotateTowardsTarget()
		{
			Quaternion targetRotation = GetTargetRotation();

			_enemy.transform.rotation = Quaternion.RotateTowards(
				_enemy.transform.rotation,
				targetRotation,
				_rotationSpeed * Time.deltaTime);

			float angle = Quaternion.Angle(_enemy.transform.rotation, targetRotation);

			if (angle >= 1f)
			{
				return;
			}

			_enemy.transform.rotation = targetRotation;
		}

		private Quaternion GetTargetRotation()
		{
			Vector3 directionToTarget = (_target.position - _enemy.transform.position).normalized;

			directionToTarget.y = 0;

			return directionToTarget.sqrMagnitude < 0.001f
				? _enemy.transform.rotation
				: Quaternion.LookRotation(directionToTarget);
		}
	}
}