using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Generated;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public class DroneSceneBootstrap : MonoBehaviour
	{
		[SerializeField][Min(0.1f)] private float _droneSensitivity = 0.3f;
		[SerializeField] private Drone _drone;
		[SerializeField] private Glitchier _glitchier;

		private GameData _gameData;
		private LevelEnvironment _levelEnvironment;
		private DroneOperator _operator;
		private LevelParameter _levelParameter;

		private int _killCount;
		private int _droneCount;
		private Camera _camera;

		private void Awake()
		{
			_gameData = FindObjectOfType<GameDataHolder>().Data;
			_camera = Camera.main;

			_glitchier.Disable();
		}

		private void Start()
		{
			ISaveService saveService = _gameData.SaveService;
			IGameConfig gameConfig = _gameData.GameConfig;

			_levelEnvironment = _gameData.LevelSetter.SetLevel(saveService.GameLevel);

			_droneCount = gameConfig.DroneCount;

			_operator = gameConfig.Operators[saveService.SkinIndex].Instantiate();
			_operator.SetPositionAndRotation(_levelEnvironment.PlayerPoint);
			_operator.Animator.SetBool(AnimatorParams.IsControllingDrone, true);

			gameConfig.Glasses.Instantiate(_operator.GlassesPoint);
			gameConfig.Controller.Instantiate(_operator.ControllerPoint);

			_levelEnvironment.OrbitCamera.Init(_gameData.InputReader);

			IInputReader inputReader = _gameData.InputReader;
			inputReader.Enable();
			inputReader.Move += RotateDrone;

			Enemy[] enemies = _levelEnvironment.Enemies;
			Material enemyMainMaterial = _gameData.BiomeService.EnemyMaterials[0];
			Material enemyAdditionalMaterial = _gameData.BiomeService.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Init(_operator);
				enemy.Health.Died += IncreaseEnemyCounter;

				MaterialReplacer[] materialReplacers = enemy.MaterialReplacers;

				if (materialReplacers != null && materialReplacers.Length > 0)
				{
					materialReplacers.ForEach(replacer => replacer.ApplyMaterials(enemyMainMaterial, enemyAdditionalMaterial));
				}
			}

			CreateUi();

			Transform dronePoint = _levelEnvironment.DronePoint;

			_drone.SetDefaultPoint(dronePoint.position);
			_drone.Exploded += OnDronesExplode;

			_glitchier.SetObjects(_drone.transform, dronePoint);

			_gameData.UiBinder.Bind(SceneName.Drone, AddDrones);
		}

		private void OnDestroy()
		{
			IInputReader inputReader = _gameData.InputReader;
			inputReader.Disable();
			inputReader.Move -= RotateDrone;

			_drone.Exploded -= OnDronesExplode;
			IUiService uiService = _gameData.UiService;

			HudWindow hudWindow = uiService.GetWindow<HudWindow>();

			if (hudWindow != null)
			{
				AimButton aimButton = hudWindow.AimButton;
				aimButton.PointerPressed -= LaunchDrone;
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

		private void CreateUi()
		{
			_levelParameter = _gameData.BiomeService.CurrentLevelConfig.LevelParameter;

			IUiService uiService = _gameData.UiService;
			int enemyCount = _levelEnvironment.Enemies.Length;

			uiService.SetupDroneUI(enemyCount, _droneCount);

			AimButton aimButton = uiService.GetWindow<HudWindow>().AimButton;
			aimButton.PointerPressed += LaunchDrone;
		}

		private void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

			_killCount++;
			_gameData.UiService.GetWindow<HudWindow>().KillCountText.SetText(_killCount);
		}

		private void ShowVictoryWindow()
		{
			_gameData.InputReader.Disable();

			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);
			int totalMoney = _gameData.SaveService.Money;
			int gameLevel = _gameData.SaveService.GameLevel;

			IUiService uiService = _gameData.UiService;
			uiService.ShowVictoryWindow(money, totalMoney, gameLevel, _levelParameter);

			_gameData.SaveService.AddMoney(money);
			_gameData.SaveService.CompleteGameLevel();
		}

		private void LaunchDrone()
		{
			_droneCount--;
			_drone.Fly();
			_operator.LaunchDrone();

			_gameData.UiService.ShowDroneHud();
			_levelEnvironment.OrbitCamera.enabled = false;

			Transform cameraPosition = _drone.CameraPosition;
			_camera.transform.SetParent(cameraPosition);
			_camera.SetPositionAndRotation(cameraPosition);

			_glitchier.Enable();
		}

		private void RotateDrone(Vector2 vector)
		{
			if (_drone.IsFlying == false)
			{
				return;
			}

			float rotationX = -vector.y * _droneSensitivity;
			float rotationY = vector.x * _droneSensitivity;

			_drone.transform.Rotate(Vector3.up, rotationY, Space.World);
			_drone.transform.Rotate(Vector3.right, rotationX, Space.Self);
		}

		private void OnDronesExplode()
		{
			_camera.transform.parent = null;
			_levelEnvironment.OrbitCamera.enabled = true;
			_glitchier.Disable();

			IUiService uiService = _gameData.UiService;
			uiService.HideDroneHud(_droneCount);

			if (_killCount == _levelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();

				return;
			}

			if (_droneCount > 0)
			{
				return;
			}

			_gameData.InputReader.Disable();
			int money = _gameData.LevelRewardCalculator.Calculate(_killCount);

			_levelEnvironment.Enemies.ForEach(enemy => enemy.StopShoot());

			uiService.ShowLoseWindow(money, _gameData.GameConfig.ReviveAdTime);
			uiService.GetWindow<DroneHud>().Disable();
		}

		private void AddDrones()
		{
			_droneCount = _gameData.GameConfig.DroneCount;
			_gameData.UiService.HideDroneHud(_droneCount);
		}
	}
}
