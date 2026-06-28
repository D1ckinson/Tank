namespace Assets.Game.Scripts.StateMachineLogic.Base
{
	public abstract class State
	{
		public abstract void Enter();

		public virtual void Update()
		{
		}

		public virtual void Exit()
		{
		}
	}
}
