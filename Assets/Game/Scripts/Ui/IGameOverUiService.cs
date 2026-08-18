using Assets.Game.Scripts.Core.Enums;

namespace Assets.Game.Scripts.Ui
{
	public interface IGameOverUiService
	{
		void ShowLoseWindow(int money, float reviveTime);

		void ShowVictoryWindow(int earnedMoney, int totalMoney, int level, LevelParameter parameter);
	}
}
