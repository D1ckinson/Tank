using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class MachineGunnerBase : Enemy
	{
		[SerializeField] private Rotator _rotator;
		[SerializeField] private Shooter _shooter;

		[field: SerializeField] public Animator Animator { get; private set; }

		private void Awake()
		{
			OnAwake();
		}

		private void Start()
		{
			Health.Died += OnDied;
		}

		private void Update()
		{
			if (_shooter.IsShooting == false)
			{
				OnIdle();
			}
		}

		private void OnDestroy()
		{
			Health.Died -= OnDied;
		}

		public sealed override void StopShoot()
		{
			_shooter.StopShooting();
		}

		protected void TakeDamage(float damage)
		{
			Health.TakeDamage(damage, default);
		}

		protected override void OnTankFire()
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

		private void OnDied(Health _)
		{
			if (Animator != null)
			{
				Animator.enabled = false;
			}

			_shooter.StopShooting();
		}
	}
}
