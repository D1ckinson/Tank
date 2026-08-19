using System.Collections.Generic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class SubmarineAttackState : State
	{
		private readonly StateMachine _stateMachine;
		private readonly Submarine _submarine;
		private readonly List<Shooter> _shooters;

		private int _currentShooterIndex;

		public SubmarineAttackState(
			StateMachine stateMachine,
			Submarine submarine,
			List<Shooter> aliveShooters)
		{
			_stateMachine = stateMachine.ThrowIfNull();
			_submarine = submarine.ThrowIfNull();
			_shooters = aliveShooters.ThrowIfNullOrEmpty();
		}

		public override void Enter()
		{
			foreach (Shooter shooter in _shooters)
			{
				if (shooter != null)
				{
					shooter.BurstEnded += OnBurstEnd;
				}
			}

			RemoveDeadShooters();

			if (CheckShootersCount())
			{
				return;
			}

			_currentShooterIndex = 0;
			StartNextShooter();
		}

		public override void Update()
		{
			if (_shooters.Count > 0 && _shooters[_currentShooterIndex] == null)
			{
				HandleShooterDeath();
			}
		}

		public override void Exit()
		{
			StopAllShooting();
		}

		private void OnBurstEnd(Shooter _)
		{
			RemoveDeadShooters();

			if (CheckShootersCount())
			{
				return;
			}

			_currentShooterIndex++;

			if (_currentShooterIndex >= _shooters.Count)
			{
				_currentShooterIndex = 0;
			}

			StartNextShooter();
		}

		private void StartNextShooter()
		{
			_shooters[_currentShooterIndex].StartShooting();
		}

		private void HandleShooterDeath()
		{
			RemoveDeadShooters();

			if (CheckShootersCount())
			{
				return;
			}

			if (_currentShooterIndex >= _shooters.Count)
			{
				_currentShooterIndex = 0;
			}

			StartNextShooter();
		}

		private void StopAllShooting()
		{
			foreach (Shooter shooter in _shooters)
			{
				if (shooter != null)
				{
					shooter.StopShooting();
					shooter.BurstEnded -= OnBurstEnd;
				}
			}
		}

		private void RemoveDeadShooters()
		{
			for (int i = _shooters.Count - 1; i >= 0; i--)
			{
				if (_shooters[i] == null)
				{
					_shooters.RemoveAt(i);
				}
			}
		}

		private bool CheckShootersCount()
		{
			if (_shooters.Count != 0)
			{
				return false;
			}

			_stateMachine.SetState<SubmarineDeadState>();
			_submarine.ApplyFatalDamage();

			return true;
		}
	}
}
