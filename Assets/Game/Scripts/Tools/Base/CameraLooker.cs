using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
	public class CameraLooker : MonoBehaviour
	{
		[SerializeField] private Camera _camera;

		[SerializeField] private bool _ignoreCameraX = true;
		[SerializeField] private bool _ignoreCameraY = false;
		[SerializeField] private bool _ignoreCameraZ = false;

		private void Awake()
		{
			if (_camera == null)
			{
				_camera = Camera.main;
			}
		}

		private void LateUpdate()
		{
			if (_camera == null)
			{
				return;
			}

			Vector3 cameraPosition = _camera.transform.position;
			Vector3 position = transform.position;

			float targetX = _ignoreCameraX ? position.x : cameraPosition.x;
			float targetY = _ignoreCameraY ? position.y : cameraPosition.y;
			float targetZ = _ignoreCameraZ ? position.z : cameraPosition.z;

			Vector3 lookPoint = new(targetX, targetY, targetZ);
			transform.LookAt(lookPoint);
		}
	}
}
