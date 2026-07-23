using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	[ExecuteInEditMode]
	public class EnableCameraDepth : MonoBehaviour
	{
		private Camera _camera;

		private void Start()
		{
			_camera = Camera.main;
		}

		private void OnEnable()
		{
			if (_camera != null)
			{
				Camera.main.depthTextureMode = DepthTextureMode.Depth;
			}
		}

		private void OnDisable()
		{
			if (_camera != null)
			{
				Camera.main.depthTextureMode = DepthTextureMode.None;
			}
		}
	}
}
