using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class EnemyTank : Enemy
	{
		[SerializeField] private Shooter _shooter;
		[SerializeField] private Rotator _mainRotator;
		[SerializeField] private Rotator _barrelRotator;
		[SerializeField] private Health _health;

		[SerializeField] private Transform[] _movePoints;
		[SerializeField][Min(0.1f)] private float _moveSpeed = 5f;
		[SerializeField][Min(0.1f)] private float _moveDelay = 5f;
		[SerializeField][Min(0.1f)] private float _stopDistance = 1f;

		private int _movePointIndex;
		private float _nextTimeMove;
		private float _sqrStopDistance;

		private bool _isShooting;
		private bool _isMoving = true;

		private void Awake()
		{
			Destroyed += Cleanup;
			_sqrStopDistance = _stopDistance.Sqr();

			if (_movePoints == null || _movePoints.Length == 0)
			{
				_isMoving = false;
			}
		}

		private void Start()
		{
			_health.Died += OnDie;
		}

		private void Update()
		{
			if (_isMoving)
			{
				Move();

				return;
			}

			if (_isShooting == false)
			{
				return;
			}

			_barrelRotator.RotateTo(TankPosition);

			if (_barrelRotator.IsFacingTarget(TankPosition))
			{
				_shooter.StartShooting();
			}
			else
			{
				_shooter.StopShooting();
			}
		}

		public override void StopShooting()
		{
			_isShooting = false;
		}

		protected override void OnTankFire()
		{
			_shooter.SetTarget(TankPosition);

			_isShooting = true;
			_isMoving = false;
		}

		private void Move()
		{
			if (_nextTimeMove > Time.time)
			{
				return;
			}

			Transform movePoint = _movePoints.GetCyclic(_movePointIndex);

			if (_mainRotator.IsFacingTarget(movePoint) == false)
			{
				_mainRotator.RotateTo(movePoint);

				return;
			}

			if (transform.SqrDistanceTo(movePoint) <= _sqrStopDistance)
			{
				_nextTimeMove = Time.time + _moveDelay;
				_movePointIndex++;

				return;
			}

			transform.position += _moveSpeed * Time.deltaTime * transform.DirectionTo(movePoint).normalized;
		}

		private void Cleanup()
		{
			_health.Died -= OnDie;
			Destroyed -= Cleanup;
		}

		private void OnDie()
		{
			_isShooting = false;
		}
	}
}
