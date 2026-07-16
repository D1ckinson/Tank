using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class RewardSpeedometer : UiElement
	{
		[SerializeField] private Transform _arrow;
		[SerializeField] private TMP_Text _rewardText;
		[SerializeField] private float _speed = 100f;
		[SerializeField] private float _minAngle = 0f;
		[SerializeField] private float _maxAngle = -180f;
		[SerializeField] private int[] _multipliers = { 2, 3, 4, 5 };

		private bool _isMoving;
		private int _currentMultiplier;
		private int _money;

		private float _currentAngle;
		private float _direction = -1f;

		private void Update()
		{
			if (_isMoving == false)
			{
				return;
			}

			_currentAngle += _speed * _direction * Time.deltaTime;

			if (_currentAngle <= _maxAngle)
			{
				_currentAngle = _maxAngle;
				_direction = 1f;
			}
			else if (_currentAngle >= _minAngle)
			{
				_currentAngle = _minAngle;
				_direction = -1f;
			}

			_arrow.localRotation = Quaternion.Euler(0, 0, _currentAngle);

			UpdateMultiplier();
			_rewardText.SetText(_money * _currentMultiplier);
		}

		public void Spin(int money)
		{
			_money = money.ThrowIfNegative();
			_currentAngle = _minAngle;

			_direction = -1f;
			_isMoving = true;
		}

		public int Stop()
		{
			_isMoving = false;

			return _money * _currentMultiplier;
		}

		private void UpdateMultiplier()
		{
			float t = Mathf.InverseLerp(_minAngle, _maxAngle, _currentAngle);
			int index = Mathf.FloorToInt(t * _multipliers.Length);

			index.ClampThis(0, _multipliers.GetLastIndex());
			_currentMultiplier = _multipliers[index];
		}
	}
}
