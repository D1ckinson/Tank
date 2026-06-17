using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	public class TankPanel : MonoBehaviour
	{
		[SerializeField] private Transform _itemPoint;
		[SerializeField] private Renderer _renderer;

		private Color _defaultColor;

		public event Action ItemSet;
		public event Action Cleaned;

		public MergeItem Item { get; private set; }
		public bool IsEmpty => Item == null;
		public Vector3 ItemPosition => _itemPoint.position;

		private void Awake()
		{
			_defaultColor = _renderer.material.color;
		}

		private void OnDestroy()
		{
			ItemSet = null;
			Cleaned = null;
		}

		public void SetItem(MergeItem mergeItem)
		{
			Item = mergeItem.ThrowIfNull();
			Item.transform.position = _itemPoint.position;

			ItemSet?.Invoke();
		}

		public void Clean()
		{
			Item = null;
			Cleaned?.Invoke();
		}

		public void Highlight(Color color)
		{
			SetColor(color);
		}

		public void ResetHighlight()
		{
			SetColor(_defaultColor);
		}

		private void SetColor(Color color)
		{
			_renderer.material.color = color;
		}
	}
}
