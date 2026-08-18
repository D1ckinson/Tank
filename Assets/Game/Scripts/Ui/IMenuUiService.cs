namespace Assets.Game.Scripts.Ui
{
	public interface IMenuUiService
	{
		void CreateMenuUI(bool hasEmptyPanel);

		void ToggleMenuSettings(bool isActive);
		
		void UpdateBuyButtonView(bool hasEmptyPanel);
	}
}
