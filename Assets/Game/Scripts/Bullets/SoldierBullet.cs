using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Bullets
{
	public class SoldierBullet : StraightBullet
	{
		protected override void HitTarget(RaycastHit hit)
		{
			if (hit.collider.gameObject.TryGetComponent(out IDamageable damageable))
			{
				damageable.TakeDamage(Damage, transform.position);
			}
		}
	}
}
