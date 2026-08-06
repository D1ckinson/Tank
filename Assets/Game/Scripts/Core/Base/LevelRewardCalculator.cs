using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Core.Base
{
	public class LevelRewardCalculator
	{
		private readonly ILevelRewardCalculatorData _data;

		public LevelRewardCalculator(ILevelRewardCalculatorData data)
		{
			_data = data.ThrowIfNull();
		}

		public int Calculate(int killCount)
		{
			killCount.ThrowIfNegative();

			float levelMultiplier = 1 + (_data.GameLevel * _data.MultiplierForLevel);

			return (int)(killCount * _data.MoneyPerEnemy * levelMultiplier);
		}
	}
}
