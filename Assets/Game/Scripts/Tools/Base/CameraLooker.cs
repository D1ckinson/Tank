using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public class CameraLooker : MonoBehaviour
    {
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void LateUpdate()
        {
            Vector3 lookPoint = new(transform.position.x, _camera.transform.position.y, _camera.transform.position.z);
            transform.LookAt(lookPoint);
        }
    }
}
