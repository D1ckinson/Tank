namespace Assets.Game.Scripts.Core.SaveLogic
{
	public interface IReadOnlySaveService
	{
		int Money { get; }

		int SkinIndex { get; }

		int GameLevel { get; }

		int TankLevel { get; }

		int DecalIndex { get; }

		int PaintIndex { get; }

		int MaxTankLevel { get; }

		int BoughtTanksCount { get; }

		bool[] SkinLocks { get; }

		bool[] PaintLocks { get; }

		bool[] DecalLocks { get; }

		int[] MergeGridLevels { get; }
	}
}
