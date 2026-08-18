using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Generated;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class BattleSceneBootstrap : MonoBehaviour
	{
		[SerializeField] private AudioSource _zoomIn;
		[SerializeField] private AudioSource _zoomOut;

		private GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private Tank _tank;
		private LevelParameter _levelParameter;

		private bool _isFireCanceled;
		private int _killCount;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
		}

		private void Start()
		{
			ISaveService saveService = _gameData.SaveService;
			ILevelSetter levelSetter = _gameData.LevelSetter;

			_levelEnvironment = levelSetter.SetLevel(saveService.GameLevel);

			_tank = _gameData.TankFactory.Create(saveService.TankLevel);
			_tank.SetPositionAndRotation(_levelEnvironment.PlayerPoint);
			_tank.HealthChanged += OnTankDamage;
			_tank.DamageReceived += OnDamageReceive;
			_tank.Reloading += OnReload;

			_gameData.CustomizationService.Customize(_tank);

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);
			_gameData.InputReader.Enable();

			Enemy[] enemies = _levelEnvironment.Enemies;
			Material enemyMainMaterial = _gameData.BiomeService.EnemyMaterials[0];
			Material enemyAdditionalMaterial = _gameData.BiomeService.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Init(_tank);
				enemy.Health.Died += IncreaseEnemyCounter;

				MaterialReplacer[] materialReplacers = enemy.MaterialReplacers;

				if (materialReplacers != null && materialReplacers.Length > 0)
				{
					materialReplacers.ForEach(replacer => replacer.ApplyMaterials(enemyMainMaterial, enemyAdditionalMaterial));
				}
			}

			CreateUi();
		}

		private void OnDestroy()
		{
			_gameData.InputReader.Disable();
			UiElementFactory elementFactory = _gameData.UiElementFactory;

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

			if (_levelEnvironment != null)
			{
				foreach (Enemy enemy in _levelEnvironment.Enemies)
				{
					if (enemy != null)
					{
						enemy.Health.Died -= IncreaseEnemyCounter;
					}
				}
			}

			_gameData.UiBinder.Unbind();
		}

		private void OnDamageReceive(Vector3 direction)
		{
			_gameData.UiElementFactory.Get<AimWindow>().ScreenIndicator.OnDamage(direction);
		}

		private void CreateUi()
		{
			_levelParameter = _gameData.BiomeService.CurrentLevelConfig.LevelParameter;

			ITankUiService tankUiService = _gameData.TankUiService;
			int enemyCount = _levelEnvironment.Enemies.Length;

			tankUiService.SetupTankUI(_tank.MaxAmmoCount, _tank.ShootsToCharge, enemyCount);

			UiElementFactory elementFactory = _gameData.UiElementFactory;
			elementFactory.Get<AimWindow>().BackButton.Subscribe(CancelFire);

			AimButton aimButton = elementFactory.Get<HudWindow>().AimButton;
			aimButton.PointerPressed += ZoomIn;
			aimButton.PointerReleased += Fire;

			_gameData.UiBinder.Bind(SceneName.Battle, _tank.Revive);
		}

		private void CancelFire()
		{
			_isFireCanceled = true;
			ZoomOut();
		}

		private void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

			_killCount++;
			_gameData.UiElementFactory.Get<HudWindow>().KillCountText.SetText(_killCount);

			if (_killCount == _levelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();
			}
		}

		private void ShowVictoryWindow()
		{
			ZoomOut();
			_gameData.InputReader.Disable();

			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);
			int totalMoney = _gameData.SaveService.Money;
			int gameLevel = _gameData.SaveService.GameLevel;

			_gameData.GameOverUiService.ShowVictoryWindow(money, totalMoney, gameLevel, _levelParameter);
			_gameData.SaveService.AddMoney(money);
			_gameData.SaveService.CompleteGameLevel();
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
				_gameData.UiElementFactory.Get<AimWindow>().SuperShootView.Unhighlight();
			}
			else
			{
				_tank.Shoot();
			}

			ITankUiService tankUiService = _gameData.TankUiService;
			tankUiService.UpdateAmmoView(_tank.AmmoCount);
			tankUiService.UpdateChargeView(_tank.ChargesCount);

			ZoomOut();
		}

		private void ZoomIn()
		{
			_isFireCanceled = false;
			_levelEnvironment.OrbitCamera.ZoomIn();

			_gameData.TankUiService.ShowZoomIn();
			_tank.Aim();
			_zoomIn.Play();
		}

		private void ZoomOut()
		{
			_levelEnvironment.OrbitCamera.ZoomOut();
			_gameData.TankUiService.ShowZoomOut();

			_tank.CancelAim();
			_zoomOut.Play();
		}

		private void OnTankDamage(float health, float maxHealth)
		{
			_gameData.UiElementFactory.Get<HudWindow>().HealthBar.value = health / maxHealth;

			if (health <= 0f)
			{
				OnTankDeath();
			}
		}

		private void OnTankDeath()
		{
			ZoomOut();
			_gameData.InputReader.Disable();
			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);

			_gameData.GameOverUiService.ShowLoseWindow(money, _gameData.GameConfig.ReviveAdTime);
			_levelEnvironment.Enemies.ForEach(enemy => enemy.StopShoot());
		}

		private void OnReload(float time)
		{
			time.ThrowIfNegative();

			ZoomOut();

			_gameData.TankUiService.ShowReload(time);
			_gameData.UiElementFactory.Get<AimWindow>().SuperShootView.Highlight();
		}
	}
}
