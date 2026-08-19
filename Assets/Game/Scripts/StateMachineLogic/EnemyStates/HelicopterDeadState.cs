using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class HelicopterDeadState : State
	{
		private readonly Propeller[] _propellers;

		public HelicopterDeadState(Propeller[] propellers)
		{
			_propellers = propellers.ThrowIfNullOrEmpty();
		}

		public override void Enter()
		{
			foreach (Propeller propeller in _propellers)
			{
				if (propeller != null)
				{
					propeller.Disable();
				}
			}
		}
	}
}
