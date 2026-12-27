using System;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class Contact
{
    public Collider IncidentCollider { get; }
    public Collider ReferenceCollider { get; }
    
    public Vector2 Normal { get; }
    public float CollisionDepth { get; }
    public Vector2 Tangent { get; }
    public Vector2 RelativeVelocity { get; set; }
    public float SeparatingVelocity { get; set; }
    public float TargetVelocity { get; private set; }
    public float Elasticity { get; private set; }
    public float StaticFriction { get; private set; }
    public float DynamicFriction { get; private set; }
    public float AccumulatedNormalImpulse { get; set; } = 0f;
    public float AccumulatedTangentImpulse { get; set; } = 0f;
    
    public float RPerpIncDotN { get; }
    public float RPerpRefDotN { get; }
    public float RPerpIncDotT { get; }
    public float RPerpRefDotT { get; }
    public float EffectiveMassN { get; }
    public float EffectiveMassT { get; }

    private readonly Vector2 _rPerpIncident;
    private readonly Vector2 _rPerpReference;
    
    public Contact(Vector2 point, Vector2 normal, Collider incidentCollider, Collider referenceCollider, float collisionDepth)
    {
        IncidentCollider = incidentCollider;
        ReferenceCollider = referenceCollider;
        Normal = normal;
        CollisionDepth = PhysicsWorld.PixelToMeter(collisionDepth);
        Tangent = new Vector2(normal.Y, -normal.X);
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) * 0.5f;
        StaticFriction = (referenceCollider.StaticFriction + incidentCollider.StaticFriction) * 0.5f;
        DynamicFriction = (referenceCollider.DynamicFriction + incidentCollider.DynamicFriction) * 0.5f;

        var rIncident = PhysicsWorld.PixelToMeter(point - incidentCollider.Position); 
        _rPerpIncident = new Vector2(-rIncident.Y, rIncident.X);
        var rReference = PhysicsWorld.PixelToMeter(point - referenceCollider.Position);
        _rPerpReference = new Vector2(-rReference.Y, rReference.X);

        RPerpIncDotN = Vector2.Dot(_rPerpIncident, Normal);
        RPerpRefDotN = Vector2.Dot(_rPerpReference, Normal);
        RPerpIncDotT = Vector2.Dot(_rPerpIncident, Tangent);
        RPerpRefDotT = Vector2.Dot(_rPerpReference, Tangent);
        
        var invertedMassSum = (incidentCollider.RigidBody?.InvertedMass ?? 0) + (referenceCollider.RigidBody?.InvertedMass ?? 0);
        var invertedInertiaSumN = (incidentCollider.RigidBody?.InvertedInertia * RPerpIncDotN * RPerpIncDotN ?? 0) +
                                  (referenceCollider.RigidBody?.InvertedInertia * RPerpRefDotN * RPerpRefDotN ?? 0);
        EffectiveMassN = 1 / (invertedMassSum + invertedInertiaSumN);
        
        var invertedInertiaSumT = (incidentCollider.RigidBody?.InvertedInertia * RPerpIncDotT * RPerpIncDotT ?? 0) +
                                  (referenceCollider.RigidBody?.InvertedInertia * RPerpRefDotT * RPerpRefDotT ?? 0);
        EffectiveMassT = 1 / (invertedMassSum + invertedInertiaSumT);
        
        CalculateVelocities();
        TargetVelocity = -Elasticity * SeparatingVelocity;
    }

    public void CalculateVelocities()
    {
        var incidentVelocity = IncidentCollider.RigidBody?.Velocity ?? Vector2.Zero;
        var incidentAngularVelocity = IncidentCollider.RigidBody?.AngularVelocity ?? 0;
        var referenceVelocity = ReferenceCollider.RigidBody?.Velocity ?? Vector2.Zero;
        var referenceAngularVelocity = ReferenceCollider.RigidBody?.AngularVelocity ?? 0;
        RelativeVelocity = incidentVelocity + incidentAngularVelocity * _rPerpIncident - (referenceVelocity + referenceAngularVelocity * _rPerpReference);
        SeparatingVelocity = Vector2.Dot(Normal, RelativeVelocity);
    }

    public void CorrectTargetVelocity(float deltaTime)
    {
        var incidentAcceleration = IncidentCollider.RigidBody?.Acceleration ?? Vector2.Zero;
        var referenceAcceleration = ReferenceCollider.RigidBody?.Acceleration ?? Vector2.Zero;
        var relativeAcceleration = incidentAcceleration - referenceAcceleration;
        var separatingAcceleration = Vector2.Dot(relativeAcceleration, Normal);
        var accelerationVelocity = separatingAcceleration * deltaTime;

        if (accelerationVelocity < 0)
        {
            TargetVelocity += Elasticity * accelerationVelocity;
        }
        
        TargetVelocity = MathF.Max(0f, TargetVelocity);
    }
}