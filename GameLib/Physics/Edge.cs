using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public struct Edge 
{
    public Vector2[] Corners;
    public Vector2 Normal;

    public Edge(Vector2 corner1, Vector2 corner2)
    {
        Corners = new Vector2[2];
        Corners[0] = corner1;
        Corners[1] = corner2;
        var tangent = Vector2.Normalize(corner2 - corner1);
        Normal = new Vector2(tangent.Y, -tangent.X);
    }
}