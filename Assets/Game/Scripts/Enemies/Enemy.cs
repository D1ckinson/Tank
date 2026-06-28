using System;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Enemy : MonoBehaviour, IDamageable
	{
		private EnemyConfig _config;
		private Tank _tank;

		/// <summary>
		/// Occurs when the enemy's health changes.
		/// <para>First parameter (<see cref="float"/>) - Current health value.</para>
		/// <para>Second parameter (<see cref="float"/>) - Maximum health value.</para>
		/// </summary>
		public event Action<float, float> HealthChanged;

		public float Health { get; private set; }

		public void Init(EnemyConfig config, Tank tank, Transform position)
		{
			_config = config.ThrowIfNull();
			_tank = tank.ThrowIfNull();
			transform.SetPosition(position.ThrowIfNull());

			Health = _config.Health;
		}

		public void TakeDamage(float damage)
		{
			damage.ThrowIfNegative();
			float result = (Health - damage).ClampMin(0f);

			Health = result;

			HealthChanged?.Invoke(Health, _config.Health);
		}

		public void Shoot()
		{

		}
	}
}
