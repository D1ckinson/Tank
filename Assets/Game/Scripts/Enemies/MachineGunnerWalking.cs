using Animations;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class MachineGunnerWalking : MachineGunnerBase
	{
		[SerializeField][Min(0.1f)] private float _walkDelay = 1f;
		[SerializeField][Min(0.1f)] private float _walkRadius = 1f;
		[SerializeField][Min(0.1f)] private float _moveSpeed = 1f;

		private float _nextTimeWalk;
		private Vector3 _movePoint;
		private Vector3 _movePointOrigin;

		protected override void OnAwake()
		{
			_movePointOrigin = transform.position;
		}

		protected override void OnIdle()
		{
			SetMovePoint();
			Move();
		}

		private void Move()
		{
			bool hasArrived = transform.position.Approximately(_movePoint);
			_animator.SetBool(AnimatorParam.IsWalked.ToString(), hasArrived == false);

			if (hasArrived)
			{
				return;
			}

			Vector3 directionToTarget = (_movePoint - transform.position).normalized;
			directionToTarget.y = 0;

			Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);

			transform.SetPositionAndRotation(
				Vector3.MoveTowards(
					transform.position,
					_movePoint,
					_moveSpeed * Time.deltaTime),
				targetRotation);
		}

		private void SetMovePoint()
		{
			if (_nextTimeWalk > Time.time)
			{
				return;
			}

			Vector2 randomOffset = Random.insideUnitCircle * _walkRadius;
			_movePoint = new(
				_movePointOrigin.x + randomOffset.x,
				_movePointOrigin.y,
				_movePointOrigin.z + randomOffset.y);

			_nextTimeWalk = Time.time + _walkDelay;
		}
	}
}
