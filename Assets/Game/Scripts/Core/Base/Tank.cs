using Assets.Game.Scripts.Ui;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class Tank : MonoBehaviour
	{
		[field: SerializeField] public TankLevelView LevelView { get; private set; }
	}
}
