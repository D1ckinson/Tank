using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Tanks
{
	public class TankFactory : ITankFactory
	{
		private readonly TankConfig[] _configs;

		public TankFactory(ITankFactoryData tankFactoryData)
		{
			tankFactoryData.ThrowIfNull();

			_configs = tankFactoryData.TankConfigs;
		}

		public Tank Create(int tankLevel)
		{
			TankConfig tankConfig = _configs.GetCyclic(tankLevel);

			Tank tank = tankConfig.Tank.Instantiate();
			tank.Init(tankConfig);

			return tank;
		}
	}
}
