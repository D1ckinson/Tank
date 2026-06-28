using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Enemies;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using AYellowpaper.SerializedCollections;
using UnityEngine;

#if UNITY_EDITOR
using Assets.Scripts.Tools.Base;
using UnityEditor;
#endif

namespace Assets.Game.Scripts.Core.Configs
{
	[CreateAssetMenu(menuName = "Configs/Game Config")]
	public class GameConfig : ScriptableObject, IGameConfig
	{
		[SerializeField] private SerializedDictionary<Biome, Transform> _menuEnvironment;
		[SerializeField] private SerializedDictionary<Biome, Material> _skyboxes;
		[SerializeField] private SerializedDictionary<Biome, Sprite> _biomeIcons;
		[SerializeField] private SerializedDictionary<LevelParameter, Sprite> _levelParameterIcons;
		[SerializeField] private SerializedDictionary<LevelStatus, Sprite> _levelStatusIcons;
		[SerializeField] private SerializedDictionary<Icon, Sprite> _icons;
		[SerializeField] private LevelConfig[] _levelConfigs;
		[SerializeField] private EnemyConfig[] _enemyConfigs;

		[field: SerializeField] public MergePanel MergePanel { get; private set; }
		[field: SerializeField] public TankConfig[] TankConfigs { get; private set; }
		[field: SerializeField] public Tank[] Tanks { get; private set; }
		[field: SerializeField] public MergeItem MergeItem { get; private set; }
		[field: SerializeField] public int TankPrice { get; private set; } = 1000;
		[field: SerializeField] public int TanksForLevelUp { get; private set; } = 17;
		[field: SerializeField] public Biome[] BiomeOrder { get; private set; }

		public IReadOnlyDictionary<EnemyType, EnemyConfig> EnemyConfigs { get; private set; }
		public IReadOnlyDictionary<Biome, Transform> MenuEnvironment => _menuEnvironment;
		public IReadOnlyDictionary<Biome, Material> Skyboxes => _skyboxes;
		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons => _biomeIcons;
		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons => _levelParameterIcons;
		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons => _levelStatusIcons;
		public ILevelConfig[] LevelConfigs => _levelConfigs;
		public IReadOnlyDictionary<Icon, Sprite> Icons => _icons;

#if UNITY_EDITOR
		private void OnValidate()
		{
			_menuEnvironment ??= new();
			bool hasChanges = false;

			foreach (Biome biome in Constants.GetEnums<Biome>())
			{
				if (biome == Biome.None)
				{
					continue;
				}

				if (_menuEnvironment.ContainsKey(biome) == false)
				{
					_menuEnvironment[biome] = default;
					hasChanges = true;
				}
			}

			if (hasChanges)
			{
				EditorUtility.SetDirty(this);
				AssetDatabase.SaveAssets();
			}
		}
#endif

		private void OnEnable()
		{
			EnemyConfigs = _enemyConfigs.ToDictionary(config => config.EnemyType);
		}
	}
}
