using System;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public interface IPlayer
	{
		public event Action Fired;
		public event Action Revived;

		public Transform Position { get; }
	}
}
