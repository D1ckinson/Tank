using System;
using Assets.Game.Scripts.Tanks;
using Assets.Scripts.Tools.Base;
using TMPro;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets.Game.Scripts.MergeLogic
{
	[RequireComponent(typeof(BoxCollider))]
	public class MergeItem : MonoBehaviour
	{
		[SerializeField] private TMP_Text _levelText;
		[SerializeField] private Transform _itemPoint;
		[SerializeField] private AudioSource _audio;
		[SerializeField] private MouseDragger _mouseDragger;
		[SerializeField] private ParticleSystem _effect;
		[SerializeField][Range(0.1f, 1f)] private float _modelScale = 0.5f;

		private Transform _model;
		private BoxCollider _collider;
		private TankPanel _tankPanel;
		private TankPanel _targetTankPanel;
		private Tank[] _tanks;

		public event Action<int> LevelRaised;

		public int TankLevel { get; private set; }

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
			_mouseDragger.DragStarted += OnDragStart;
			_mouseDragger.DragEnded += OnDragEnd;
		}

		private void OnDestroy()
		{
			if (_mouseDragger != null)
			{
				_mouseDragger.DragStarted -= OnDragStart;
				_mouseDragger.DragEnded -= OnDragEnd;
			}

			LevelRaised = null;
		}

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.TryGetComponent(out TankPanel tankPanel) == false)
			{
				return;
			}

			if (_targetTankPanel != null)
			{
				_targetTankPanel.ResetHighlight();
			}

			_targetTankPanel = tankPanel;

			Color color = _targetTankPanel.Item == null
				|| _targetTankPanel.Item.TankLevel == TankLevel
				? Color.green
				: Color.red;

			_targetTankPanel.Highlight(color);
		}

		public void Init(Tank[] tanks, int tankLevel, TankPanel tankPanel)
		{
			_tanks = tanks.ThrowIfNull();
			_tankPanel = tankPanel.ThrowIfNull();
			TankLevel = tankLevel.ThrowIfNegative();

			SetView();
		}

		private void LevelUp()
		{
			TankLevel++;

			SetView();
			_effect.Play();
			_audio.Play();

			LevelRaised?.Invoke(TankLevel);
		}

		private void SetView()
		{
			_levelText.SetText(TankLevel);

			if (_model != null)
			{
				_model.DestroyGameObject();
			}

			_model = _tanks.GetCyclic(TankLevel).Instantiate(_itemPoint).transform;
			_model.ScaleTo(_modelScale);
		}

		private void OnDragStart()
		{
			_collider.enabled = true;
			_targetTankPanel = _tankPanel;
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

			if (_targetTankPanel.Item.TankLevel == TankLevel)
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
