using System.Linq;
using Assets.Game.Scripts.Movements;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.EnemyStates;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Submarine : Enemy
	{
		[SerializeField] private SplineMovement _movement;
		[SerializeField] private Shooter[] _shooters;

		private StateMachine _stateMachine;
		private SubmarineAttackState _attackState;

		private void Awake()
		{
			Destroyed += Cleanup;
		}

		private void Start()
		{
			Health.Died += OnDeath;
			_movement.StartMoving();

			_stateMachine = new StateMachine();
			_attackState = new SubmarineAttackState(_stateMachine, this, _shooters.ToList());

			_stateMachine
				.Add(_attackState)
				.Add(new SubmarinePatrolState())
				.Add(new SubmarineDeadState(_movement));

			_stateMachine.SetState<SubmarinePatrolState>();
		}

		private void Update()
		{
			_stateMachine.Update();
		}

		public override void StopShoot()
		{
			_stateMachine.SetState<SubmarinePatrolState>();
		}

		public void ApplyFatalDamage()
		{
			Health.TakeDamage(float.MaxValue, default);
		}

		protected override void OnTankFire()
		{
			_shooters.ForEach(shooter => shooter.SetTarget(TankPosition));
			_stateMachine.SetState<SubmarineAttackState>();
		}

		private void OnDeath(Health _)
		{
			_stateMachine.SetState<SubmarineDeadState>();
		}

		private void Cleanup()
		{
			Destroyed -= Cleanup;
			_stateMachine?.Dispose();
		}
	}
}
