using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class EnemyTank : Enemy
	{
		[SerializeField] private Shooter _shooter;
		[SerializeField] private Rotator _barrelRotator;
		[SerializeField] private PathMovement _movement;

		private void Start()
		{
			Health.Died += OnDie;
		}

		private void OnDestroy()
		{
			if (Health != null)
			{
				Health.Died -= OnDie;
			}
		}

		public override void StopShoot()
		{
			_shooter.StopShooting();
		}

		protected override void OnTankFire()
		{
			_shooter.SetTarget(TankPosition);
			_shooter.StartShooting();
		}

		private void OnDie(Health _)
		{
			_shooter.StopShooting();
			_movement.StopMoving();
		}
	}
}