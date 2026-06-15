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
	}
}

namespace YG
{
	public partial class SavesYG
	{
		public int[] MergeGridLevels = new int[9];
	}
}
