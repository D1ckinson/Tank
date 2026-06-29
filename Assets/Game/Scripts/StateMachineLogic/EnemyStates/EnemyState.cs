using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public abstract class EnemyState : State
	{
		private readonly StateMachine _stateMachine;

		protected EnemyState(StateMachine stateMachine)
		{
			_stateMachine = stateMachine.ThrowIfNull();
		}

		protected void SetState<T>()
			where T : EnemyState
		{
			_stateMachine.SetState<T>();
		}

		protected bool TrySetState<T>()
			where T : EnemyState
		{
			return _stateMachine.TrySetState<T>();
		}

		protected void OnHealthChange(float current, float _)
		{
			if (current <= 0f)
			{
				SetState<DeathState>();
			}
		}
	}
}