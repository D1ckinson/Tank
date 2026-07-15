using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class MachineGunnerWalking : MachineGunnerBase
	{
		[SerializeField] private RandomMovement _movement;

		protected override void OnTankFire()
		{
			base.OnTankFire();
			_movement.StopMoving();
		}
	}
}
