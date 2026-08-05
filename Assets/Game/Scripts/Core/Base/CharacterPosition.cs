using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class CharacterPosition : MonoBehaviour
	{
		[field: SerializeField] public Transform DronePosition { get; private set; }
	}
}
