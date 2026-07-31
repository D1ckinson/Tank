namespace Assets.Game.Scripts.Core.SaveLogic
{
	public interface IReadOnlySaveService
	{
		int BoughtTanksCount { get; }
		int DecalIndex { get; }
		bool[] DecalLocks { get; }
		int GameLevel { get; }
		int MaxTankLevel { get; }
		int[] MergeGridLevels { get; }
		int Money { get; }
		int PaintIndex { get; }
		bool[] PaintLocks { get; }
		int SkinIndex { get; }
		bool[] SkinLocks { get; }
		int TankLevel { get; }
	}
}