using System.Runtime.CompilerServices;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class TankUiService : ITankUiService
	{
		private ITankUiServiceData _data;
		private IconContainer[] _bulletIcons;
		private IconContainer[] _chargeIcons;

		private Tween _reloadTween;

		public void Init(ITankUiServiceData data)
		{
			_data = data.ThrowIfNull();
		}

		public void SetupTankUI(int maxAmmoCount, int shootsToCharge, int enemyCount)
		{
			maxAmmoCount.ThrowIfNegative();
			shootsToCharge.ThrowIfNegative();

			_data.UiHelper.CreateBattleUI();

			UiElementFactory elementFactory = _data.UiElementFactory;
			AimWindow aimWindow = elementFactory.Get<AimWindow>();
			HudWindow hudWindow = elementFactory.Get<HudWindow>();

			UiHelper uiHelper = _data.UiHelper;

			_bulletIcons = uiHelper.CreateIconGroup(
				maxAmmoCount,
				Icon.Bullet,
				aimWindow.BulletsIconsGroup,
				Color.white);

			_chargeIcons = uiHelper.CreateIconGroup(
				shootsToCharge,
				Icon.Charge,
				aimWindow.ChargeIconsGroup,
				_data.ChargeIconColor);

			aimWindow.SuperShootView.SetView(_chargeIcons);

			hudWindow.HealthBar.value = 1f;
			hudWindow.KillCountText.SetText(0);
			hudWindow.EnemiesCountText.SetText(enemyCount);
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
	}
}
