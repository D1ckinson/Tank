using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergePanel : MonoBehaviour
	{
		[field: SerializeField] public Transform TankPoint { get; private set; }
		[field: SerializeField] public TankPanel[] Panels { get; private set; }

		public event Action PanelFreed;

		private void Awake()
		{
			Panels.ForEach(panel => panel.OnClean += Notify);
		}

		private void OnDestroy()
		{
			foreach (TankPanel panel in Panels)
			{
				if (panel != null)
				{
					panel.OnClean -= Notify;
				}
			}

			PanelFreed = null;
		}

		private void Notify()
		{
			PanelFreed?.Invoke();
		}
	}
}
