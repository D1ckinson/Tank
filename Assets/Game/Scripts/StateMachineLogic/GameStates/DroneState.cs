using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Bootstraps;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Generated;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
	public class DroneState : BattleState
	{
		[SerializeField][Min(0.1f)] private float _droneSensitivity = 0.3f;
		[SerializeField] private Drone _drone;
		[SerializeField] private Glitchier _glitchier;

		private DroneOperator _operator;
		private LevelParameter _levelParameter;

		private int _killCount;
		private int _droneCount;
		private Camera _camera;

		public DroneState(
			GameData gameData,
			StateMachine stateMachine)
			: base(gameData, stateMachine, SceneName.Drone)
		{
		}

		protected override void CreateUi()
		{
			_levelParameter = GameData.BiomeService.CurrentLevelConfig.LevelParameter;

			int enemyCount = LevelEnvironment.Enemies.Length;

			GameData.DroneUiService.SetupDroneUI(enemyCount, _droneCount);

			AimButton aimButton = GameData.UiElementFactory.Get<HudWindow>().AimButton;
			aimButton.PointerPressed += LaunchDrone;
			GameData.UiBinder.Bind(() => StateMachine.SetState<DroneState>(true), AddDrones);
		}

		protected override void IncreaseEnemyCounter(Health health)
		{
			health.Died -= IncreaseEnemyCounter;

			_killCount++;
			GameData.UiElementFactory.Get<HudWindow>().KillCountText.SetText(_killCount);
		}

		protected override void OnEnter()
		{
			_killCount = 0;
			_camera = Camera.main;
			_droneSensitivity = GameData.GameConfig.DroneSensitivity;
			_drone = GameData.GameConfig.Drone.Instantiate();
			_glitchier = GameData.GameConfig.Glitchier.Instantiate(false);

			ISaveService saveService = GameData.SaveService;
			IGameConfig gameConfig = GameData.GameConfig;

			_droneCount = gameConfig.DroneCount;

			_operator = gameConfig.Operators[saveService.SkinIndex].Instantiate();
			_operator.SetPositionAndRotation(LevelEnvironment.PlayerPoint);
			_operator.Animator.SetBool(AnimatorParams.IsControllingDrone, true);

			gameConfig.Glasses.Instantiate(_operator.GlassesPoint);
			gameConfig.Controller.Instantiate(_operator.ControllerPoint);

			GameData.InputReader.Move += RotateDrone;

			LevelEnvironment.Enemies.ForEach(enemy => enemy.Init(_operator));
			Transform dronePoint = LevelEnvironment.DronePoint;

			_drone.SetDefaultPoint(dronePoint.position);
			_drone.Exploded += OnDronesExplode;

			_glitchier.SetObjects(_drone.transform, dronePoint);
		}

		protected override void OnExit()
		{
			GameData.InputReader.Move -= RotateDrone;

			if (_drone != null)
			{
				_drone.Exploded -= OnDronesExplode;
			}

			HudWindow hudWindow = GameData.UiElementFactory.Get<HudWindow>();

			if (hudWindow != null)
			{
				AimButton aimButton = hudWindow.AimButton;
				aimButton.PointerPressed -= LaunchDrone;
			}
		}

		private void ShowVictoryWindow()
		{
			GameData.InputReader.Disable();

			int money = GameData.LevelRewardCalculator.Calculate(_killCount);
			int totalMoney = GameData.SaveService.Money;
			int gameLevel = GameData.SaveService.GameLevel;

			GameData.GameOverUiService.ShowVictoryWindow(money, totalMoney, gameLevel, _levelParameter);
			GameData.SaveService.AddMoney(money);
			GameData.SaveService.CompleteGameLevel();
		}

		private void LaunchDrone()
		{
			_droneCount--;
			_drone.Fly();
			_operator.LaunchDrone();

			GameData.DroneUiService.ShowDroneHud();
			LevelEnvironment.OrbitCamera.enabled = false;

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
			LevelEnvironment.OrbitCamera.enabled = true;
			_glitchier.Disable();

			GameData.DroneUiService.HideDroneHud(_droneCount);

			if (_killCount == LevelEnvironment.Enemies.Length)
			{
				ShowVictoryWindow();

				return;
			}

			if (_droneCount > 0)
			{
				return;
			}

			GameData.InputReader.Disable();
			int money = GameData.LevelRewardCalculator.Calculate(_killCount);

			LevelEnvironment.Enemies.ForEach(enemy => enemy.StopShoot());

			GameData.GameOverUiService.ShowLoseWindow(money, GameData.GameConfig.ReviveAdTime);
			GameData.UiElementFactory.Get<DroneHud>().Disable();
		}

		private void AddDrones()
		{
			_droneCount = GameData.GameConfig.DroneCount;
			GameData.DroneUiService.HideDroneHud(_droneCount);
		}
	}
}
