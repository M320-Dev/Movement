using UnityEngine;

namespace Movement
{
    public interface IGravityField2D 
    {
        Vector2 Evaluate(Vector2 position);
    }
}
