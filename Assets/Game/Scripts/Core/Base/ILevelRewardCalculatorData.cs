namespace Assets.Game.Scripts.Core.Base
{
	public interface ILevelRewardCalculatorData
	{
		float MoneyPerEnemy { get; }

		float MultiplierForLevel { get; }

		int GameLevel { get; }
	}
}
