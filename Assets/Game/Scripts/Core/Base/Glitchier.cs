using Assets.Scripts.Tools.Base;
using Kino;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class Glitchier : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _minSafeDistance = 10f;
		[SerializeField][Min(0.1f)] private float _maxGlitchDistance = 100f;
		[SerializeField] private AnimationCurve _glitchCurve = AnimationCurve.Linear(0, 0, 1, 1);

		[SerializeField][Range(0.1f, 1f)] private float _maxScanLineJitter = 1f;
		[SerializeField][Range(0.1f, 1f)] private float _maxColorDrift = 0.8f;
		[SerializeField][Range(0.1f, 1f)] private float _maxHorizontalShake = 0.2f;
		[SerializeField][Range(0.1f, 1f)] private float _maxDigitalIntensity = 0.2f;

		[SerializeField] private Transform _postProcessing;
		[SerializeField] private AnalogGlitch _analogGlitch;
		[SerializeField] private DigitalGlitch _digitalGlitch;

		private Transform _drone;
		private Transform _controlPoint;

		private void OnEnable()
		{
			_postProcessing.Enable();
		}

		private void OnDisable()
		{
			_postProcessing.Disable();
			ApplyGlitch(0f);
		}

		private void Update()
		{
			if (_drone == null || _controlPoint == null)
			{
				return;
			}

			float distance = _drone.DistanceTo(_controlPoint);
			float rawValue = Mathf.InverseLerp(_minSafeDistance, _maxGlitchDistance, distance);
			float value = _glitchCurve.Evaluate(rawValue);

			ApplyGlitch(value);
		}

		public void SetObjects(Transform drone, Transform controlPoint)
		{
			_drone = drone.ThrowIfNull();
			_controlPoint = controlPoint.ThrowIfNull();
		}

		private void ApplyGlitch(float value)
		{
			_analogGlitch.scanLineJitter = value * _maxScanLineJitter;
			_analogGlitch.colorDrift = value * _maxColorDrift;
			_analogGlitch.horizontalShake = value * _maxHorizontalShake;
			_digitalGlitch.intensity = value * _maxDigitalIntensity;
		}
	}
}
