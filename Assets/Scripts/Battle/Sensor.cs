using UnityEngine;
using UnityEngine.Events;

namespace MetroPlatform
{
    public class Sensor : DebuggableMonoBehaviour
    {
        [SerializeField] private Collider2D _collider;
        
        [SerializeField] private UnityEvent _activated;
        
        
        
        void Start()
        {
        
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(Debugging)
                Debug.Log("Player entered the Sensor zone");
            
            var damagable = other.GetComponent<IDamagable>();
            
            if (damagable != null)
            {
                if (Debugging)
                    Debug.Log($"Sensor damagable: {damagable.GetType().ToString()}");
            }
            _activated.Invoke();
        }
    }
}
