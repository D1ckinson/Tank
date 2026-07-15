using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class CarMachineGunner : MachineGunnerBase
	{
		[SerializeField] private Movement _movement;

		protected override void OnTankFire()
		{
			base.OnTankFire();
			_movement.StartMoving();
		}
	}
}
