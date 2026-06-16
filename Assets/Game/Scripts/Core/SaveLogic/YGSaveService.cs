using System.Linq;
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
		public int MergeCount => _saves.MergeCount;
		public int GameLevel => _saves.GameLevel;
	}
}

namespace YG
{
	public partial class SavesYG
	{
		public int[] MergeGridLevels = new int[9];
		public int TankLevel;
		public int Money;
		public int MergeCount;
		public int GameLevel;
	}
}
