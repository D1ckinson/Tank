using Assets.Game.Scripts.BuildingDestruction;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class MachineGunnerBuilding : MachineGunnerBase
	{
		[SerializeField] private BuildingNode _buildingNode;

		protected override void OnAwake()
		{
			_buildingNode.OnNodeDestroyed += Die;
			Destroyed += Cleanup;
		}

		private void Die(BuildingNode _)
		{
			TakeDamage(float.MaxValue);
		}

		private void Cleanup()
		{
			Destroyed -= Cleanup;
			_buildingNode.OnNodeDestroyed -= Die;
		}
	}
}
