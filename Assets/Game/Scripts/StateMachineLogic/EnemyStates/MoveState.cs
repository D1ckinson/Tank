using System;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.EnemyStates
{
	[Preserve]
	public class MoveState : EnemyState, IDisposable
	{
		private readonly Transform[] _movePath;
		private readonly float _moveSpeed;
		private readonly float _sqrStopDistance;
		private readonly Enemy _enemy;

		private int _pointIndex = -1;
		private Transform _movePoint;
		private Vector3 _moveDirection;

		public MoveState(
			StateMachine stateMachine,
			Enemy enemy,
			Transform[] movePath,
			float moveSpeed,
			float stopDistance = 1f)
			: base(stateMachine)
		{
			_enemy = enemy.ThrowIfNull();
			_movePath = movePath.ThrowIfNullOrEmpty();
			_moveSpeed = moveSpeed.ThrowIfNegative();
			_sqrStopDistance = stopDistance.ThrowIfNegative().Sqr();
		}

		public override void Enter()
		{
			if (_movePath.Length == 1 && _movePath[0] == _movePoint)
			{
				SetState<AttackState>();

				return;
			}

			_enemy.HealthChanged += OnHealthChange;
			_pointIndex += 1;
			_movePoint = _movePath.GetCyclic(_pointIndex);
			_moveDirection = (_movePoint.position - _enemy.transform.position).normalized;
		}

		public override void Update()
		{
			_enemy.transform.position += _moveSpeed * Time.deltaTime * _moveDirection;
			_enemy.Rotator.RotateTo(_movePoint);

			if (_enemy.transform.SqrDistanceTo(_movePoint) <= _sqrStopDistance)
			{
				SetState<AttackState>();
			}
		}

		public override void Exit()
		{
			_enemy.HealthChanged -= OnHealthChange;
		}

		public void Dispose()
		{
			_enemy.HealthChanged += OnHealthChange;
		}
	}
}
