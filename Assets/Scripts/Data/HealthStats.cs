using UnityEngine;

namespace MetroPlatform
{
    [CreateAssetMenu(fileName = "HealthStats", menuName = "Scriptable Objects/HealthStats")]
    public class HealthStats : ScriptableObject
    {
        public HealthBank MaxHealth;
        
    }
}
