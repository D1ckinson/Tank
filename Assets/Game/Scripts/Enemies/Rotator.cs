using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Rotator : MonoBehaviour
	{
		[SerializeField] private float _rotationSpeed = 180f;
		[SerializeField] private float _angleThreshold = 5f;
		[SerializeField] private Transform _forward;

		private Transform _target;
		private bool _isRotating;

		public void RotateTo(Transform target)
		{
			_target = target;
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

		private Quaternion GetTargetRotation(Transform target)
		{
			Vector3 directionToTarget = (target.position - transform.position);

			directionToTarget.y = 0;
			directionToTarget.Normalize();

			if (directionToTarget.sqrMagnitude < 0.001f)
			{
				return transform.rotation;
			}

			Quaternion lookRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);

			if (_forward != null)
			{
				Vector3 localForwardDirection = _forward.localPosition;

				localForwardDirection.y = 0;
				localForwardDirection.Normalize();

				Quaternion offsetRotation = Quaternion.FromToRotation(localForwardDirection, Vector3.forward);
				lookRotation *= offsetRotation;
			}

			Vector3 euler = lookRotation.eulerAngles;
			euler.x = 0;
			euler.z = 0;

			return Quaternion.Euler(euler);
		}
	}
}
