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
            if (contact.SeparatingVelocity > 0 )
                continue;
            
            contact.Colliders[0].TriggerCollisionWith(contact.Colliders[1]);
            contact.Colliders[1].TriggerCollisionWith(contact.Colliders[0]);
            ResolveContact(contact);
        }
    }

    private static void ResolveContact(Contact contact)
    {
        var incidentRigidbody = contact.Colliders[0].RigidBody;
        var referenceRigidbody = contact.Colliders[1].RigidBody;
        
        var incidentLeverArmPerpendicular = new Vector2(-contact.IncidentLeverArm.Y, contact.IncidentLeverArm.X);
        var referenceLeverArmPerpendicular = new Vector2(-contact.ReferenceLeverArm.Y, contact.ReferenceLeverArm.X);
        
        var rotationalIncident = incidentRigidbody == null
            ? 0f
            : MathF.Pow(Vector2.Dot(incidentLeverArmPerpendicular, contact.Normal), 2) / incidentRigidbody.Inertia;
        var rotationalReference = referenceRigidbody == null
            ? 0f
            : MathF.Pow(Vector2.Dot(referenceLeverArmPerpendicular, contact.Normal), 2) / referenceRigidbody.Inertia;
        
        var invertedMassSum = (incidentRigidbody?.InvertedMass ?? 0) + (referenceRigidbody?.InvertedMass ?? 0);
        var impulseMagnitude = -(1 + contact.Elasticity) * Vector2.Dot(contact.Normal, contact.RelativeVelocity) /
                               (invertedMassSum + rotationalIncident + rotationalReference);
        
        incidentRigidbody?.AddImpulse(contact.Normal, impulseMagnitude);
        referenceRigidbody?.AddImpulse(-contact.Normal, impulseMagnitude);
        
        incidentRigidbody?.AddRotationImpulse(impulseMagnitude * Vector2.Dot(incidentLeverArmPerpendicular, contact.Normal));
        referenceRigidbody?.AddRotationImpulse(-impulseMagnitude * Vector2.Dot(referenceLeverArmPerpendicular, contact.Normal));
        
        var incidentVelocity = incidentRigidbody?.Velocity ?? Vector2.Zero;
        var referenceVelocity = referenceRigidbody?.Velocity ?? Vector2.Zero;

        var incidentAngularVelocity = incidentRigidbody?.AngularVelocity ?? 0f;
        var referenceAngularVelocity = referenceRigidbody?.AngularVelocity ?? 0f;

        var incidentContactVelocity = incidentVelocity + incidentAngularVelocity * incidentLeverArmPerpendicular;
        var referenceContactVelocity = referenceVelocity + referenceAngularVelocity * referenceLeverArmPerpendicular;

        var relativeVelocity = incidentContactVelocity - referenceContactVelocity;
        
        var tangent = relativeVelocity - Vector2.Dot(relativeVelocity, contact.Normal) * contact.Normal;
        
        if (tangent.LengthSquared() == 0f)
            return;

        tangent.Normalize();
        
        var tangentRotationalIncident = incidentRigidbody == null
            ? 0f
            : MathF.Pow(Vector2.Dot(incidentLeverArmPerpendicular, tangent), 2) / incidentRigidbody.Inertia;
        var tangentRotationalReference = referenceRigidbody == null
            ? 0f
            : MathF.Pow(Vector2.Dot(referenceLeverArmPerpendicular, tangent), 2) / referenceRigidbody.Inertia;
        
        var tangentImpulseMagnitude = -Vector2.Dot(relativeVelocity, tangent) /
                                      (invertedMassSum + tangentRotationalIncident + tangentRotationalReference);
        
        var staticFriction = (contact.Colliders[0].StaticFriction + contact.Colliders[1].StaticFriction) / 2f;
        var dynamicFriction = (contact.Colliders[0].DynamicFriction + contact.Colliders[1].DynamicFriction) / 2f;
        
        if (MathF.Abs(tangentImpulseMagnitude) > staticFriction * impulseMagnitude)
        {
            tangentImpulseMagnitude = -dynamicFriction * impulseMagnitude;
        }
        
        incidentRigidbody?.AddImpulse(tangent, tangentImpulseMagnitude);
        referenceRigidbody?.AddImpulse(-tangent, tangentImpulseMagnitude);
        
        incidentRigidbody?.AddRotationImpulse(tangentImpulseMagnitude * Vector2.Dot(incidentLeverArmPerpendicular, tangent));

        referenceRigidbody?.AddRotationImpulse(-tangentImpulseMagnitude * Vector2.Dot(referenceLeverArmPerpendicular, tangent));
    }
}