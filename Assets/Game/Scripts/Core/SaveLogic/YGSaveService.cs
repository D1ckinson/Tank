using System.Linq;
using Assets.Game.Scripts.MergeLogic;
using Assets.Scripts.Tools.Base;
using YG;

namespace Assets.Game.Scripts.Core.SaveLogic
{
	public class YGSaveService : ISaveService
	{
		private readonly SavesYG _saves;

		public YGSaveService()
		{
			_saves = YG2.saves;
			_saves.SkinLocks[0] = true;
		}

		public int Money => _saves.Money;
		public int GameLevel => _saves.GameLevel;
		public int TankLevel => _saves.TankLevel;
		public int SkinIndex => _saves.SkinIndex;
		public int PaintIndex => _saves.PaintIndex;
		public int DecalIndex => _saves.DecalIndex;
		public int MaxTankLevel => _saves.MaxTankLevel;
		public int BoughtTanksCount => _saves.BoughtTanksCount;
		public int[] MergeGridLevels => _saves.MergeGridLevels.ToArray();
		public bool[] SkinLocks => _saves.SkinLocks.ToArray();
		public bool[] DecalLocks => _saves.DecalLocks.ToArray();
		public bool[] PaintLocks => _saves.PaintLocks.ToArray();

		public void CompleteGameLevel()
		{
			_saves.GameLevel++;

			YG2.SaveProgress();
		}

		public void IncreaseBoughtTanksCount()
		{
			_saves.BoughtTanksCount++;

			YG2.SaveProgress();
		}

		public void AddMoney(int amount)
		{
			amount.ThrowIfNegative();

			_saves.Money += amount;

			YG2.SaveProgress();
		}

		public void SpendMoney(int amount)
		{
			amount.ThrowIfNegative().ThrowIfMoreThan(Money);

			_saves.Money -= amount;

			YG2.SaveProgress();
		}

		public void SaveTankLevel(int level)
		{
			_saves.TankLevel = level.ThrowIfNegative();

			if (_saves.MaxTankLevel < level)
			{
				_saves.MaxTankLevel = level;
			}

			YG2.SaveProgress();
		}

		public void SaveSkinIndex(int index)
		{
			_saves.SkinIndex = index.ThrowIfNegative();

			YG2.SaveProgress();
		}

		public void SaveField(TankPanel[] tankPanels)
		{
			tankPanels.ThrowIfNull();

			for (int i = 0; i < tankPanels.Length; i++)
			{
				TankPanel tankPanel = tankPanels[i];
				int tankLevel = tankPanel.Item == null ? -1 : tankPanel.Item.TankLevel;

				_saves.MergeGridLevels[i] = tankLevel;
			}

			YG2.SaveProgress();
		}

		public void UnlockSkin(int index)
		{
			_saves.SkinLocks[index] = true;

			YG2.SaveProgress();
		}

		public void UnlockDecal(int index)
		{
			_saves.DecalLocks[index.ThrowIfNegative()] = true;

			YG2.SaveProgress();
		}

		public void SaveDecalIndex(int index)
		{
			_saves.DecalIndex = index;

			YG2.SaveProgress();
		}

		public void UnlockPaint(int index)
		{
			_saves.PaintLocks[index.ThrowIfNegative()] = true;

			YG2.SaveProgress();
		}

		public void SavePaintIndex(int index)
		{
			_saves.PaintIndex = index;

			YG2.SaveProgress();
		}
	}
}

namespace YG
{
	public partial class SavesYG
	{
		public int GameLevel;
		public int TankLevel;
		public int SkinIndex;
		public int MaxTankLevel;
		public int BoughtTanksCount;
		public int Money = 1000000;
		public int PaintIndex = -1;
		public int DecalIndex = -1;
		public int[] MergeGridLevels = new int[] { -1, -1, -1, -1, -1, -1, -1, -1, -1, };
		public bool[] SkinLocks = new bool[7];
		public bool[] DecalLocks = new bool[15];
		public bool[] PaintLocks = new bool[15];
	}
}
