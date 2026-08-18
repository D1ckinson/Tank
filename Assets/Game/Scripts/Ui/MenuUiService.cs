using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Ui
{
	public class MenuUiService : IMenuUiService
	{
		private IUiServiceData _data;

		public void Init(IUiServiceData data)
		{
			_data = data.ThrowIfNull();
		}

		public void CreateMenuUI(bool hasEmptyPanel)
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			MenuCanvas menuCanvas = elementFactory.Create<MenuCanvas>();

			elementFactory.Create<MenuWindow>(menuCanvas.MenuContainer);
			elementFactory.Create<SettingsWindow>(menuCanvas.SettingsContainer, false);
			elementFactory.Create<CustomizationWindow>(menuCanvas.CustomizationContainer, false);

			_data.UiHelper.SetMenuWindowView();
			UpdateBuyButtonView(hasEmptyPanel);
		}

		public void ToggleMenuSettings(bool isActive)
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.Get<SettingsWindow>().SetActive(isActive);

			MenuWindow menuWindow = elementFactory.Get<MenuWindow>();
			menuWindow.FightButton.SetActive(isActive == false);
			menuWindow.BuyTankButton.SetActive(isActive == false);
			menuWindow.SettingsButton.SetActive(isActive == false);
		}

		public void UpdateBuyButtonView(bool hasEmptyPanel)
		{
			int money = _data.Money;
			int price = _data.TankEconomyService.TankPrice;
			bool canBuy = hasEmptyPanel && money >= price;

			MenuWindow menuWindow = _data.UiElementFactory.Get<MenuWindow>();
			menuWindow.MoneyCountText.SetText(money);

			BuyTankButton buyTankButton = menuWindow.BuyTankButton;
			buyTankButton.PriceText.SetText(price);
			buyTankButton.Button.interactable = canBuy;
			buyTankButton.Notification.SetActive(canBuy);
			buyTankButton.LevelNumber.SetText(_data.TankEconomyService.SpawnLevel);
			buyTankButton.LevelProgressBar.value = _data.TankEconomyService.LevelProgressNormalized;
		}
	}
}
