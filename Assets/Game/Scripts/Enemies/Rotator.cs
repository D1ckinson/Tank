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

		public void RotateTo(Transform target)
		{
			if (target == _target)
			{
				return;
			}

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
			Vector3 directionToTarget = (target.position - transform.position).normalized;
			directionToTarget.y = 0;

			return directionToTarget.sqrMagnitude < 0.001f
				? transform.rotation
				: Quaternion.LookRotation(directionToTarget);
		}
	}
}