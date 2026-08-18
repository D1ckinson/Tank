using Assets.Game.Scripts.Ui;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiServiceData
	{
		int Money { get; }

		IBiomeService BiomeService { get; }

		ITankEconomyService TankEconomyService { get; }

		UiHelper UiHelper { get; }

		UiElementFactory UiElementFactory { get; }

		BattleUiController BattleUiController { get; }
	}
}
