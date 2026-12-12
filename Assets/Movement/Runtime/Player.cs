using UnityEngine;

namespace Movement
{
    public sealed class Player : GravityBody2D
    {
        #region Inspector Fields

        [SerializeField] private Controller2D m_controller;
        [SerializeField] private Input m_input;
        [SerializeField, Min(0f)] private float m_moveSpeed = 5f;
        [SerializeField, Min(0f)] private float m_jumpHeight = 2f;

        #endregion

        #region Fields

        private Vector2 _velocity;
        private float _jumpSpeed;

        private int _moveDirection;

        private Vector2 _previousGravity;

        #endregion

        public Vector2 Velocity => _velocity;

        private void OnValidate()
        {
            UpdateJumpSpeed();
        }
        private void Awake()
        {
            UpdateJumpSpeed();

            _velocity = 10f * Vector2.zero;
        }
        private void Update()
        {
            UpdateJumpSpeed();
            UpdateAngle();
        }

        private void UpdateJumpSpeed()
        {
            if (_previousGravity == Physics2D.gravity) return;

            UpdateJumpSpeed_Internal();

            _previousGravity = Physics2D.gravity;
        }
        private void UpdateJumpSpeed_Internal()
        {
            _jumpSpeed = Physics2D.gravity != Vector2.zero 
                ? Mathf.Sqrt(2f * Physics2D.gravity.magnitude * m_jumpHeight)
                : 0f;
        }

        private void UpdateAngle() 
        {
            Vector2 right = Right;
            float angle = Mathf.Atan2(right.y, right.x) * Mathf.Rad2Deg;
            transform.eulerAngles = new(transform.eulerAngles.x, transform.eulerAngles.y, angle);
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

            _velocity = _moveDirection * m_moveSpeed * Right + Vector2.Dot(_velocity, Up) * Up;

            _velocity += Gravity * dt;

            m_controller.Move(ref _velocity, dt);
        }

        private void OnMove(int direction)
        {
            if (!m_controller) return;

            _moveDirection = direction;
        }
        private void OnJump()
        {
            if (!m_controller || !m_controller.ContactInfo.IsGrounded) return;

            _velocity = _jumpSpeed * Up + Vector2.Dot(_velocity, Right) * Right;
        }
    }
}
