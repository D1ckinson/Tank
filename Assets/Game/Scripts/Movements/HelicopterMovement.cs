using System;
using SplineMesh;
using UnityEngine;

namespace Assets.Game.Scripts.Movements
{
	public class HelicopterMovement : SplineMovement
	{
		[Header("Helicopter Specific")]
		[SerializeField] private float _rotationSpeed = 180f;

		public event Action StoppedAtNode;

		private void OnDestroy()
		{
			StoppedAtNode = null;
		}

		protected override void ApplySplinePosition()
		{
			CurveSample sample = Spline.GetSample(SplineRate);
			Vector3 worldPosition = Spline.transform.TransformPoint(sample.location);
			transform.position = worldPosition;

			Vector3 worldTangent = Spline.transform.TransformDirection(sample.tangent);

			if (worldTangent == Vector3.zero)
			{
				return;
			}

			Quaternion targetRotation = Quaternion.LookRotation(worldTangent);

			transform.rotation = Quaternion.RotateTowards(
				transform.rotation,
				targetRotation,
				_rotationSpeed * Time.deltaTime
			);
		}

		protected override void OnStoppedAtNode()
		{
			StoppedAtNode?.Invoke();
		}
	}
}
