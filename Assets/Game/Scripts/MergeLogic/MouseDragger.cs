using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Assets.Game.Scripts.MergeLogic
{
	[RequireComponent(typeof(BoxCollider))]
	public class MouseDragger : MonoBehaviour
	{
		[SerializeField] private Transform _parent;

		private Camera _mainCamera;
		private Plane _plane;
		private Vector3 _offset = new(0f, 2f, 0f);
		private Collider _collider;

		public event Action OnDragStart;
		public event Action OnDragEnd;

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
		}

		private void Start()
		{
			_mainCamera = Camera.main;
		}

		private void OnDestroy()
		{
			OnDragStart = null;
			OnDragEnd = null;
		}

		private void OnMouseDown()
		{
			_plane = new(Vector3.up, transform.position);
			_collider.enabled = false;
			OnDragStart?.Invoke();
		}

		private void OnMouseDrag()
		{
			Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

			if (_plane.Raycast(ray, out float distance))
			{
				Vector3 position = ray.GetPoint(distance);

				_parent.position = position + _offset;
			}
		}

		private void OnMouseUp()
		{
			_collider.enabled = true;
			OnDragEnd?.Invoke();
		}
	}
}
