using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class NewEnemy : MonoBehaviour, IDamageable
	{
		public const float DelayRandomValue = 0.1f;

		private Tank _tank;

		public Transform TankPosition => _tank == null ? transform : _tank.transform;

		private void OnDestroy()
		{
			if (_tank != null)
			{
				_tank.Fired -= OnTankFire;
			}

			OnDestroyAction();
		}

		public void Init(Tank tank)
		{
			_tank = tank.ThrowIfNull();
			_tank.Fired += OnTankFire;
		}

		public abstract void TakeDamage(float damage);

		protected abstract void OnTankFire();

		protected virtual void OnDestroyAction()
		{
		}
	}
}
