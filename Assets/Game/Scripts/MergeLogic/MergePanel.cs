using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergePanel : MonoBehaviour
	{
		[field: SerializeField] public Transform TankPoint { get; private set; }
		[field: SerializeField] public TankPanel[] Panels { get; private set; }

		public event Action PanelSetItem;
		public event Action PanelCleaned;

		private void Awake()
		{
			Panels.ForEach(panel => panel.ItemSet += NotifyItemSet);
			Panels.ForEach(panel => panel.Cleaned += NotifyItemClean);
		}

		private void OnDestroy()
		{
			foreach (TankPanel panel in Panels)
			{
				if (panel != null)
				{
					panel.ItemSet -= NotifyItemSet;
					panel.ItemSet -= NotifyItemClean;
				}
			}

			PanelSetItem = null;
			PanelCleaned = null;
		}

		private void NotifyItemClean()
		{
			PanelCleaned?.Invoke();
		}

		private void NotifyItemSet()
		{
			PanelSetItem?.Invoke();
		}
	}
}
