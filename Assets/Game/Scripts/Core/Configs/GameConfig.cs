using System.Collections.Generic;
using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Bootstraps;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.MergeLogic;
using Assets.Game.Scripts.Tanks;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Audio;

#if UNITY_EDITOR
using Assets.Scripts.Tools.Base;
using UnityEditor;
#endif

namespace Assets.Game.Scripts.Core.Configs
{
	[CreateAssetMenu(menuName = "Configs/Game Config")]
	public class GameConfig : ScriptableObject, ILevelSetterData, ITankFactoryData, IJuicyAnimatorData
	{
		[SerializeField] private LevelConfig[] _levelConfigs;
		[SerializeField] private SerializedDictionary<Icon, Sprite> _icons;
		[SerializeField] private SerializedDictionary<Biome, Color> _fogColors;
		[SerializeField] private SerializedDictionary<Biome, Material> _skyboxes;
		[SerializeField] private SerializedDictionary<Biome, Sprite> _biomeIcons;
		[SerializeField] private SerializedDictionary<Biome, Material[]> _enemyMaterials;
		[SerializeField] private SerializedDictionary<Biome, Transform> _menuEnvironment;
		[SerializeField] private SerializedDictionary<LevelStatus, Sprite> _levelStatusIcons;
		[SerializeField] private SerializedDictionary<LevelParameter, Sprite> _levelParameterIcons;
		[SerializeField] private SerializedDictionary<JuicyType, JuicySettings> _juicyAnimationSettings;

		[field: SerializeField][field: Min(1)] public int TankPrice { get; private set; } = 1000;

		[field: SerializeField][field: Min(1)] public int DroneCount { get; private set; } = 10;

		[field: SerializeField][field: Min(1)] public int TanksForLevelUp { get; private set; } = 17;

		[field: SerializeField][field: Min(0.1f)] public float ReviveAdTime { get; private set; } = 7f;

		[field: SerializeField][field: Min(0.1f)] public float MoneyPerEnemy { get; private set; } = 1000f;

		[field: SerializeField][field: Min(0.1f)] public float DroneSensitivity { get; private set; } = 0.3f;

		[field: SerializeField][field: Min(0.1f)] public float MultiplierForLevel { get; private set; } = 0.2f;

		[field: SerializeField] public Color ChargeIconColor { get; private set; }

		[field: SerializeField] public Transform Glasses { get; private set; }

		[field: SerializeField] public Transform Controller { get; private set; }

		[field: SerializeField] public Sprite NoPaintIcon { get; private set; }

		[field: SerializeField] public MergeItem MergeItem { get; private set; }

		[field: SerializeField] public MergePanel MergePanel { get; private set; }

		[field: SerializeField] public AudioMixer AudioMixer { get; private set; }

		[field: SerializeField] public AudioSource ZoomInSound { get; private set; }

		[field: SerializeField] public AudioSource ZoomOutSound { get; private set; }

		[field: SerializeField] public CustomizationView CustomizationView { get; private set; }

		[field: SerializeField] public Drone Drone { get; private set; }

		[field: SerializeField] public Glitchier Glitchier { get; private set; }

		[field: SerializeField] public Tank[] Tanks { get; private set; }

		[field: SerializeField] public Sprite[] Decals { get; private set; }

		[field: SerializeField] public Texture[] Paints { get; private set; }

		[field: SerializeField] public DroneOperator[] Operators { get; private set; }

		[field: SerializeField] public Sprite[] SkinIcons { get; private set; }

		[field: SerializeField] public Biome[] BiomeOrder { get; private set; }

		[field: SerializeField] public Material[] TankMaterials { get; private set; }

		[field: SerializeField] public TankConfig[] TankConfigs { get; private set; }

		public ILevelConfig[] LevelConfigs => _levelConfigs;

		public IReadOnlyDictionary<Icon, Sprite> Icons => _icons;

		public IReadOnlyDictionary<Biome, Color> FogColors => _fogColors;

		public IReadOnlyDictionary<Biome, Material> Skyboxes => _skyboxes;

		public IReadOnlyDictionary<Biome, Sprite> BiomeIcons => _biomeIcons;

		public IReadOnlyDictionary<Biome, Material[]> EnemyMaterials => _enemyMaterials;

		public IReadOnlyDictionary<Biome, Transform> MenuEnvironment => _menuEnvironment;

		public IReadOnlyDictionary<LevelStatus, Sprite> LevelStatusIcons => _levelStatusIcons;

		public IReadOnlyDictionary<LevelParameter, Sprite> LevelParameterIcons => _levelParameterIcons;

		public IReadOnlyDictionary<JuicyType, JuicySettings> Settings => _juicyAnimationSettings;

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
	}
}
