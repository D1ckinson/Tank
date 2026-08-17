using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class TankBullet : StraightBullet
	{
		protected override void HitTarget(RaycastHit _)
		{
			Explode();
		}
	}
}
