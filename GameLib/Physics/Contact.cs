using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class Contact
{
    public Collider[] Colliders { get; private set; } = new Collider[2];
    public Vector2 Normal { get; private set; }
    public Vector2 RelativeVelocity { get; set; }
    public float SeparatingVelocity { get; set; }
    public float Elasticity { get; private set; }
    public Vector2 ContactPoint { get; private set; }
    public Vector2 IncidentLeverArm { get;  private set; }
    public Vector2 ReferenceLeverArm { get;  private set; }

    public Contact(Vector2 normal, Vector2 contactPoint,Collider incidentCollider, Collider referenceCollider)
    {
        Colliders[0] = incidentCollider;
        Colliders[1] = referenceCollider;
        Normal = normal; 
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) / 2;
        ContactPoint = contactPoint;
        
        IncidentLeverArm = PhysicsWorld.PixelToMeter(contactPoint - incidentCollider.Position);
        ReferenceLeverArm = PhysicsWorld.PixelToMeter(contactPoint - referenceCollider.Position);
        
        var incidentLeverArmPerpendicular = new Vector2(-IncidentLeverArm.Y, IncidentLeverArm.X);
        var referenceLeverArmPerpendicular = new Vector2(-ReferenceLeverArm.Y, ReferenceLeverArm.X);
        
        var incidentAngularVelocity = incidentCollider.RigidBody?.AngularVelocity ?? 0f;
        var referenceAngularVelocity = referenceCollider.RigidBody?.AngularVelocity ?? 0f;
        
        var incidentVelocity = incidentCollider.RigidBody?.Velocity ?? Vector2.Zero;
        var referenceVelocity = referenceCollider.RigidBody?.Velocity ?? Vector2.Zero;
        
        var incidentContactVelocity = incidentVelocity + incidentAngularVelocity * incidentLeverArmPerpendicular;
        var referenceContactVelocity = referenceVelocity + referenceAngularVelocity * referenceLeverArmPerpendicular;

        RelativeVelocity = incidentContactVelocity - referenceContactVelocity;
        SeparatingVelocity = Vector2.Dot(Normal, RelativeVelocity);
    }
}