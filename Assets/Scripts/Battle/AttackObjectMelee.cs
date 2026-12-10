using System.Collections.Generic;
using UnityEngine;

namespace MetroPlatform
{
    [CreateAssetMenu(fileName = "AttackObjectMelee new", menuName = "Scriptable Objects/AttackObjectMelee")]
    public class AttackLogicMelee : DebuggableScriptableObject
    {
        [SerializeField] public float Damage = 5f;
        
        [HideInInspector] public int AnimAttackParamHash;
        [SerializeField] protected string AnimAttackName;

        private void OnValidate()
        {
            AnimAttackParamHash = Animator.StringToHash("AttackPunch");
        }
        
        public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance)
        {
            Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
            List<RaycastHit2D> raycastHits = new List<RaycastHit2D>();
                
            collider.Cast(castDir, contactFilter, raycastHits, distance);

            foreach (var hit in raycastHits)
            {
                ConditDebugLog($"PlayerAttack.Attack hit: {hit.transform.name}");
                if (hit.transform.TryGetComponent<IDamagable>(out IDamagable dmgTarget))
                {
                    dmgTarget.ReceiveDamage(Damage );
                }
            }
        }
    }
}
