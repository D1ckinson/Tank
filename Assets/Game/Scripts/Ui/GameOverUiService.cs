using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class GameOverUiService : IGameOverUiService
	{
		private IUiServiceData _data;
		private Tween _adTween;

		public void Init(IUiServiceData data)
		{
			_data = data.ThrowIfNull();
		}

		public void ShowLoseWindow(int money, float reviveTime)
		{
			_data.BattleUiController.ToggleMenuOptions(false);
			LoseWindow loseWindow = _data.UiElementFactory.Get<LoseWindow>();

			loseWindow.Enable();
			loseWindow.MoneyCountText.SetText(money);
			loseWindow.AdTimerOutline.fillAmount = 1f;

			_adTween?.Kill();
			_adTween = loseWindow.AdTimerOutline
				.DOFillAmount(0f, reviveTime)
				.OnUpdate(WriteTime)
				.SetLink(loseWindow.gameObject);

			void WriteTime()
			{
				int remainTime = Mathf.CeilToInt(reviveTime - _adTween.Elapsed());
				loseWindow.TimerText.SetText(remainTime);
			}
		}

		public void ShowVictoryWindow(int earnedMoney, int totalMoney, int level, LevelParameter parameter)
		{
			_data.BattleUiController.ToggleMenuOptions(false);
			VictoryWindow victoryWindow = _data.UiElementFactory.Get<VictoryWindow>();

			victoryWindow.LevelNumberText.SetText(level);
			victoryWindow.MoneyCountText.SetText(totalMoney);
			victoryWindow.EarnedMoneyText.SetText(earnedMoney);
			victoryWindow.EarnedMoneySpeedometerText.SetText(earnedMoney);

			if (parameter == LevelParameter.Speedometer)
			{
				victoryWindow.ContinueButton.Disable();
				victoryWindow.RewardSpeedometer.Enable();
				victoryWindow.RewardSpeedometer.Spin(earnedMoney);
			}

			victoryWindow.Enable();
		}
	}
}
