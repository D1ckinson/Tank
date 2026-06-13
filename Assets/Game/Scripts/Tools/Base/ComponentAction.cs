using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public static class ComponentAction
    {
        public static void Disable(this Component component)
        {
            if (component == null)
            {
                Debug.LogWarning("Null parameter", component);

                return;
            }

            component.gameObject.SetActive(false);
        }

        public static void Enable(this Component component)
        {
            if (component == null)
            {
                Debug.LogWarning("Null parameter", component);

                return;
            }

            component.gameObject.SetActive(true);
        }
    }
}
