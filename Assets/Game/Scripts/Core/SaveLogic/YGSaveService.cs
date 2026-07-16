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
		}

		public int[] MergeGridLevels => _saves.MergeGridLevels.ToArray();
		public int TankLevel => _saves.TankLevel;
		public int Money => _saves.Money;
		public int BoughtTanksCount => _saves.BoughtTanksCount;
		public int GameLevel => _saves.GameLevel;

		public void IncreaseBoughtTanksCount()
		{
			_saves.BoughtTanksCount++;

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

		public void SaveTankLevel(int level)
		{
			_saves.TankLevel = level.ThrowIfNegative();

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

		public void CompleteGameLevel()
		{
			_saves.GameLevel++;

			YG2.SaveProgress();
		}
	}
}

namespace YG
{
	public partial class SavesYG
	{
		public int[] MergeGridLevels = new int[] { -1, -1, -1, -1, -1, -1, -1, -1, -1, };
		public int TankLevel;
		public int Money = 1000000;
		public int BoughtTanksCount;
		public int GameLevel;
	}
}
