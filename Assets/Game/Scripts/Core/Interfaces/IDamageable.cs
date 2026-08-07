using UnityEngine;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IDamageable
	{
		void TakeDamage(float damage, Vector3 damageSourcePosition);
	}
}
