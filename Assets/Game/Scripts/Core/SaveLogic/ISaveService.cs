using Assets.Game.Scripts.MergeLogic;

namespace Assets.Game.Scripts.Core.SaveLogic
{
	public interface ISaveService
	{
		public int[] MergeGridLevels { get; }
		public int TankLevel { get; }
		public int Money { get; }
		public int BoughtTanksCount { get; }
		public int GameLevel { get; }

		public void IncreaseBoughtTanksCount();

		public void SaveField(TankPanel[] tankPanels);

		public void SaveTankLevel(int level);

		public void SpendMoney(int amount);

		public void AddMoney(int amount);

		public void CompleteGameLevel();
	}
}
