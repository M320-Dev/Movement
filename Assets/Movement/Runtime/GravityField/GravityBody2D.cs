using UnityEngine;

namespace Movement
{
    public abstract class GravityBody2D : MonoBehaviour
    {
        public Vector2 Gravity => GravityManager2D.Evaluate(transform.position);

        public Vector2 Down => Gravity.normalized;
        public Vector2 Right => Vector2.Perpendicular(Down);
        public Vector2 Up => -Down;
        public Vector2 Left => -Right;
    }
}
