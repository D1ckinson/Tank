using System;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class Enemy : MonoBehaviour, IDamageable
	{
		public const float DelayRandomValue = 0.1f;

		private Tank _tank;

		public Transform TankPosition => _tank == null ? transform : _tank.transform;

		public event Action<Enemy> Died;

		protected event Action Destroyed;

		private void OnDestroy()
		{
			if (_tank != null)
			{
				_tank.Fired -= OnTankFire;
				_tank.Revived -= OnTankFire;
			}

			Destroyed?.Invoke();

			Destroyed = null;
			Died = null;
		}

		public void Init(Tank tank)
		{
			_tank = tank.ThrowIfNull();

			_tank.Fired += OnTankFire;
			_tank.Revived += OnTankFire;
		}

		public abstract void TakeDamage(float damage);

		public abstract void StopShooting();

		protected void CallDied()
		{
			Died?.Invoke(this);
		}

		protected abstract void OnTankFire();
	}
}
