using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.EnemyStates;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Enemies
{
	public class EnemyBuilder
	{
		private readonly Tank _tank;

		public EnemyBuilder(Tank tank)
		{
			_tank = tank.ThrowIfNull();
		}

		public Enemy Build(EnemyConfig config, EnemySpawnData spawnData)
		{
			config.ThrowIfNull();
			spawnData.ThrowIfDefault();

			Enemy enemy = config.EnemyPrefab.Instantiate();

			StateMachine stateMachine = new();
			bool isMoving = config.IsMoving;

			stateMachine.Add(new IdleState(stateMachine, isMoving, _tank))
				.Add(new AttackState(
					stateMachine,
					enemy,
					_tank.transform,
					config.ShootCount,
					config.BurstCount,
					config.ShootDelay,
					config.BurstDelay));

			if (isMoving)
			{
				stateMachine.Add(new MoveState(stateMachine, enemy.transform, spawnData.Path, config.MoveSpeed));
			}

			enemy.Init(config, _tank, spawnData.Point, stateMachine);

			return enemy;
		}
	}
}
