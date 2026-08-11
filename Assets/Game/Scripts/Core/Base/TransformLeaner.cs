using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class TransformLeaner : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _maxLeanAngle = 25f;
		[SerializeField][Min(0.1f)] private float _leanSensitivity = 5f;
		[SerializeField][Min(0.1f)] private float _leanResetSpeed = 4f;

		private float _lastYaw;
		private float _currentRoll;

		public void ResetLean(float currentYaw)
		{
			_lastYaw = currentYaw;
			_currentRoll = 0f;
		}

		public Quaternion GetLeanedRotation(Quaternion rotation, float deltaTime)
		{
			float currentYaw = rotation.eulerAngles.y;
			float yawDelta = Mathf.DeltaAngle(_lastYaw, currentYaw);

			_lastYaw = currentYaw;

			if (Mathf.Abs(yawDelta) > Constants.Epsilon)
			{
				float targetRoll = -yawDelta * _leanSensitivity;
				targetRoll = Mathf.Clamp(targetRoll, -_maxLeanAngle, _maxLeanAngle);
				_currentRoll = Mathf.Lerp(_currentRoll, targetRoll, deltaTime * _leanSensitivity);
			}
			else
			{
				_currentRoll = Mathf.Lerp(_currentRoll, 0f, deltaTime * _leanResetSpeed);
			}

			Vector3 baseEuler = rotation.eulerAngles;

			return Quaternion.Euler(baseEuler.x, baseEuler.y, _currentRoll);
		}
	}
}
