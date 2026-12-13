using System;
using GameLib.Engine;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// Component that represents a gameobjects physical presence in the world.
/// Does not define size or bounds of the object. 
/// Handles Mass and Force Application.
/// </summary>
/// <param name="mass"></param>
public class RigidBody(float mass) : Component
{
    public Vector2 Velocity { get; set; } = Vector2.Zero;
    public Vector2 Force { get; private set; } = Vector2.Zero;
    public Vector2 Acceleration { get; private set; } = Vector2.Zero;

    public float Mass { get; } = mass;
    public float InvertedMass { get; } = 1 / mass;

    public float Inertia { get; private set; }
    public float AngularVelocity { get; set; } = 0f;
    public float AngularDrag { get; set; } = 0f;

    public void Update(float deltaTime)
    {
        Acceleration = Force / Mass;

        GameObject.Position = PositionFromKinematicEquation(deltaTime);
        Velocity = VelocityFromKinematicEquation(deltaTime);
        Force = Vector2.Zero;
        
        GameObject.Rotation += AngularVelocity * deltaTime;
        AngularVelocity *= MathF.Exp(-AngularDrag * deltaTime);
    }
    
    public void AddRotationImpulse(float impulse)
    {
        AngularVelocity += impulse / Inertia;
    }

    public void AddImpulse(Vector2 impulseDirection, float magnitude)
    {
        magnitude /= Mass;
        Velocity += impulseDirection * magnitude;
    }

    public void AddForce(Vector2 forceDirection, float magnitude)
    {
        AddForce(forceDirection * magnitude);
    }

    private void AddForce(Vector2 newtonForce)
    {
        Force += newtonForce;
    }

    private Vector2 PositionFromKinematicEquation(float deltaTime)
    {
        var acceleratedMoveDistance = 0.5f * Acceleration * deltaTime * deltaTime;
        var velocityMoveDistance = Velocity * deltaTime;
        return PhysicsWorld.MeterToPixel(acceleratedMoveDistance + velocityMoveDistance) + GameObject.Position;
    }

    private Vector2 VelocityFromKinematicEquation(float deltaTime)
    {
        return Velocity + Acceleration * deltaTime;
    }

    public override void Connect(GameObject gameObject)
    {
        PhysicsWorld.RigidBodies.Add(this);
        var collider = gameObject.GetComponent<Collider>();

        Inertia = Mass * collider.InertiaFactor / 10000f;
        
        base.Connect(gameObject);
    }

    public override void Destroy()
    {
        PhysicsWorld.RigidBodies.Remove(this);
    }
}