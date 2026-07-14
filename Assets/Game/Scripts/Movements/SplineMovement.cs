using System;
using SplineMesh;
using UnityEngine;

namespace Assets.Game.Scripts.Movements
{
	public abstract class SplineMovement : Movement
	{
		[field: Header("Spline Settings")]
		[field: SerializeField] public Spline Spline { get; private set; }
		[field: SerializeField][field: Min(0f)] public float NodeStopTime { get; private set; } = 1f;

		[field: Header("Speed Control")]
		[field: SerializeField][field: Min(0.1f)] public float MinSpeed { get; private set; } = 1f;
		[field: SerializeField][field: Range(0f, 0.5f)] public float SlowdownRange { get; private set; } = 0.3f;

		public float SplineRate { get; private set; }
		public int NodeLastIndex { get; private set; }
		public float StopTimer { get; private set; }
		public int CurrentNodeIndex { get; private set; }

		protected virtual void Update()
		{
			if (IsMoving == false || Spline == null)
			{
				return;
			}

			float deltaTime = Time.deltaTime;
			int nodeIndex = (int)SplineRate;

			if (nodeIndex != CurrentNodeIndex)
			{
				CurrentNodeIndex = nodeIndex;
				StopTimer = NodeStopTime;

				OnStoppedAtNode();
			}

			if (StopTimer > 0f)
			{
				StopTimer -= deltaTime;

				return;
			}

			float rate = SplineRate - nodeIndex;
			float speed = CalculateSpeed(rate);

			SplineRate += speed * deltaTime;

			if (SplineRate >= NodeLastIndex)
			{
				SplineRate -= NodeLastIndex;
			}

			ApplySplinePosition();
		}

		protected virtual float CalculateSpeed(float rate)
		{
			if (rate < SlowdownRange)
			{
				float t = Mathf.InverseLerp(0f, SlowdownRange, rate);

				return Mathf.Lerp(MinSpeed, MoveSpeed, t);
			}

			if (rate > 1f - SlowdownRange)
			{
				float t = Mathf.InverseLerp(1f - SlowdownRange, 1f, rate);

				return Mathf.Lerp(MoveSpeed, MinSpeed, t);
			}

			return MoveSpeed;
		}

		protected virtual void ApplySplinePosition()
		{
			CurveSample sample = Spline.GetSample(SplineRate);
			Vector3 worldPosition = Spline.transform.TransformPoint(sample.location);

			transform.position = worldPosition;
			Vector3 worldTangent = Spline.transform.TransformDirection(sample.tangent);

			if (worldTangent != Vector3.zero)
			{
				transform.rotation = Quaternion.LookRotation(worldTangent);
			}
		}

		protected virtual void OnStoppedAtNode()
		{
		}

		protected override void OnAwake()
		{
			NodeLastIndex = Spline.nodes.Count - 1;
			ApplySplinePosition();
		}
	}
}
