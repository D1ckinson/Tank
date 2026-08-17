using System;
using System.Linq;
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergePanel : MonoBehaviour
	{
		[SerializeField] private Transform _tankPoint;

		private Transform _currentTankView;

		public event Action PanelSetItem;
		
		public event Action PanelCleaned;
		
		public event Action<int> ItemIncreaseLevel;

		[field: SerializeField] public TMP_Text TankLevelText { get; private set; }
		
		[field: SerializeField] public MouseDownCallback MouseDownCallback { get; private set; }
		
		[field: SerializeField] public TankPanel[] Panels { get; private set; }

		public bool HasEmpty => Panels.Any(panel => panel.IsEmpty);

		private void Awake()
		{
			Panels.ForEach(panel => panel.ItemSet += NotifyItemSet);
			Panels.ForEach(panel => panel.Cleaned += NotifyItemClean);
			Panels.ForEach(panel => panel.ItemIncreaseLevel += NotifyItemIncreaseLevel);
		}

		private void OnDestroy()
		{
			foreach (TankPanel panel in Panels)
			{
				if (panel != null)
				{
					panel.ItemSet -= NotifyItemSet;
					panel.ItemSet -= NotifyItemClean;
					panel.ItemIncreaseLevel -= NotifyItemIncreaseLevel;
				}
			}

			PanelSetItem = null;
			PanelCleaned = null;
			ItemIncreaseLevel = null;
		}

		public void SetCurrentTankView(Transform transform)
		{
			if (_currentTankView != null)
			{
				_currentTankView.DestroyGameObject();
			}

			_currentTankView = transform.ThrowIfNull();
			_currentTankView.SetPositionAndRotation(_tankPoint.position, _tankPoint.rotation);
		}

		private void NotifyItemClean()
		{
			PanelCleaned?.Invoke();
		}

		private void NotifyItemSet()
		{
			PanelSetItem?.Invoke();
		}

		private void NotifyItemIncreaseLevel(int level)
		{
			ItemIncreaseLevel?.Invoke(level);
		}
	}
}
