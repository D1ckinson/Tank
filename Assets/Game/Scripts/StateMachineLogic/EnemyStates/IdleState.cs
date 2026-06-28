using System;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class IdleState : EnemyState, IDisposable
	{
		private readonly Tank _tank;
		private readonly bool _isMoving;

		public IdleState(StateMachine stateMachine, bool isMoving, Tank tank)
			: base(stateMachine)
		{
			_tank = tank.ThrowIfNull();
			_isMoving = isMoving;
		}

		public override void Enter()
		{
			_tank.Fired += OnTankFire;
		}

		public override void Exit()
		{
			Unsubscribe();
		}

		public void Dispose()
		{
			Unsubscribe();
		}

		private void OnTankFire()
		{
			if (_isMoving)
			{
				SetState<MoveState>();
			}
			else
			{
				SetState<AttackState>();
			}
		}

		private void Unsubscribe()
		{
			if (_tank != null)
			{
				_tank.Fired -= OnTankFire;
			}
		}
	}
}
