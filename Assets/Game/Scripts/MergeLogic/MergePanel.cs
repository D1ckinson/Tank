using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergePanel : MonoBehaviour
	{
		[field: SerializeField] public Transform CurrentTankPoint { get; private set; }
		[field: SerializeField] public Transform[] GridTankPoints { get; private set; }
	}
}
