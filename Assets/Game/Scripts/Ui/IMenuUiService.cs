namespace Assets.Game.Scripts.Ui
{
	public interface IMenuUiService
	{
		void OpenSettings();

		void CloseSettings();

		void OpenCustomizationWindow();

		void CloseCustomizationWindow();

		void CreateMenuUI(bool hasEmptyPanel);

		void UpdateBuyButtonView(bool hasEmptyPanel);
	}
}
