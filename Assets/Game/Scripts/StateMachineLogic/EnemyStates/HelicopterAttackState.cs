using System.Collections.Generic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Movements;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class HelicopterAttackState : State
	{
		private readonly StateMachine _stateMachine;
		private readonly Helicopter _helicopter;
		private readonly Movement _movement;
		private readonly Rotator _rotator;
		private readonly List<Shooter> _shooters;

		private int _currentShooterIndex;

		public HelicopterAttackState(
			StateMachine stateMachine,
			Helicopter helicopter,
			Movement movement,
			Rotator rotator,
			List<Shooter> shooters)
		{
			_stateMachine = stateMachine.ThrowIfNull();
			_helicopter = helicopter.ThrowIfNull();
			_movement = movement.ThrowIfNull();
			_rotator = rotator.ThrowIfNull();
			_shooters = shooters.ThrowIfNull();
		}

		public override void Enter()
		{
			if (_movement.IsMoving)
			{
				_movement.StopMoving();
			}

			_currentShooterIndex = 0;
		}

		public override void Update()
		{
			Transform targetPosition = _helicopter.TargetPosition;

			_rotator.RotateTo(targetPosition);

			if (_rotator.IsFacingTarget(targetPosition) == false)
			{
				return;
			}

			if (_currentShooterIndex >= _shooters.Count)
			{
				return;
			}

			if (_shooters[_currentShooterIndex] == null)
			{
				MoveToNextShooter();

				return;
			}

			_shooters[_currentShooterIndex].StartShooting();
		}

		public override void Exit()
		{
			StopAllShooting();
		}

		public void OnCurrentBurstEnded()
		{
			if (_currentShooterIndex < _shooters.Count && _shooters[_currentShooterIndex] != null)
			{
				_shooters[_currentShooterIndex].StopShooting();
			}

			MoveToNextShooter();
		}

		private void MoveToNextShooter()
		{
			_currentShooterIndex++;

			if (_currentShooterIndex >= _shooters.Count)
			{
				_stateMachine.SetState<HelicopterFlyState>();
			}
		}

		private void StopAllShooting()
		{
			foreach (Shooter shooter in _shooters)
			{
				if (shooter != null)
				{
					shooter.StopShooting();
				}
			}
		}
	}
}
