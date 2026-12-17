using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

namespace MetroPlatform
{
    public class Spikes : DebuggableMonoBehaviour
    {
        [SerializeField] private float _damage = 10f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
        
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(Debugging)
                Debug.Log("Player entered the trigger zone");
            
            var damagable = other.GetComponent<IDamagable>();
            
            if (damagable != null)
            {
                if(Debugging)
                    Debug.Log($"Spikes damagable: {damagable.GetType().ToString()}");
                
                damagable.ReceiveDamage(_damage);
            }
        }
    }
}
