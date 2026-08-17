using Assets.Game.Scripts.Core.Base;
using Assets.Game.Scripts.Core.Enums;
using Assets.Game.Scripts.Core.Interfaces;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Configs
{
	[CreateAssetMenu(menuName = "Configs/Level Config")]
	public class LevelConfig : ScriptableObject, ILevelConfig
	{
		[field: SerializeField] public LevelEnvironment Environment { get; private set; }
		
		[field: SerializeField] public Biome Biome { get; private set; }
		
		[field: SerializeField] public LevelParameter LevelParameter { get; private set; }
	}
}
