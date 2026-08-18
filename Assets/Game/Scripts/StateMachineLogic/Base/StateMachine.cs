using System;
using System.Collections.Generic;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
	public class StateMachine : IDisposable
	{
		private readonly Dictionary<Type, State> _states = new();
		private readonly List<IDisposable> _disposables = new();

		private State _current;

		public StateMachine Add(State state)
		{
			state.ThrowIfNull();

			if (_states.TryAdd(state.GetType(), state)
				&& state is IDisposable disposable)
			{
				_disposables.Add(disposable);
			}

			return this;
		}

		public void SetState<T>(bool isForce = false)
			where T : State
		{
			State state = _states[typeof(T)];

			if (_current == state && isForce == false)
			{
				return;
			}

			_current?.Exit();
			_current = state;
			_current.Enter();
		}

		public bool TrySetState<T>()
			where T : State
		{
			if (_states.ContainsKey(typeof(T)))
			{
				SetState<T>();

				return true;
			}

			return false;
		}

		public void Update()
		{
			_current?.Update();
		}

		public void Dispose()
		{
			_disposables.ForEach(disposable => disposable.Dispose());
		}
	}
}
