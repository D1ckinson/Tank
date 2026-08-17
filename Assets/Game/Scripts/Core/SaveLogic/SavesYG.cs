namespace YG
{
	public partial class SavesYG
	{
		public int Money;
		public int GameLevel;
		public int TankLevel;
		public int SkinIndex;
		public int MaxTankLevel;
		public int BoughtTanksCount;
		public int PaintIndex = -1;
		public int DecalIndex = -1;
		public int[] MergeGridLevels = new int[] { -1, -1, -1, -1, -1, -1, -1, -1, -1, };
		public bool[] SkinLocks = new bool[7];
		public bool[] DecalLocks = new bool[15];
		public bool[] PaintLocks = new bool[15];
	}
}
