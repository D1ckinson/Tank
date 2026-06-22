using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class LevelEnvironment : MonoBehaviour
	{
		[field: SerializeField] public Transform[] EnemyPoints { get; private set; }
		[field: SerializeField] public Transform PlayerPoint { get; private set; }
		[field: SerializeField] public OrbitCamera OrbitCamera { get; private set; }
	}
}
