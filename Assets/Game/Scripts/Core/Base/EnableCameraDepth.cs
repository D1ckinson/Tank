using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	[ExecuteInEditMode]
	public class EnableCameraDepth : MonoBehaviour
	{
		private void OnEnable()
		{
			Camera.main.depthTextureMode = DepthTextureMode.Depth;
		}

		private void OnDisable()
		{
			Camera.main.depthTextureMode = DepthTextureMode.None;
		}
	}
}
