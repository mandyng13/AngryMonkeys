using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    public static void ResolveCollisions(List<Collider> activeColliders)
    {
        var contacts = CollisionDetection.FindCollisions(activeColliders);
        foreach (var contact in contacts)
        {
            contact.CalculateVelocities();
            
            if (contact.SeparatingVelocity > 0 )
                continue;
            
            contact.IncidentCollider.TriggerCollisionWith(contact.ReferenceCollider);
            contact.ReferenceCollider.TriggerCollisionWith(contact.IncidentCollider);
            ResolveContact(contact);
        }
    }

    private static void ResolveContact(Contact contact)
    {
        var normalImpulseMagnitude = -(1 + contact.Elasticity) * contact.SeparatingVelocity * contact.EffectiveMassN;
        
        ApplyImpulses(contact, normalImpulseMagnitude, contact.Normal, contact.RPerpIncDotN, contact.RPerpRefDotN);
        
        contact.CalculateVelocities();
        
        var frictionImpulseMagnitude = - Vector2.Dot(contact.RelativeVelocity, contact.Tangent) * contact.EffectiveMassT;
        
        if (MathF.Abs(frictionImpulseMagnitude) > normalImpulseMagnitude * contact.StaticFriction)
        {
            frictionImpulseMagnitude = MathF.Sign(frictionImpulseMagnitude) * normalImpulseMagnitude * contact.DynamicFriction;
        }
        
        ApplyImpulses(contact, frictionImpulseMagnitude, contact.Tangent, contact.RPerpIncDotT, contact.RPerpRefDotT);
    }

    private static void ApplyImpulses(Contact contact, float magnitude, Vector2 dir, float rPerpIncDotDir,
        float rPerpRefDotDir)
    {
        contact.IncidentCollider.RigidBody?.AddImpulse(dir, magnitude);
        contact.IncidentCollider.RigidBody?.AddRotationImpulse(magnitude * rPerpIncDotDir);
        contact.ReferenceCollider.RigidBody?.AddImpulse(dir, -magnitude);
        contact.ReferenceCollider.RigidBody?.AddRotationImpulse(-magnitude * rPerpRefDotDir);
    }
}