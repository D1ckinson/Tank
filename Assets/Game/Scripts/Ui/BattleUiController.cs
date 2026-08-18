using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Ui
{
	public class BattleUiController
	{
		private readonly UiElementFactory _elementFactory;

		public BattleUiController(UiElementFactory elementFactory)
		{
			_elementFactory = elementFactory.ThrowIfNull();
		}

		public void ToggleMenuOptions(bool isActive)
		{
			HudWindow hudWindow = _elementFactory.Get<HudWindow>();
			BattleMenu battleMenu = _elementFactory.Get<BattleMenu>();

			if (hudWindow != null)
			{
				hudWindow.SetActive(isActive);
			}

			if (battleMenu != null)
			{
				battleMenu.SetActive(isActive);
			}
		}

		public void ToggleMenuButtons(bool isActive)
		{
			_elementFactory.Get<MenuWindow>().SettingsButton.SetActive(isActive);

			BattleMenu battleMenu = _elementFactory.Get<BattleMenu>();

			if (battleMenu != null)
			{
				battleMenu.RestartButton.SetActive(isActive);
				battleMenu.SettingButton.SetActive(isActive);
			}
		}
	}
}