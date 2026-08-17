using Assets.Game.Scripts.Core.Enums;

namespace Assets.Game.Scripts.Ui
{
	public interface IUiService
	{
		void CreateMenuUI(bool hasEmptyPanel);

		void DisableAll();

		T GetWindow<T>()
			where T : UiElement;

		void HideDroneHud(int droneCount);

		void SetupDroneUI(int enemyCount, int droneCount);

		void SetupTankUI(int maxAmmoCount, int shootsToCharge, int enemyCount);

		void ShowDroneHud();

		void ShowLoseWindow(int money, float reviveTime);

		void ShowReload(float reloadTime);

		void ShowVictoryWindow(int earnedMoney, int totalMoney, int level, LevelParameter parameter);

		void ShowZoomIn();

		void ShowZoomOut();

		void ToggleMenuButtons(bool isActive);

		void ToggleMenuOptions(bool isActive);

		void ToggleMenuSettings(bool isActive);

		void UpdateAmmoView(int ammoCount);

		void UpdateBuyButtonView(bool hasEmptyPanel);

		void UpdateChargeView(int chargesCount);
	}
}
