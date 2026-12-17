using System.Collections;
using UnityEngine;

namespace MetroPlatform
{
    public class SelfDestruction : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 0.25f;
        
        void Start()
        {
            StartCoroutine(DestroyItself(_lifeTime));
        }

        // Update is called once per frame
        private IEnumerator DestroyItself(float lifeTime)
        {
            yield return new WaitForSeconds(lifeTime);
            Destroy(gameObject);
        }
    }
}
