using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Movements;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class HelicopterFlyState : State
	{
		private readonly StateMachine _stateMachine;
		private readonly Movement _movement;
		private readonly Helicopter _helicopter;

		public HelicopterFlyState(
			StateMachine stateMachine,
			Movement movement,
			Helicopter helicopter)
		{
			_stateMachine = stateMachine.ThrowIfNull();
			_movement = movement.ThrowIfNull();
			_helicopter = helicopter.ThrowIfNull();
		}

		public override void Enter()
		{
			_movement.StartMoving();
		}

		public void OnNodeReached()
		{
			if (_helicopter.CanAttack)
			{
				_stateMachine.SetState<HelicopterAttackState>();
			}
		}
	}
}
