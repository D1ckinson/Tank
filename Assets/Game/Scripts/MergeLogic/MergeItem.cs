using System;
using Assets.Game.Scripts.Core.Base;
using Assets.Scripts.Tools.Base;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	[RequireComponent(typeof(BoxCollider))]
	public class MergeItem : MonoBehaviour
	{
		[SerializeField] private TMP_Text _levelText;
		[SerializeField] private Transform _itemPoint;
		[SerializeField] private MouseDragger _mouseDragger;
		[SerializeField][Range(0.1f, 1f)] private float _modelScale = 0.5f;

		private Transform _model;
		private BoxCollider _collider;
		private TankPanel _tankPanel;
		private TankPanel _targetTankPanel;
		private int _tankLevel;
		private Tank[] _tanks;

#if UNITY_EDITOR
		private void OnValidate()
		{
			Collider collider = GetComponent<BoxCollider>();

			if (collider.isTrigger)
			{
				return;
			}

			collider.isTrigger = true;
			EditorUtility.SetDirty(collider);
		}
#endif

		private void Awake()
		{
			_collider = GetComponent<BoxCollider>();
			_collider.enabled = false;
		}

		private void Start()
		{
			_mouseDragger.OnDragStart += OnDragStart;
			_mouseDragger.OnDragEnd += OnDragEnd;
		}

		private void OnDestroy()
		{
			if (_mouseDragger != null)
			{
				_mouseDragger.OnDragStart -= OnDragStart;
				_mouseDragger.OnDragEnd -= OnDragEnd;
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.TryGetComponent(out TankPanel tankPanel) == false)
			{
				return;
			}

			_targetTankPanel = tankPanel;

			Color color = _targetTankPanel.Item == null
				|| _targetTankPanel.Item._tankLevel == _tankLevel
				? Color.green
				: Color.red;

			_targetTankPanel.Highlight(color);
		}

		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.TryGetComponent(out TankPanel tankPanel))
			{
				tankPanel.ResetHighlight();
			}
		}

		public void Init(Tank[] tanks, int tankLevel, TankPanel tankPanel)
		{
			_tanks = tanks.ThrowIfNull();
			_tankPanel = tankPanel.ThrowIfNull();
			_tankLevel = tankLevel.ThrowIfNegative();

			SetView();
		}

		private void LevelUp()
		{
			_tankLevel++;

			SetView();
		}

		private void SetView()
		{
			_levelText.SetText(_tankLevel);

			if (_model != null)
			{
				_model.DestroyGameObject();
			}

			_model = _tanks[_tankLevel % _tanks.Length].Instantiate(_itemPoint).transform;
			_model.ScaleTo(_modelScale);
		}

		private void OnDragStart()
		{
			_collider.enabled = true;
		}

		private void OnDragEnd()
		{
			_targetTankPanel.ResetHighlight();
			_collider.enabled = false;

			if (_targetTankPanel == _tankPanel)
			{
				transform.position = _tankPanel.ItemPosition;

				return;
			}

			if (_targetTankPanel.IsEmpty)
			{
				_tankPanel.Clean();
				_tankPanel = _targetTankPanel;
				_targetTankPanel.SetItem(this);

				return;
			}

			if (_targetTankPanel.Item._tankLevel == _tankLevel)
			{
				_tankPanel.Clean();
				_targetTankPanel.Item.LevelUp();
				this.DestroyGameObject();

				return;
			}

			transform.position = _tankPanel.ItemPosition;
		}
	}
}
