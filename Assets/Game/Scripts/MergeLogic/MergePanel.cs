using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergePanel : MonoBehaviour
	{
		[field: SerializeField] public Transform TankPoint { get; private set; }
		[field: SerializeField] public TankPanel[] Panels { get; private set; }
	}
}
