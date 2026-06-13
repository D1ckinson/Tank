using UnityEngine;

namespace Assets.Scripts.Tools.Base
{
    public class ParticleSystemAutoDisable : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;

        private void Update()
        {
            if (_particleSystem.isPlaying == false)
            {
                this.SetActive(false);
            }
        }
    }
}
