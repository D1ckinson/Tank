using System;
using UnityEngine;

namespace Assets.Game.Scripts.Inputs
{
	public interface IInputReader : IDisposable
	{
		event Action<Vector2> Moving;

		void Enable();

		void Disable();
	}
}
