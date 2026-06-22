using System;
using UnityEngine;

namespace Assets.Game.Scripts.Inputs
{
	public interface IInputReader : IDisposable
	{
		public event Action<Vector2> Move;
	}
}
