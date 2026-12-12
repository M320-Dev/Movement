using UnityEditor;
using UnityEngine;

namespace Movement
{
    [RequireComponent(typeof(CustomCollider2D))]
    public sealed class Controller2D : MonoBehaviour
    {
        #region Inspector Fields

        [SerializeField] private Collider2D m_collider;
        [SerializeField] private LayerMask m_collisionMask = 1;
        [SerializeField, Range(1e-6f, 0.1f)] private float m_skinWidth = 0.01f;
        [SerializeField, Range(1e-6f, 0.1f)] private float m_contactDistance = 0.01f;
        [SerializeField, Range(0f, 45f)] private float m_maxSlopeAngle = 45f;
        [SerializeField, Range(0f, 1f)] private float m_bounciness;
        [SerializeField, Min(0f)] private float m_friction = 0.5f;
        [SerializeField, Min(1)] private int m_maxIterations = 8;

        #endregion

        #region Fields

        private readonly RaycastHit2D[] _hitBuffer = new RaycastHit2D[16];

        private CustomCollider2D _skinCollider;

        private ContactFilter2D _collisionFilter;
        private ControllerContactInfo _contactInfo;

        private float _maxSlopeDot;

        private uint _previousShapeHash;
        private float _previousSkinWidth = -1f;
        private float _previousMaxSlopeAngle = -1f;

        #endregion

        #region Properties

        public Vector2 Position
        {
            get => transform.position;
            private set => transform.position = new(value.x, value.y, transform.position.z);
        }

        public ControllerContactInfo ContactInfo => _contactInfo;

        #endregion

        private void OnValidate()
        {
            GetSkinCollider();

            UpdateSkinCollider();
            UpdateMaxSlopeDot();
        }
        private void Awake()
        {
            GetSkinCollider();

            UpdateSkinCollider();
            UpdateMaxSlopeDot();

            SetupCollisionFilter();

            UpdateContactInfo();
        }

        private void SetupCollisionFilter()
        {
            _collisionFilter = new()
            {
                useLayerMask = true,
                layerMask = m_collisionMask,
                useTriggers = false
            };
        }

        #region Move

        public void Move(ref Vector2 velocity, float dt)
        {
            UpdateSkinCollider();
            UpdateMaxSlopeDot();

            Move_Internal(ref velocity, dt);

            UpdateContactInfo();
        }
        private void Move_Internal(ref Vector2 velocity, float dt) 
        {
            float remainingTime = dt;

            for (int i = 0; i < m_maxIterations; i++)
            {
                if (remainingTime <= 0f) break;

                float speed = velocity.magnitude;
                if (speed <= 1e-6f) break;

                Vector2 direction = velocity / speed;
                float distance = speed * remainingTime;

                if (!TryGetHit(direction, distance, out var hit))
                {
                    Displace(direction * distance);
                    break;
                }


                float hitDistance = Mathf.Clamp(hit.distance, 0f, distance);

                Displace(direction * hitDistance);

                remainingTime -= hitDistance / speed;

                ResolveVelocity(ref velocity, hit.normal);
            }
        }

        #endregion

        #region Contact Info

        private void UpdateContactInfo()
        {
            _contactInfo.Reset();

            _contactInfo.IsGrounded = IsContacted(Vector2.down);
            _contactInfo.IsCeilinged = IsContacted(Vector2.up);
            _contactInfo.IsWalledLeft = IsContacted(Vector2.left);
            _contactInfo.IsWalledRight = IsContacted(Vector2.right);
        }
        private bool IsContacted(Vector2 direction)
        {
            return TryGetHit(direction, m_contactDistance, out var hit)
                && -Vector2.Dot(direction, hit.normal) >= _maxSlopeDot;
        }
        private void UpdateMaxSlopeDot()
        {
            if (_previousMaxSlopeAngle == m_maxSlopeAngle) return;

            UpdateMaxSlopeDot_Internal();

            _previousMaxSlopeAngle = m_maxSlopeAngle;
        }
        private void UpdateMaxSlopeDot_Internal()
        {
            _maxSlopeDot = Mathf.Cos(m_maxSlopeAngle * Mathf.Deg2Rad);
        }

        #endregion

        #region Skin Collider

        private void GetSkinCollider()
        {
            if (!_skinCollider) _skinCollider = GetComponent<CustomCollider2D>();

            _skinCollider.isTrigger = true;
        }

        private void UpdateSkinCollider()
        {
            if (!_skinCollider || !m_collider) return;

            uint shapeHash = m_collider.GetShapeHash();

            if (_previousShapeHash == shapeHash &&
                _previousSkinWidth == m_skinWidth) return;

            UpdateSkinCollider_Internal();

            _previousShapeHash = shapeHash;
            _previousSkinWidth = m_skinWidth;
        }
        private void UpdateSkinCollider_Internal()
        {
            PhysicsShapeGroup2D shapeGroup = new();
            int count = m_collider.GetShapes(shapeGroup);
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                var shape = shapeGroup.GetShape(i);

                shapeGroup.SetShapeRadius(i, shape.radius + m_skinWidth);
            }

            _skinCollider.SetCustomShapes(shapeGroup);
        }

        #endregion

        #region Miscellaneous Helpers

        // Get min distance hit.
        private bool TryGetHit(Vector2 direction, float distance, out RaycastHit2D hit)
        {
            int count = _skinCollider.Cast(direction, _collisionFilter, _hitBuffer, distance);
            float nearestDistance = float.PositiveInfinity;
            hit = default;

            for (int i = 0; i < count; i++)
            {
                var candidateHit = _hitBuffer[i];

                if (candidateHit.collider == m_collider) continue;
                if (candidateHit.collider.isTrigger) continue;
                if (Vector2.Dot(direction, candidateHit.normal) >= -1e-6f) continue;
                if (candidateHit.distance >= nearestDistance) continue;

                nearestDistance = candidateHit.distance;
                hit = candidateHit;
            }

            return hit.collider != null;
        }

        private void Displace(Vector2 displacement)
        {
            Position += displacement;
            Physics2D.SyncTransforms();
        }

        private void ResolveVelocity(ref Vector2 velocity, Vector2 normal)
        {
            float dot = Vector2.Dot(velocity, normal);
            if (dot >= 0f) return;

            Vector2 normalVelocity = dot * normal;
            Vector2 tangentVelocity = velocity - normalVelocity;

            float normalCorrection = -(1f + m_bounciness) * dot;

            float frictionCorrection = Mathf.Min(tangentVelocity.magnitude, m_friction * normalCorrection);

            velocity += normalCorrection * normal;
            velocity -= frictionCorrection * tangentVelocity.normalized;
        }

        #endregion
    }

    public struct ControllerContactInfo
    {
        public bool IsGrounded { get; internal set; }
        public bool IsCeilinged { get; internal set; }
        public bool IsWalledLeft { get; internal set; }
        public bool IsWalledRight { get; internal set; }

        public void Reset()
        {
            IsGrounded = false;
            IsCeilinged = false;
            IsWalledLeft = false;
            IsWalledRight = false;
        }
    }
}