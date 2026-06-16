namespace Assets.Game.Scripts.Core.SaveLogic
{
	public interface ISaveService
	{
		public int[] MergeGridLevels { get; }
		public int TankLevel { get; }
		public int Money { get; }
		public int MergeCount {  get; }
		public int GameLevel {  get; }
	}
}
