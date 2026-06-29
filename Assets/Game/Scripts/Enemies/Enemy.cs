using System;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.EnemyStates;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Enemy : MonoBehaviour, IDamageable
	{
		[SerializeField] private Transform _shootPoint;

		private EnemyConfig _config;
		private Tank _tank;
		private StateMachine _stateMachine;
		private Pool<Bullet> _bulletsPool;

		/// <summary>
		/// Occurs when the enemy's health changes.
		/// <para>First parameter (<see cref="float"/>) - Current health value.</para>
		/// <para>Second parameter (<see cref="float"/>) - Maximum health value.</para>
		/// </summary>
		public event Action<float, float> HealthChanged;

		public float Health { get; private set; }

		private void Update()
		{
			_stateMachine?.Update();
		}

		private void OnDestroy()
		{
			HealthChanged = null;
			_stateMachine?.Dispose();
		}

		public void Init(EnemyConfig config, Tank tank, Transform position, StateMachine stateMachine)
		{
			_config = config.ThrowIfNull();
			_tank = tank.ThrowIfNull();
			_stateMachine = stateMachine.ThrowIfNull();

			transform.SetPosition(position.ThrowIfNull());
			_bulletsPool = new(_config.Bullet.Instantiate);

			Health = _config.Health;
			_stateMachine.SetState<IdleState>();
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
			Bullet bullet = _bulletsPool.Get(_shootPoint);
			bullet.Fly(_tank.transform.position);
		}
	}
}
