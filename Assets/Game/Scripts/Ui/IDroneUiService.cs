namespace Assets.Game.Scripts.Ui
{
	public interface IDroneUiService
	{
		void ShowDroneHud();
		
		void HideDroneHud(int droneCount);
		
		void SetupDroneUI(int enemyCount, int droneCount);
	}
}
