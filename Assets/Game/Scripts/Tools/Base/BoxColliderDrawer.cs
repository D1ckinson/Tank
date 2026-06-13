using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public class BoxColliderDrawer : MonoBehaviour
    {
        [SerializeField] private Color _color = Color.red;

        private void OnDrawGizmos()
        {
            if (TryGetComponent(out BoxCollider collider))
            {
                Gizmos.color = _color;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(collider.center, collider.size);
            }
        }
    }
}
