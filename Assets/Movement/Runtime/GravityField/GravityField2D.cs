using UnityEngine;

namespace Movement
{
    public abstract class GravityField2D : MonoBehaviour, IGravityField2D
    {
        protected virtual void Awake() 
        {
            GravityManager2D.AddGravityField(this);
        }
        protected virtual void OnDestroy()
        {
            GravityManager2D.RemoveGravityField(this);
        }

        public abstract Vector2 Evaluate(Vector2 position);
    }
}
