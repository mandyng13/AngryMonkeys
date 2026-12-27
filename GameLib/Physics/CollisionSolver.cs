using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    private const float BaumgarteFactor = 0.2f;
    
    public static void ResolveCollisions(List<Collider> activeColliders, float deltaTime)
    {
        var contacts = CollisionDetection.FindCollisions(activeColliders);
        foreach (var contact in contacts)
        {
            contact.CorrectTargetVelocity(deltaTime);
            contact.IncidentCollider.TriggerCollisionWith(contact.ReferenceCollider);
            contact.ReferenceCollider.TriggerCollisionWith(contact.IncidentCollider);
        }

        for (var i = 0; i < 8; i++)
        {
            foreach (var contact in contacts)
            {
                contact.CalculateVelocities();
                ResolveContact(contact, deltaTime);
            }
        }
    }

    private static void ResolveContact(Contact contact,  float deltaTime)
    {
        var baumgarteCorrection = BaumgarteFactor * contact.CollisionDepth / deltaTime;
        var deltaNormalImpulse = (contact.TargetVelocity - contact.SeparatingVelocity + baumgarteCorrection) * contact.EffectiveMassN;
        var oldNormalImpulse = contact.AccumulatedNormalImpulse;
        contact.AccumulatedNormalImpulse = MathF.Max(0, oldNormalImpulse + deltaNormalImpulse);
        var normalImpulseMagnitude = contact.AccumulatedNormalImpulse - oldNormalImpulse;
        
        ApplyImpulses(contact, normalImpulseMagnitude, contact.Normal, contact.RPerpIncDotN, contact.RPerpRefDotN);
        
        contact.CalculateVelocities();
        
        var deltaTangentImpulse = - Vector2.Dot(contact.RelativeVelocity, contact.Tangent) * contact.EffectiveMassT;
        var oldTangentImpulse = contact.AccumulatedTangentImpulse;
        var candidateImpulse = oldTangentImpulse + deltaTangentImpulse;
        var maxStaticFriction = contact.AccumulatedNormalImpulse * contact.StaticFriction;

        if (MathF.Abs(candidateImpulse) <= maxStaticFriction)
        {
            contact.AccumulatedTangentImpulse = candidateImpulse;
        }
        else
        {
            var maxDynamicFriction = contact.AccumulatedNormalImpulse * contact.DynamicFriction;
            contact.AccumulatedTangentImpulse = Math.Clamp(candidateImpulse, -maxDynamicFriction, maxDynamicFriction);
        }
        
        var frictionImpulseMagnitude =  contact.AccumulatedTangentImpulse - oldTangentImpulse;
        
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