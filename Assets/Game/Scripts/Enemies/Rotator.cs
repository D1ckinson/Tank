using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Rotator : MonoBehaviour
	{
		[SerializeField] private float _rotationSpeed = 180f;
		[SerializeField] private float _angleThreshold = 5f;

		private Transform _target;
		private bool _isRotating;
		private Vector3 _forwardDirection = Vector3.forward;

		public void RotateTo(Transform target)
		{
			_target = target;
			_forwardDirection = Vector3.forward;
			_isRotating = true;
		}

		public void RotateTo(Transform target, Vector3 forwardDirection)
		{
			_target = target;
			_forwardDirection = forwardDirection.normalized;
			_isRotating = true;
		}

		private void Update()
		{
			if (_isRotating == false || _target == null)
			{
				return;
			}

			Quaternion targetRotation = GetTargetRotation(_target);
			float angle = Quaternion.Angle(transform.rotation, targetRotation);

			if (angle < 0.1f)
			{
				transform.rotation = targetRotation;
				_isRotating = false;

				return;
			}

			transform.rotation = Quaternion.RotateTowards(
				transform.rotation,
				targetRotation,
				_rotationSpeed * Time.deltaTime);
		}

		public bool IsFacingTarget(Transform target)
		{
			target.ThrowIfNull();

			Quaternion targetRotation = GetTargetRotation(target);
			float angle = Quaternion.Angle(transform.rotation, targetRotation);

			return angle <= _angleThreshold;
		}

		public bool IsFacingTarget(Transform target, Vector3 forwardDirection)
		{
			target.ThrowIfNull();

			Quaternion targetRotation = GetTargetRotation(target, forwardDirection);
			float angle = Quaternion.Angle(transform.rotation, targetRotation);

			return angle <= _angleThreshold;
		}

		private Quaternion GetTargetRotation(Transform target)
		{
			Vector3 directionToTarget = (target.position - transform.position).normalized;
			directionToTarget.y = 0;

			if (directionToTarget.sqrMagnitude < 0.001f)
			{
				return transform.rotation;
			}

			Quaternion fromToRotation = Quaternion.FromToRotation(_forwardDirection, directionToTarget);
			Quaternion targetRotation = fromToRotation * transform.rotation;

			Vector3 euler = targetRotation.eulerAngles;
			euler.x = 0;
			euler.z = 0;

			return Quaternion.Euler(euler);
		}

		private Quaternion GetTargetRotation(Transform target, Vector3 forwardDirection)
		{
			Vector3 directionToTarget = (target.position - transform.position).normalized;
			directionToTarget.y = 0;

			if (directionToTarget.sqrMagnitude < 0.001f)
			{
				return transform.rotation;
			}

			Quaternion fromToRotation = Quaternion.FromToRotation(forwardDirection.normalized, directionToTarget);
			Quaternion targetRotation = fromToRotation * transform.rotation;

			Vector3 euler = targetRotation.eulerAngles;
			euler.x = 0;
			euler.z = 0;

			return Quaternion.Euler(euler);
		}
	}
}
