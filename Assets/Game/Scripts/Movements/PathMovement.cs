using Assets.Game.Scripts.Enemies;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Movements
{
	public class PathMovement : Movement
	{
		[Header("Path Settings")]
		[SerializeField] private bool _rotateFullToMove = false;
		[SerializeField] private Transform[] _pathPoints;
		[SerializeField] private Rotator _rotator;
		[SerializeField][Min(0f)] private float _stopDelay = 2f;

		private int _currentIndex = -1;
		private float _stopTimer;
		private Transform _target;

		private void Update()
		{
			if (IsMoving == false ||
				_stopTimer > 0f ||
				_pathPoints == null ||
				_pathPoints.Length == 0)
			{
				_stopTimer -= Time.deltaTime;

				return;
			}

			if (_target == null)
			{
				MoveToNextPoint();

				return;
			}

			if (_rotator != null && _rotateFullToMove)
			{
				_rotator.RotateTo(_target);
			}

			if (transform.SqrDistanceTo(_target) <= SqrStopDistance)
			{
				transform.SetPosition(_target);
				MoveToNextPoint();
				_stopTimer = _stopDelay;
				StopMoveAnimation();

				return;
			}

			if (_rotateFullToMove && _rotator != null && _rotator.IsFacingTarget(_target) == false)
			{
				return;
			}

			transform.position += MoveSpeed * Time.deltaTime * MoveDirection;
			StartMoveAnimation();
		}

		protected override void OnStart()
		{
			if (_pathPoints == null || _pathPoints.Length == 0)
			{
				return;
			}

			MoveToNextPoint();
		}

		private void MoveToNextPoint()
		{
			_currentIndex++;

			if (_currentIndex > _pathPoints.GetLastIndex())
			{
				StopMoving();
				return;
			}

			_target = _pathPoints[_currentIndex];

			Vector3 direction = transform.DirectionTo(_target);
			direction.y = 0;

			SetMoveDirection(direction.normalized);

			if (_rotator != null)
			{
				_rotator.RotateTo(_target);
			}
		}
	}
}
