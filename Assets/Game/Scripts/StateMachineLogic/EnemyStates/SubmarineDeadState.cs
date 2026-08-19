using Assets.Game.Scripts.Movements;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class SubmarineDeadState : State
	{
		private readonly Movement _movement;

		public SubmarineDeadState(Movement movement)
		{
			_movement = movement.ThrowIfNull();
		}

		public override void Enter()
		{
			_movement.StopMoving();
		}
	}
}
