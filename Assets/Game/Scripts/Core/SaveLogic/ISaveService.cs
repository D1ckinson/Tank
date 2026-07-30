using Assets.Game.Scripts.MergeLogic;

namespace Assets.Game.Scripts.Core.SaveLogic
{
	public interface ISaveService
	{
		int Money { get; }
		int GameLevel { get; }
		int TankLevel { get; }
		int SkinIndex { get; }
		int DecalIndex { get; }
		int PaintIndex { get; }
		int MaxTankLevel { get; }
		int BoughtTanksCount { get; }
		int[] MergeGridLevels { get; }
		bool[] SkinLocks { get; }
		bool[] DecalLocks { get; }
		bool[] PaintLocks { get; }

		void CompleteGameLevel();
		void IncreaseBoughtTanksCount();
		void AddMoney(int amount);
		void UnlockSkin(int index);
		void SpendMoney(int amount);
		void UnlockDecal(int index);
		void UnlockPaint(int index);
		void SaveTankLevel(int level);
		void SaveSkinIndex(int index);
		void SaveDecalIndex(int index);
		void SavePaintIndex(int index);
		void SaveField(TankPanel[] tankPanels);
	}
}
