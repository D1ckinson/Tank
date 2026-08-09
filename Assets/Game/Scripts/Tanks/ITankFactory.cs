namespace Assets.Game.Scripts.Tanks
{
	public interface ITankFactory
	{
		Tank Create(int tankLevel);
	}
}
