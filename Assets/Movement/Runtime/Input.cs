using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public sealed class Input : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActions;

        private InputActionMap _locomotion;
        private InputAction _move;
        private InputAction _jump;

        public event Action<int> Move;
        public event Action Jump;

        private void Awake()
        {
            _locomotion = m_inputActions.FindActionMap("Locomotion");
            _move = _locomotion.FindAction("Move");
            _jump = _locomotion.FindAction("Jump");
        }

        private void OnEnable()
        {
            m_inputActions.Enable();

            _move.performed += OnMove;
            _move.canceled += OnMove;

            _jump.performed += OnJump;
        }
        private void OnDisable()
        {
            m_inputActions.Disable();

            _move.performed -= OnMove;
            _move.canceled -= OnMove;

            _jump.performed -= OnJump;
        }

        private void OnMove(InputAction.CallbackContext context) 
        {
            Move?.Invoke((int)context.ReadValue<float>());
        }
        private void OnJump(InputAction.CallbackContext context)
        {
            Jump?.Invoke();
        }
    }
}
