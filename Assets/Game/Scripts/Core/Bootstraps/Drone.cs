using System;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class Drone : MonoBehaviour
	{
		private Camera _camera;

		public event Action Exploded;

		[field: SerializeField] public Transform CameraPosition { get; private set; }

		public bool IsFlying { get; private set; }

		private void Start()
		{
			_camera = Camera.main;
		}

		private void Update()
		{
			if (IsFlying == false)
			{
				transform.rotation = _camera.transform.rotation;
			}
		}

		public void Fly()
		{
			IsFlying = true;
		}
	}
}
