using System;
using Animations;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Movements
{
	public abstract class Movement : MonoBehaviour
	{
		[Header("Base Settings")]
		[SerializeField] private float _stopDistance = 0.5f;
		[SerializeField] private bool _isMovingFromStart = true;
		[SerializeField] private Animator _animator;

		public event Action StartedMoving;
		public event Action StoppedMoving;
		public event Action ArrivedAtTarget;

		[field: SerializeField] public float MoveSpeed { get; private set; } = 3f;

		public bool IsMoving { get; private set; }
		public Vector3 MoveDirection { get; private set; }
		public bool HasArrived { get; private set; }
		public float SqrStopDistance { get; private set; }

		private void Start()
		{
			SqrStopDistance = _stopDistance.Sqr();

			OnStart();

			if (_isMovingFromStart)
			{
				StartMoving();
			}
		}

		public void StartMoving()
		{
			if (IsMoving)
			{
				return;
			}

			IsMoving = true;
			HasArrived = false;
			StartedMoving?.Invoke();
			StartMoveAnimation();
		}

		public void StopMoving()
		{
			if (IsMoving == false)
			{
				return;
			}

			IsMoving = false;
			StoppedMoving?.Invoke();
			StopMoveAnimation();
		}

		protected void StartMoveAnimation()
		{
			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsWalked.ToString(), true);
			}
		}

		protected void StopMoveAnimation()
		{
			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsWalked.ToString(), false);
			}
		}

		protected void OnArrived()
		{
			HasArrived = true;
			ArrivedAtTarget?.Invoke();

			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsWalked.ToString(), false);
			}
		}

		protected void SetMoveDirection(Vector3 direction)
		{
			MoveDirection = direction;
		}

		protected void SetHasArrived(bool hasArrived)
		{
			HasArrived = hasArrived;

			if (_animator != null)
			{
				_animator.SetBool(AnimatorParam.IsWalked.ToString(), HasArrived);
			}
		}

		protected virtual void OnStart()
		{
		}
	}
}
