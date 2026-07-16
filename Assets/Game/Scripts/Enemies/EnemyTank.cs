using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class EnemyTank : Enemy
	{
		[SerializeField] private Shooter _shooter;
		[SerializeField] private Rotator _barrelRotator;
		[SerializeField] private Health _health;
		[SerializeField] private PathMovement _movement;

		private void Start()
		{
			_health.Died += OnDie;
		}

		public override void StopShooting()
		{
			_shooter.StopShooting();
		}

		protected override void OnTankFire()
		{
			_shooter.SetTarget(TankPosition);
			_shooter.StartShooting();

			_movement.StopMoving();
		}

		private void OnDie()
		{
			_shooter.StopShooting();
			_movement.StopMoving();
			CallDied();
		}
	}
}