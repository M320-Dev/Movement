using UnityEngine;

namespace Movement
{
    public sealed class CircleGravityField2D : GravityField2D
    {
        #region Inspector Fields

        [SerializeField, Min(1e-6f)] private float m_range = 10f;
        [SerializeField] private AnimationCurve m_curve;

        [Header("Gizmos")]
        [SerializeField] private bool m_drawRange = true;
        [SerializeField] private Color m_rangeColor = Color.white;

        #endregion

        public override Vector2 Evaluate(Vector2 position) 
        {
            var delta = position - (Vector2)transform.position;
            var sqrMagnitude = delta.sqrMagnitude;

            if (sqrMagnitude > m_range * m_range) return Vector2.zero;

            return m_curve.Evaluate(Mathf.Sqrt(sqrMagnitude) / m_range) * delta.normalized;
        }

        private void OnDrawGizmos()
        {
            DrawRange();
        }

        private void DrawRange() 
        {
            if (!m_drawRange) return;

            Gizmos.color = m_rangeColor;

            Gizmos.DrawWireSphere(transform.position, m_range);
        }
    }
}
