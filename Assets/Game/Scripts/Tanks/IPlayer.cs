using System;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public interface IPlayer
	{
		event Action Fired;
		
		event Action Revived;

		Transform Position { get; }
	}
}
