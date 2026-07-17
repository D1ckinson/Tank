using Assets.Game.Scripts.Core.Enums;

namespace Assets.Game.Scripts.Ui
{
	public interface IUiService
	{
		public void Cleanup();

		public void CreateMenuUI(bool hasEmptyPanel);

		public T GetWindow<T>() where T : UiElement;

		public void SetupDroneUI();

		public void SetupTankUI(int maxAmmoCount, int shootsToCharge, int enemyCount);

		public void ShowLoseWindow(int money, float reviveTime);

		public void ShowReload(float reloadTime);

		public void ShowVictoryWindow(int earnedMoney, int totalMoney, int level, LevelParameter parameter);

		public void ShowZoomIn();

		public void ShowZoomOut();

		public void ToggleMenuButtons(bool isActive);

		public void ToggleMenuOptions(bool isActive);

		public void ToggleMenuSettings(bool isActive);
		
		public void UpdateAmmoView(int ammoCount);

		public void UpdateBuyButtonView(bool hasEmptyPanel);

		public void UpdateChargeView(int chargesCount);
	}
}