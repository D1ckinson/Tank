using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class TankPanel : MonoBehaviour
	{
		[SerializeField] private Transform _itemPoint;

		private MergeItem _item;

		public bool IsEmpty => _item == null;

		public void SetItem(MergeItem mergeItem)
		{
			_item = mergeItem.ThrowIfNull();
			_item.transform.position = _itemPoint.position;
		}
	}
}
