using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class CircleCollider : Collider
{
    public CircleCollider(float radius)
    {
        Radius = radius;
    }
    
    public float Radius { get; private set; }
    
    public override float InertiaFactor => 0.5f * Radius * Radius;

    public override BoundingBox GetAABB()
    {
        var maxX = Position.X + Radius;
        var maxY = Position.Y + Radius;
        var minX = Position.X - Radius;
        var minY = Position.Y - Radius;
        
        return new BoundingBox(minX, minY, maxX, maxY);
    }
}