using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public class Follower : MonoBehaviour
    {
        private bool _isFlat = false;
        private Transform _target;

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 position = _target.position;

            if (_isFlat)
            {
                position.y = transform.position.y;
            }

            transform.position = position;
        }

        public void Follow(Transform target)
        {
            _target = target.ThrowIfNull();
            _isFlat = false;
        }

        public void FollowFlat(Transform target)
        {
            _target = target.ThrowIfNull();
            _isFlat = true;
        }
    }
}
