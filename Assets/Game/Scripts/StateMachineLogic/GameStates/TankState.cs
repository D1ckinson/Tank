using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
	public class TankState : BattleState
	{
		private AudioSource _zoomIn;
		private AudioSource _zoomOut;

		private Tank _tank;
		private LevelParameter _levelParameter;

		private bool _isFireCanceled;
		private int _killCount;

		public TankState(GameData gameData, StateMachine stateMachine)
			: base(gameData, stateMachine, SceneName.Battle)
		{
		}

		protected override void OnEnter()
		{
			_killCount = 0;

			_tank = GameData.TankFactory.Create(GameData.SaveService.TankLevel);
			_tank.SetPositionAndRotation(LevelEnvironment.PlayerPoint);
			_tank.HealthChanged += OnTankDamage;
			_tank.DamageReceived += OnDamageReceive;
			_tank.Reloading += OnReload;

			Camera camera = Camera.main;
			Transform soundParent = camera == null ? _tank.transform : camera.transform;

			_zoomIn = GameData.GameConfig.ZoomInSound.Instantiate(soundParent);
			_zoomOut = GameData.GameConfig.ZoomOutSound.Instantiate(soundParent);

			GameData.CustomizationService.Customize(_tank);
			LevelEnvironment.Enemies.ForEach(enemy => enemy.Init(_tank));
		}

		protected override void CreateUi()
		{
			_levelParameter = GameData.BiomeService.CurrentLevelConfig.LevelParameter;

			ITankUiService tankUiService = GameData.TankUiService;
			int enemyCount = LevelEnvironment.Enemies.Length;

			tankUiService.SetupTankUI(_tank.MaxAmmoCount, _tank.ShootsToCharge, enemyCount);

			UiElementFactory elementFactory = GameData.UiElementFactory;
			elementFactory.Get<AimWindow>().BackButton.Subscribe(CancelFire);

			AimButton aimButton = elementFactory.Get<HudWindow>().AimButton;
			aimButton.PointerPressed += ZoomIn;
			aimButton.PointerReleased += Fire;

			GameData.UiBinder.Bind(() => StateMachine.SetState<TankState>(true), _tank.Revive);
		}

		protected override void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

			_killCount++;
			GameData.UiElementFactory.Get<HudWindow>().KillCountText.SetText(_killCount);

			if (_killCount == LevelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();
			}
		}

		protected override void OnExit()
		{
			UiElementFactory elementFactory = GameData.UiElementFactory;

			HudWindow hudWindow = elementFactory.Get<HudWindow>();

			if (hudWindow != null)
			{
				AimButton aimButton = hudWindow.AimButton;

				aimButton.PointerPressed -= ZoomIn;
				aimButton.PointerReleased -= Fire;
			}

			AimWindow aimWindow = elementFactory.Get<AimWindow>();

			if (aimWindow != null)
			{
				aimWindow.BackButton.Unsubscribe(CancelFire);
			}

			if (_tank != null)
			{
				_tank.HealthChanged -= OnTankDamage;
				_tank.DamageReceived -= OnDamageReceive;
				_tank.Reloading -= OnReload;
			}
		}

		private void OnDamageReceive(Vector3 direction)
		{
			GameData.UiElementFactory.Get<AimWindow>().ScreenIndicator.OnDamage(direction);
		}

		private void CancelFire()
		{
			_isFireCanceled = true;
			ZoomOut();
		}

		private void ShowVictoryWindow()
		{
			ZoomOut();
			GameData.InputReader.Disable();

			int money = GameData.LevelRewardCalculator.Calculate(_killCount);
			int totalMoney = GameData.SaveService.Money;
			int gameLevel = GameData.SaveService.GameLevel;

			GameData.GameOverUiService.ShowVictoryWindow(money, totalMoney, gameLevel, _levelParameter);
			GameData.SaveService.AddMoney(money);
			GameData.SaveService.CompleteGameLevel();
		}

		private void Fire()
		{
			if (_isFireCanceled)
			{
				return;
			}

			if (_tank.IsSpecialShootReady)
			{
				_tank.SpecialShoot();
				GameData.UiElementFactory.Get<AimWindow>().SuperShootView.Unhighlight();
			}
			else
			{
				_tank.Shoot();
			}

			ITankUiService tankUiService = GameData.TankUiService;
			tankUiService.UpdateAmmoView(_tank.AmmoCount);
			tankUiService.UpdateChargeView(_tank.ChargesCount);

			ZoomOut();
		}

		private void ZoomIn()
		{
			_isFireCanceled = false;
			LevelEnvironment.OrbitCamera.ZoomIn();

			GameData.TankUiService.ShowZoomIn();
			_tank.Aim();
			_zoomIn.Play();
		}

		private void ZoomOut()
		{
			LevelEnvironment.OrbitCamera.ZoomOut();
			GameData.TankUiService.ShowZoomOut();

			_tank.CancelAim();
			_zoomOut.Play();
		}

		private void OnTankDamage(float health, float maxHealth)
		{
			GameData.UiElementFactory.Get<HudWindow>().HealthBar.value = health / maxHealth;

			if (health <= 0f)
			{
				OnTankDeath();
			}
		}

		private void OnTankDeath()
		{
			ZoomOut();
			GameData.InputReader.Disable();
			int money = GameData.LevelRewardCalculator.Calculate(_killCount);

			GameData.GameOverUiService.ShowLoseWindow(money, GameData.GameConfig.ReviveAdTime);
			LevelEnvironment.Enemies.ForEach(enemy => enemy.StopShoot());
		}

		private void OnReload(float time)
		{
			time.ThrowIfNegative();

			ZoomOut();

			GameData.TankUiService.ShowReload(time);
			GameData.UiElementFactory.Get<AimWindow>().SuperShootView.Highlight();
		}
	}
}
