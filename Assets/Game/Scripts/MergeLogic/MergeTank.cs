using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class MergeTank : MonoBehaviour
	{
		private Transform _view;

		public event Action Merged;

		public int Level { get; private set; }

		public bool TryMerge(MergeTank mergeTank)
		{
			if (mergeTank.Level == Level)
			{
				Level++;
				Merged?.Invoke();

				return true;
			}

			return false;
		}

		public void SetView(Transform view)
		{
			if (_view != null)
			{
				_view.DestroyGameObject();
			}

			_view = view;
			_view.SetParent(transform);
			_view.transform.position = Vector3.zero;
		}
	}
}
