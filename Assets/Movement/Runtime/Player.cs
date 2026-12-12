using UnityEngine;

namespace Movement
{
    public sealed class Player : MonoBehaviour
    {
        #region Inspector Fields

        [SerializeField] private Controller2D m_controller;
        [SerializeField] private Input m_input;
        [SerializeField, Min(0f)] private float m_moveSpeed = 5f;
        [SerializeField, Min(0f)] private float m_jumpHeight = 2f;

        #endregion

        #region Fields

        private Vector2 _velocity;
        private Vector2 _jumpVelocity;

        private int _moveDirection;

        private Vector2 _previousGravity;

        #endregion

        public Vector2 Velocity => _velocity;

        private void OnValidate()
        {
            UpdateJumpVelocity();
        }
        private void Awake()
        {
            UpdateJumpVelocity();
        }
        private void Update()
        {
            UpdateJumpVelocity();
        }

        private void UpdateJumpVelocity()
        {
            if (_previousGravity == Physics2D.gravity) return;

            UpdateJumpVelocity_Internal();

            _previousGravity = Physics2D.gravity;
        }
        private void UpdateJumpVelocity_Internal()
        {
            _jumpVelocity = -Mathf.Sqrt(2f * m_jumpHeight / Physics2D.gravity.magnitude) * Physics2D.gravity;
        }

        private void OnEnable()
        {
            if (!m_input) return;

            m_input.Move += OnMove;
            m_input.Jump += OnJump;
        }
        private void OnDisable()
        {
            if (!m_input) return;

            m_input.Move -= OnMove;
            m_input.Jump -= OnJump;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            _velocity.x = _moveDirection * m_moveSpeed;

            _velocity += Physics2D.gravity * dt;

            m_controller.Move(ref _velocity, dt);
        }

        private void OnMove(int direction)
        {
            if (!m_controller) return;

            _moveDirection = direction;
        }
        private void OnJump()
        {
            if (!m_controller) return;

            var vj = Vector2.Dot(_velocity, _jumpVelocity) / _jumpVelocity.sqrMagnitude * _jumpVelocity;
            var vjp = _velocity - vj;

            _velocity = _jumpVelocity + vjp;
        }
    }
}
