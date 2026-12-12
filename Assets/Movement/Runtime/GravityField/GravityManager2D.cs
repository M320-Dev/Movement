using System.Collections.Generic;
using UnityEngine;

namespace Movement
{
    public static class GravityManager2D 
    {
        private static readonly HashSet<GravityField2D> _gravityFields = new();

        internal static bool AddGravityField(GravityField2D gravityField) 
        {
            return _gravityFields.Add(gravityField);
        }
        internal static bool RemoveGravityField(GravityField2D gravityField)
        {
            return _gravityFields.Remove(gravityField);
        }

        public static Vector2 Evaluate(Vector2 position) 
        {
            Vector2 gravity = Vector2.zero;

            bool allZero = true;

            foreach (var gravityField in _gravityFields)
            {
                var g = gravityField.Evaluate(position);
                if (g != Vector2.zero) allZero = false;
                gravity += g;
            }

            if (allZero) return Physics2D.gravity;

            return gravity;
        }
    }
}
