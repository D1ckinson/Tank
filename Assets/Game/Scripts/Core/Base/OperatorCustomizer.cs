using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class OperatorCustomizer
	{
		private readonly GameData _gameData;
		private readonly Transform _operatorPoint;

		private Transform _operator;

		public OperatorCustomizer(GameData gameData, Transform operatorPoint)
		{
			_gameData = gameData.ThrowIfNull();
			_operatorPoint = operatorPoint.ThrowIfNull();
		}

		public void Spawn()
		{
			if (_operator != null)
			{
				_operator.DestroyGameObject();
			}

			int skinIndex = _gameData.SaveService.SkinIndex;
			_operator = _gameData.GameConfig
				.Operators[skinIndex]
				.Instantiate(_operatorPoint)
				.transform;
		}

		public void PlayAnimation()
		{
			if (_operator != null)
			{
				_gameData.JuicyAnimator.Play(_operator);
			}
		}
	}
}
