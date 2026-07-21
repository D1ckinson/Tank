using System;
using SplineMesh;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Movements
{
	public class DroneMovement : SplineMovement
	{
		[Header("Drone Specific")]
		[SerializeField] private float _hoverAmplitude = 0.3f;
		[SerializeField] private float _hoverFrequency = 1.5f;
		[SerializeField] private float _arrivalWobble = 0.2f;
		[SerializeField] private float _wobbleFrequencyX = 2f;
		[SerializeField] private float _wobbleFrequencyY = 3f;
		[SerializeField] private float _wobbleFrequencyZ = 2.3f;

		private float _wobbleOffsetX;
		private float _wobbleOffsetZ;
		private Vector3 _arrivalPosition;

		public event Action StoppedAtNode;

		protected override void Update()
		{
			base.Update();

			if (StopTimer > 0f)
			{
				Wobble();
			}
		}

		private void OnDestroy()
		{
			StoppedAtNode = null;
		}

		protected override void OnStart()
		{
			base.OnStart();

			_wobbleOffsetX = Random.Range(0f, Mathf.PI * 2f);
			_wobbleOffsetZ = Random.Range(0f, Mathf.PI * 2f);
		}

		protected override void ApplySplinePosition()
		{
			if (StopTimer > 0f)
			{
				return;
			}

			CurveSample sample = Spline.GetSample(SplineRate);
			Vector3 worldPosition = Spline.transform.TransformPoint(sample.location);

			worldPosition.y += Mathf.Sin(Time.time * _hoverFrequency + _wobbleOffsetX) * _hoverAmplitude;

			transform.position = worldPosition;
		}

		protected override void OnStoppedAtNode()
		{
			CurveSample sample = Spline.GetSample((int)SplineRate);
			_arrivalPosition = Spline.transform.TransformPoint(sample.location);

			StoppedAtNode?.Invoke();
		}

		private void Wobble()
		{
			float progress = StopTimer / NodeStopTime;

			Vector3 flyPosition = _arrivalPosition;
			flyPosition.y += Mathf.Sin(Time.time * _hoverFrequency + _wobbleOffsetX) * _hoverAmplitude;

			float wobbleStrength = _arrivalWobble * Mathf.SmoothStep(0f, 1f, progress);

			Vector3 idleOffset = new(
				Mathf.Sin(Time.time * _wobbleFrequencyX + _wobbleOffsetX) * wobbleStrength,
				Mathf.Sin(Time.time * _wobbleFrequencyY + _wobbleOffsetX) * wobbleStrength * 0.5f,
				Mathf.Cos(Time.time * _wobbleFrequencyZ + _wobbleOffsetZ) * wobbleStrength
			);

			Vector3 idlePosition = _arrivalPosition + idleOffset;
			transform.position = Vector3.Lerp(flyPosition, idlePosition, progress);
		}
	}
}
