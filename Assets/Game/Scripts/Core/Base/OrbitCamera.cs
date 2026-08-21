using System;
using Assets.Game.Scripts.Inputs;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class OrbitCamera : MonoBehaviour
	{
		[SerializeField] private Transform _target;

		[Space]
		[SerializeField][Min(0.1f)] private float _distance = 5.0f;

		[Space]
		[SerializeField][Min(0.1f)] private float _sensitivityX = 3.0f;
		[SerializeField][Min(0.1f)] private float _sensitivityY = 3.0f;

		[Space]
		[SerializeField][Range(0f, -180f)] private float _minHorizontalAngle = -45f;
		[SerializeField][Range(0f, 180f)] private float _maxHorizontalAngle = 45f;
		[SerializeField][Range(0f, -180f)] private float _minVerticalAngle = -45f;
		[SerializeField][Range(0f, 180f)] private float _maxVerticalAngle = 45f;

		[Space]
		[SerializeField][Min(0.1f)] private float _zoomFov = 20f;
		[SerializeField][Min(0.1f)] private float _zoomDuration = 0.5f;

		private float _defaultFov;
		private Camera _camera;
		private Tween _tween;
		private IInputReader _input;

		private float _angleX;
		private float _angleY;
		private bool _hasInput;

		private void Awake()
		{
			if (_target == null)
			{
				_target = transform;

				Debug.LogWarning("Missing _target field");
			}

			Vector3 angles = transform.eulerAngles;

			_angleX = angles.y;
			_angleY = angles.x;
		}

		private void Start()
		{
			_camera = Camera.main;
			_defaultFov = _camera.fieldOfView;

			AdjustCameraViewport();
		}

		private void LateUpdate()
		{
			if (_hasInput == false)
			{
				return;
			}

			Quaternion rotation = Quaternion.Euler(_angleY, _angleX, 0);
			Vector3 direction = new(0, 0, -_distance);

			_camera.SetPosition(_target.position + rotation * direction);
			_camera.transform.LookAt(_target.position);

			_hasInput = false;
		}

		private void OnDestroy()
		{
			if (_input != null)
			{
				_input.Moving -= OnMove;
			}

			_tween?.Kill();
		}

		public void Init(IInputReader input)
		{
			_input = input.ThrowIfNull();

			OnMove(Vector2.zero);
			_input.Moving += OnMove;
		}

		public void ZoomIn()
		{
			_tween?.Kill();
			_tween = _camera.DOFieldOfView(_zoomFov, _zoomDuration);
		}

		public void ZoomOut()
		{
			_tween?.Kill();
			_tween = _camera.DOFieldOfView(_defaultFov, _zoomDuration);
		}

		private void OnMove(Vector2 move)
		{
			_angleX += move.x * _sensitivityX;
			_angleY -= move.y * _sensitivityY;

			_angleX.ClampThis(_minHorizontalAngle, _maxHorizontalAngle);
			_angleY.ClampThis(_minVerticalAngle, _maxVerticalAngle);

			_hasInput = true;
		}

		private void AdjustCameraViewport()
		{
			float targetAspect = 9f / 16f;
			float currentAspect = (float)Screen.width / Screen.height;

			if (currentAspect > targetAspect)
			{
				float normalizedWidth = targetAspect / currentAspect;
				float xOffset = (1f - normalizedWidth) / 2f;

				_camera.rect = new Rect(xOffset, 0f, normalizedWidth, 1f);
			}
			else
			{
				_camera.rect = new Rect(0f, 0f, 1f, 1f);
			}
		}
	}
}
