using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class SubHealth : MonoBehaviour, IDamageable
	{
		[SerializeField] private Health _health;
		[SerializeField] private DeathReactor _deathReactor;

		[SerializeField][Min(0.1f)] private float _value = 1f;
		[SerializeField][Min(0f)] private float _damageMultiplier = 1f;
		[SerializeField][Min(0f)] private float _destroyDelay = 2f;
		[SerializeField] private bool _shouldDestroy;

		private bool IsDead => _value <= 0f;

		public void TakeDamage(float damage, Vector3 _)
		{
			damage.ThrowIfNegative();

			if (IsDead)
			{
				return;
			}

			_value -= damage;
			_value.ClampThisMin(0f);

			_health.TakeDamage(damage * _damageMultiplier, default);

			if (IsDead && _deathReactor != null)
			{
				_deathReactor.React();
			}

			if (_shouldDestroy)
			{
				Destroy(gameObject, _destroyDelay);
			}
		}
	}
}
