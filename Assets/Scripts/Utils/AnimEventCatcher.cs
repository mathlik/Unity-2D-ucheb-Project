using UnityEngine;

namespace MetroPlatform
{
    public class AnimEventCatcher : DebuggableMonoBehaviour
    {
        [SerializeField] private PlayerAttack _playerAttack;
        void Start()
        {
        
        }

        void AnimEvent()
        {
            _playerAttack.Attack();
        }
        
        void AnimFinished()
        {
            
        }
    }
}
