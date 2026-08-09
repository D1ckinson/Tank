using System;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class Health : MonoBehaviour, IDamageable
	{
		[SerializeField] private Bar _bar;
		[SerializeField] private Transform _destroyObject;
		[SerializeField] private DeathReactor _deathReactor;

		[SerializeField][Min(1f)] private float _maxHealth = 1f;
		[SerializeField][Min(0.1f)] private float _deathDelay = 1f;

		private float _currentHealth;

		public event Action<Health> Died;

		private void Awake()
		{
			_currentHealth = _maxHealth;

			if (_bar != null)
			{
				_bar.FillBar(_currentHealth, _maxHealth);
			}
		}

		private void OnDestroy()
		{
			Died = null;
		}

		public void TakeDamage(float damage, Vector3 _)
		{
			damage.ThrowIfNegative();

			_currentHealth = (_currentHealth - damage).ClampMin(0f);

			if (_bar != null)
			{
				_bar.FillBar(_currentHealth, _maxHealth);
			}

			if (_currentHealth > 0f)
			{
				return;
			}

			Died?.Invoke(this);

			if (_deathReactor != null)
			{
				_deathReactor.React();
			}

			GameObject destroyObject = _destroyObject == null 
				? gameObject 
				: _destroyObject.gameObject;

			Destroy(destroyObject, _deathDelay);
		}
	}
}