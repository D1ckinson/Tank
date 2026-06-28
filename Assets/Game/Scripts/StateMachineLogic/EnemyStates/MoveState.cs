using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	public class MoveState : EnemyState
	{
		private readonly Transform[] _movePath;
		private readonly float _moveSpeed;
		private readonly Transform _enemy;

		private int _pointIndex = -1;
		private Transform _movePoint;
		private Vector3 _moveDirection;

		public MoveState(StateMachine stateMachine, Transform enemy, Transform[] movePath, float moveSpeed)
			: base(stateMachine)
		{
			_enemy = enemy.ThrowIfNull();
			_movePath = movePath.ThrowIfNullOrEmpty();
			_moveSpeed = moveSpeed.ThrowIfNegative();
		}

		public override void Enter()
		{
			if (_movePath.Length == 1 && _movePath[0] == _movePoint)
			{
				SetState<AttackState>();

				return;
			}

			_pointIndex += 1;
			_movePoint = _movePath.GetCyclic(_pointIndex);
			_moveDirection = (_movePoint.position - _enemy.position).normalized;
		}

		public override void Update()
		{
			_enemy.position += _moveSpeed * Time.deltaTime * _moveDirection;

			if (_enemy.position.Approximately(_movePoint.position))
			{
				SetState<AttackState>();
			}
		}
	}
}
