using System;
using Assets.Game.Scripts.Tanks;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class DroneOperator : MonoBehaviour, IPlayer
	{
		[field: SerializeField] public Transform GlassesPoint { get; private set; }
		[field: SerializeField] public Transform ControllerPoint { get; private set; }
		[field: SerializeField] public Animator Animator { get; private set; }

		public Transform Position => transform;

		public event Action Fired;
		public event Action Revived;

		public void LaunchDrone()
		{
			Fired?.Invoke();
		}

		public void Revive()
		{
			Revived?.Invoke();
		}
	}
}