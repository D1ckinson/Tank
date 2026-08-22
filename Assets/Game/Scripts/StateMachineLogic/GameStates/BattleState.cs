using System;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.Generated;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
	public abstract class BattleState : State, IDisposable
	{
		private readonly SceneName _sceneName;

		protected BattleState(GameData gameData, StateMachine stateMachine, SceneName sceneName)
		{
			GameData = gameData.ThrowIfNull();
			_sceneName = sceneName.ThrowIfNull();
			StateMachine = stateMachine;
		}

		public GameData GameData { get; }

		public StateMachine StateMachine { get; }

		public LevelEnvironment LevelEnvironment { get; private set; }

		public sealed override void Enter()
		{
			_sceneName.Load();
			SceneManager.sceneLoaded += OnSceneLoad;
		}

		private void OnSceneLoad(Scene _, LoadSceneMode _1)
		{
			SceneManager.sceneLoaded -= OnSceneLoad;
			YGSaveService saveService = GameData.SaveService;

			LevelEnvironment = GameData.LevelSetter.SetLevel(saveService.GameLevel);
			LevelEnvironment.OrbitCamera.Init(GameData.InputReader);
			GameData.InputReader.Enable();

			Enemy[] enemies = LevelEnvironment.Enemies;
			Material mainMaterial = GameData.BiomeService.EnemyMaterials[0];
			Material additionalMaterial = GameData.BiomeService.EnemyMaterials[1];

			foreach (Enemy enemy in enemies)
			{
				enemy.Health.Died += IncreaseEnemyCounter;
				MaterialReplacer[] replacers = enemy.MaterialReplacers;

				if (replacers != null && replacers.Length > 0)
				{
					replacers.ForEach(replacer => replacer.ApplyMaterials(mainMaterial, additionalMaterial));
				}
			}

			OnEnter();
			CreateUi();
		}

		public override void Exit()
		{
			SceneManager.sceneLoaded -= OnSceneLoad;
			GameData.InputReader.Disable();
			GameData.UiBinder.Unbind();

			if (LevelEnvironment != null)
			{
				foreach (Enemy enemy in LevelEnvironment.Enemies)
				{
					if (enemy != null)
					{
						enemy.Health.Died -= IncreaseEnemyCounter;
					}
				}
			}

			OnExit();
		}

		public void Dispose()
		{
			Exit();
		}

		protected void ShowVictoryWindow(int killCount, LevelParameter levelParameter)
		{
			killCount.ThrowIfNegative();

			GameData.InputReader.Disable();

			int money = GameData.LevelRewardCalculator.Calculate(killCount);
			int totalMoney = GameData.SaveService.Money;
			int gameLevel = GameData.SaveService.GameLevel;

			GameData.GameOverUiService.ShowVictoryWindow(money, totalMoney, gameLevel, levelParameter);
			GameData.SaveService.AddMoney(money);
			GameData.SaveService.CompleteGameLevel();
		}

		protected abstract void OnExit();

		protected abstract void OnEnter();

		protected abstract void CreateUi();

		protected abstract void IncreaseEnemyCounter(Health health);
	}
}
