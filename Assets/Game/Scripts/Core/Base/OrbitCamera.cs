using System;
using Assets.Game.Scripts.Inputs;
using Assets.Scripts.Tools.Base;
using UnityEngine;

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

	private Transform _camera;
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
		_camera = Camera.main.transform;
	}

	private void LateUpdate()
	{
		if (_hasInput == false)
		{
			return;
		}

		Quaternion rotation = Quaternion.Euler(_angleY, _angleX, 0);
		Vector3 direction = new(0, 0, -_distance);

		_camera.position = _target.position + (rotation * direction);
		_camera.LookAt(_target.position);

		_hasInput = false;
	}

	private void OnDestroy()
	{
		if (_input != null)
		{
			_input.Move -= OnMove;
		}
	}

	public void Init(IInputReader input)
	{
		_input = input.ThrowIfNull();

		OnMove(Vector2.zero);
		_input.Move += OnMove;
	}

	public void Zoom()
	{

	}

	private void OnMove(Vector2 move)
	{
		_angleX += move.x * _sensitivityX;
		_angleY -= move.y * _sensitivityY;

		_angleX.ClampThis(_minHorizontalAngle, _maxHorizontalAngle);
		_angleY.ClampThis(_minVerticalAngle, _maxVerticalAngle);

		_hasInput = true;
	}
}
