using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Movements;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.EnemyStates;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Helicopter : Enemy
	{
		[SerializeField] private HelicopterMovement _movement;
		[SerializeField] private Shooter[] _shooters;
		[SerializeField] private Propeller[] _propellers;
		[SerializeField] private Rotator _rotator;

		private StateMachine _stateMachine;
		private HelicopterFlyState _flyState;
		private HelicopterAttackState _attackState;
		private List<Shooter> _aliveShooters;
		private bool _tankFired;

		public bool CanAttack => _tankFired;

		public Transform TargetPosition => TankPosition;

		private void Awake()
		{
			Destroyed += Cleanup;
		}

		private void Start()
		{
			Health.Died += OnDeath;
			_movement.StoppedAtNode += OnStoppedAtNode;

			_aliveShooters = _shooters.ToList();
			_aliveShooters.ForEach(shooter => shooter.BurstEnded += OnBurstEnd);

			_stateMachine = new StateMachine();
			_flyState = new HelicopterFlyState(_stateMachine, _movement, this);
			_attackState = new HelicopterAttackState(_stateMachine, this, _movement, _rotator, _aliveShooters);

			_stateMachine
				.Add(_flyState)
				.Add(_attackState)
				.Add(new HelicopterDeadState(_propellers));

			_stateMachine.SetState<HelicopterFlyState>();
		}

		private void Update()
		{
			_stateMachine.Update();
		}

		public override void StopShoot()
		{
			_tankFired = false;
			_stateMachine.SetState<HelicopterFlyState>();
		}

		protected override void OnTankFire()
		{
			_tankFired = true;
			_aliveShooters.ForEach(shooter => shooter.SetTarget(TankPosition));
		}

		private void OnDeath(Health _)
		{
			_stateMachine.SetState<HelicopterDeadState>();
		}

		private void OnStoppedAtNode()
		{
			_flyState.OnNodeReached();
		}

		private void OnBurstEnd(Shooter _)
		{
			_attackState.OnCurrentBurstEnded();
		}

		private void Cleanup()
		{
			Destroyed -= Cleanup;
			_movement.StoppedAtNode -= OnStoppedAtNode;

			foreach (Shooter shooter in _aliveShooters)
			{
				if (shooter != null)
				{
					shooter.BurstEnded -= OnBurstEnd;
				}
			}

			_stateMachine?.Dispose();
		}
	}
}
