using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class MachineGunnerBase : Enemy
	{
		[SerializeField] private Rotator _rotator;
		[SerializeField] private Shooter _shooter;
		[SerializeField] private Health _health;

		[field: SerializeField] public Animator Animator { get; private set; }

		private bool _isShooting;

		private void Awake()
		{
			OnAwake();
		}

		private void Start()
		{
			_health.Died += OnDied;
		}

		private void Update()
		{
			if (_isShooting == false)
			{
				OnIdle();

				return;
			}

			_rotator.RotateTo(TankPosition);

			if (_rotator.IsFacingTarget(TankPosition))
			{
				_shooter.StartShooting();
			}
			else
			{
				_shooter.StopShooting();
			}
		}

		public sealed override void StopShooting()
		{
			_shooter.StopShooting();
			_isShooting = false;
		}

		protected void TakeDamage(float damage)
		{
			_health.TakeDamage(damage);
		}

		protected sealed override void OnTankFire()
		{
			_shooter.SetTarget(TankPosition);
			_isShooting = true;
		}

		protected virtual void OnAwake()
		{
		}

		protected virtual void OnIdle()
		{
		}

		private void OnDied()
		{
			Animator.enabled = false;
			_shooter.StopShooting();
			CallDied();
		}
	}
}
