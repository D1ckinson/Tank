namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface ITankEconomyService
	{
		int TankPrice { get; }

		int SpawnLevel { get; }

		float LevelProgressNormalized { get; }

		int GetTankLevelByIndex(int index);
	}
}
