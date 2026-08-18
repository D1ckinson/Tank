using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class UiService : IUiService
	{
		private IUiServiceData _data;
		private IconContainer[] _bulletIcons;
		private IconContainer[] _chargeIcons;
		private IconContainer[] _droneIcons;

		private Tween _reloadTween;
		private Tween _adTween;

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

			SetMenuWindowView();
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

		public void SetupTankUI(int maxAmmoCount, int shootsToCharge, int enemyCount)
		{
			maxAmmoCount.ThrowIfNegative();
			shootsToCharge.ThrowIfNegative();

			CreateBattleUI();

			UiElementFactory elementFactory = _data.UiElementFactory;
			AimWindow aimWindow = elementFactory.Get<AimWindow>();
			HudWindow hudWindow = elementFactory.Get<HudWindow>();

			_bulletIcons = CreateIconGroup(maxAmmoCount, Icon.Bullet, aimWindow.BulletsIconsGroup, Color.white);
			_chargeIcons = CreateIconGroup(shootsToCharge, Icon.Charge, aimWindow.ChargeIconsGroup, _data.ChargeIconColor);

			aimWindow.SuperShootView.SetView(_chargeIcons);

			hudWindow.HealthBar.value = 1f;
			hudWindow.KillCountText.SetText(0);
			hudWindow.EnemiesCountText.SetText(enemyCount);
		}

		public void SetupDroneUI(int enemyCount, int droneCount)
		{
			BattleCanvas battleCanvas = CreateBattleUI();
			UiElementFactory elementFactory = _data.UiElementFactory;

			elementFactory.Create<DroneHud>(battleCanvas.DroneHudContainer, false);

			HudWindow hudWindow = elementFactory.Get<HudWindow>();
			hudWindow.HealthBar.Disable();
			hudWindow.KillCountText.SetText(0);
			hudWindow.EnemiesCountText.SetText(enemyCount);

			_droneIcons = CreateIconGroup(droneCount, Icon.Drone, hudWindow.DroneIconGroup, Color.white);
		}

		public void UpdateAmmoView(int ammoCount)
		{
			if (_bulletIcons == null)
			{
				return;
			}

			_bulletIcons.ForEach(ComponentAction.Disable);

			for (int i = 0; i < ammoCount; i++)
			{
				_bulletIcons[i].Enable();
			}
		}

		public void UpdateChargeView(int chargesCount)
		{
			if (_chargeIcons == null)
			{
				return;
			}

			_chargeIcons.ForEach(container => container.Icon.color = Color.black);

			for (int i = 0; i < chargesCount; i++)
			{
				_chargeIcons[i].Icon.color = _data.ChargeIconColor;
			}
		}

		public void ShowReload(float reloadTime)
		{
			HudWindow hudWindow = _data.UiElementFactory.Get<HudWindow>();

			hudWindow.AimButton.Disable();
			hudWindow.ReloadView.Enable();

			SlicedFilledImage reloadFilling = hudWindow.ReloadFilling;
			reloadFilling.fillAmount = 0f;

			_reloadTween?.Kill();
			_reloadTween = DOTween.To(
					() => reloadFilling.fillAmount,
					value => reloadFilling.fillAmount = value,
					1f,
					reloadTime)
				.SetLink(hudWindow.gameObject)
				.OnComplete(OnComplete);

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			void OnComplete()
			{
				hudWindow.AimButton.Enable();
				hudWindow.ReloadView.Disable();
			}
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

		public void ShowZoomIn()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;

			elementFactory.Get<AimWindow>().Enable();
			elementFactory.Get<MenuWindow>().Disable();
			elementFactory.Get<BattleMenu>().Disable();

			HudWindow hudWindow = elementFactory.Get<HudWindow>();
			hudWindow.HealthBar.Enable();
			hudWindow.KillCountView.Enable();
			hudWindow.AimButton.Hide();
		}

		public void ShowZoomOut()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.Get<AimWindow>().Disable();
			elementFactory.Get<HudWindow>().AimButton.Show();
			elementFactory.Get<BattleMenu>().Enable();
		}

		public void ShowDroneHud()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.DisableAll();
			elementFactory.Get<DroneHud>().Enable();
		}

		public void HideDroneHud(int droneCount)
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			elementFactory.Get<DroneHud>().Disable();
			elementFactory.Get<BattleMenu>().Enable();

			HudWindow hudWindow = elementFactory.Get<HudWindow>();
			hudWindow.KillCountView.Enable();
			hudWindow.Enable();

			_droneIcons.ForEach(ComponentAction.Disable);

			for (int i = 0; i < droneCount; i++)
			{
				_droneIcons[i].Enable();
			}
		}

		private BattleCanvas CreateBattleUI()
		{
			UiElementFactory elementFactory = _data.UiElementFactory;
			BattleCanvas battleCanvas = elementFactory.Create<BattleCanvas>();
			HudWindow hudWindow = elementFactory.Create<HudWindow>(battleCanvas.HudContainer);
			MenuWindow menuWindow = elementFactory.Create<MenuWindow>(battleCanvas.MenuContainer);

			SetMenuWindowView();

			elementFactory.Create<AimWindow>(battleCanvas.AimContainer, false);
			elementFactory.Create<BattleMenu>(battleCanvas.BattleMenuContainer, false);
			elementFactory.Create<LoseWindow>(battleCanvas.LoseWindowContainer, false);
			elementFactory.Create<SettingsWindow>(battleCanvas.SettingsContainer, false);
			elementFactory.Create<RestartWindow>(battleCanvas.RestartWindowContainer, false);
			elementFactory.Create<VictoryWindow>(battleCanvas.VictoryWindowContainer, false);

			menuWindow.FightButton.Disable();
			menuWindow.BuyTankButton.Disable();
			menuWindow.CustomizationMenuButton.Disable();

			hudWindow.HealthBar.Disable();
			hudWindow.ReloadView.Disable();
			hudWindow.KillCountView.Disable();

			return battleCanvas;
		}

		private IconContainer[] CreateIconGroup(int count, Icon icon, Transform parent, Color color)
		{
			IconContainer[] containers = new IconContainer[count];
			IconContainer prefab = _data.UiConfig.Get<IconContainer>();

			for (int i = 0; i < count; i++)
			{
				IconContainer container = prefab.Instantiate(parent);
				Image image = container.Icon;

				image.sprite = _data.Icons[icon];
				image.color = color;

				containers[i] = container;
			}

			return containers;
		}

		private void SetMenuWindowView()
		{
			MenuWindow menuWindow = _data.UiElementFactory.Get<MenuWindow>();
			menuWindow.MoneyCountText.SetText(_data.Money);
			menuWindow.CurrentBiomeIcon.sprite = _data.BiomeIcons[_data.BiomeService.CurrentBiome];
			menuWindow.NextBiomeIcon.sprite = _data.BiomeIcons[_data.BiomeService.NextBiome];

			int levelIndex = _data.BiomeService.CurrentLevelIndexInBiome;
			ILevelConfig[] levelConfigs = _data.BiomeService.CurrentBiomeConfigs;

			IReadOnlyDictionary<LevelStatus, Sprite> levelStatusIcons = _data.LevelStatusIcons;
			IReadOnlyDictionary<LevelParameter, Sprite> levelParameterIcons = _data.LevelParameterIcons;
			LevelView levelViewPrefab = _data.UiConfig.Get<LevelView>();

			for (int i = 0; i < levelConfigs.Length; i++)
			{
				LevelView levelView = levelViewPrefab.Instantiate(menuWindow.LevelProgressGroup);
				ILevelConfig levelConfig = levelConfigs[i];

				if (levelParameterIcons.TryGetValue(levelConfig.LevelParameter, out Sprite icon))
				{
					levelView.AdditionalIcon.sprite = icon;
					levelView.AdditionalIcon.Enable();
				}

				LevelStatus levelStatus;

				if (i < levelIndex)
				{
					levelStatus = LevelStatus.Done;
				}
				else if (i == levelIndex)
				{
					levelStatus = LevelStatus.Current;
				}
				else
				{
					levelStatus = LevelStatus.Locked;
				}

				levelView.LevelIcon.sprite = levelStatusIcons[levelStatus];
			}
		}
	}
}
