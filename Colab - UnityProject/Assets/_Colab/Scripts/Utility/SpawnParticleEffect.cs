using Mirror;
using UnityEngine;

namespace _Colab.Scripts.Utility
{
    public class SpawnParticleEffect : MonoBehaviour
    {
        private ParticleSystem ps;

        private void Start()
        {
            ps = GetComponent<ParticleSystem>();
            if (ps == null)
            {
                Debug.LogWarning("No ParticleSystem found on this GameObject. It will not be destroyed.");
                return;
            }
        }

        private void Update()
        {
            if (ps && !ps.IsAlive(true))
            {
                Destroy(gameObject);
            }
        }
    }
}
