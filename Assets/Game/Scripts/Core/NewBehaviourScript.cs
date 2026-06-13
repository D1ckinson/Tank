using Assets.Game.Scripts.Core;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NewBehaviourScript : MonoBehaviour
{
	private Camera _mainCamera;
	private Plane _plane;
	private Vector3 _offset = new(0f, 2f, 0f);
	private Collider _collider;

	private void Awake()
	{
		_collider = GetComponent<Collider>();
		GameDataHolder a = FindObjectOfType<GameDataHolder>();
		
	}

	private void Start()
	{
		_mainCamera = Camera.main;
	}

	private void OnMouseDown()
	{
		_plane = new(Vector3.up, transform.position);
		_collider.enabled = false;
	}

	private void OnMouseDrag()
	{
		Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

		if (_plane.Raycast(ray, out float distance))
		{
			Vector3 position = ray.GetPoint(distance);

			transform.position = position + _offset;
		}
	}

	private void OnMouseUp()
	{
		transform.position -= _offset;
		_collider.enabled = true;
	}
}
