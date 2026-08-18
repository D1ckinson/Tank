namespace Assets.Game.Scripts.Ui
{
	public interface ITankUiService
	{
		void ShowZoomIn();

		void ShowZoomOut();

		void ShowReload(float reloadTime);

		void UpdateAmmoView(int ammoCount);

		void UpdateChargeView(int chargesCount);

		void SetupTankUI(int maxAmmoCount, int shootsToCharge, int enemyCount);
	}
}
