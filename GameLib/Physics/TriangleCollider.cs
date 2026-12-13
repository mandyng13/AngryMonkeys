using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class TriangleCollider(Vector2 A, Vector2 B, Vector2 C) : PolygonCollider
{
    public override float InertiaFactor
    {
        get
        {
            var a = (A - B).Length();
            var b = (B - C).Length();
            var c = (C - A).Length();
            
            return (a*a +  b*b + c*c) / 36f;
        }
    }
    
    public override Vector2[] GetCorners()
    {
        var rotatedA = Position + Vector2.Rotate(A, GameObject.Rotation);
        var rotatedB = Position + Vector2.Rotate(B, GameObject.Rotation);
        var rotatedC = Position + Vector2.Rotate(C, GameObject.Rotation);
        
        return [rotatedA, rotatedB, rotatedC];
    }
}