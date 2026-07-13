using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class MachineGunnerBase : Enemy
	{
		[SerializeField] private Rotator _rotator;
		[SerializeField] private Shooter _shooter;
		[SerializeField] private Health _health;

		[field: SerializeField] public Animator Animator { get; private set; }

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
			if (_shooter.IsShooting == false)
			{
				OnIdle();
			}
		}

		public sealed override void StopShooting()
		{
			_shooter.StopShooting();
		}

		protected void TakeDamage(float damage)
		{
			_health.TakeDamage(damage);
		}

		protected sealed override void OnTankFire()
		{
			_shooter.SetTarget(TankPosition);
			_shooter.StartShooting();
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
