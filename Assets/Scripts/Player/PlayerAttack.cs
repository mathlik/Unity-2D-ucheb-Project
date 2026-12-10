using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroPlatform
{
    public class PlayerAttack : DebuggableMonoBehaviour
    {
        [SerializeField] private float _distance = 0.5f;
        
        
        [SerializeField] private ContactFilter2D _contactFilter = new ContactFilter2D();
        
        [Header("Refs")]
        [SerializeField] private Collider2D _collider;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Animator _animator;
        [SerializeField] private AttackLogicMelee _attackLogicMelee;
        
        //Input
        private bool _inputAttack => _playerInput.InputAttack;
        
        
        void Awake()
        {
            if (_playerInput == null)
                _playerInput = GetComponentInParent<PlayerInput>();
        }

        
        void Update()
        {
            if (_inputAttack)
            {
                _animator.SetTrigger(_attackLogicMelee.AnimAttackParamHash);
            }
        }
        
        public void Attack()
        {
            _attackLogicMelee.Attack(_collider, _contactFilter, _distance);
        }
    }
}
