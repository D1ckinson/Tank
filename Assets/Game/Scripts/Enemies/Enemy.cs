using System;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public abstract class Enemy : MonoBehaviour
	{
		public const float DelayRandomValue = 0.1f;

		private IPlayer _player;

		[field: SerializeField] public MaterialReplacer[] MaterialReplacers { get; private set; }

		public Transform TankPosition => _player == null ? transform : _player.Position;

		public event Action<Enemy> Died;

		protected event Action Destroyed;

		private void OnDestroy()
		{
			if (_player != null)
			{
				_player.Fired -= OnTankFire;
				_player.Revived -= OnTankFire;
			}

			Destroyed?.Invoke();

			Destroyed = null;
			Died = null;
		}

		public void Init(IPlayer player)
		{
			_player = player.ThrowIfNull();

			_player.Fired += OnTankFire;
			_player.Revived += OnTankFire;
		}

		public abstract void StopShooting();

		protected void CallDied()
		{
			Died?.Invoke(this);
		}

		protected abstract void OnTankFire();
	}
}
