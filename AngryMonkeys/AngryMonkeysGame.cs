using GameLib.Engine;
using GameLib.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AngryMonkeys;

public class AngryMonkeysGame() : Core("AngryMonkeys", 1700, 950)
{
    protected override void Initialize()
    {
        base.Initialize();
        ClearColor = new Color(81, 168, 90);
        
        CreateBackground();
        CreateGround();

        CreateShootableObstacles();
        CreateMonkeyCannon();
    }

    private static void CreateBackground()
    {
        var backgroundTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("background")).WithScale(1.7f).WithCenterOffset(new Vector2(0, -150)).Build(),
        ]);
        backgroundTemplate.Instantiate(new Vector2(Graphics.GraphicsDevice.Viewport.Width / 2, Graphics.GraphicsDevice.Viewport.Height / 2));
    }
    
    private static void CreateGround()
    {
        var groundTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood012")).WithScale(8.5f).Build(),
            // Todo: Add a BoxCollider with width 1870 and height 595
            new BoxCollider(1870, 595)
        ]);
        groundTemplate.Instantiate(new Vector2((float)Graphics.GraphicsDevice.Viewport.Width / 2, Graphics.GraphicsDevice.Viewport.Height + 100));
    }

    private void CreateShootableObstacles()
    {
        var woodObstacleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood016")).Build(),
            // Todo: add a rigidbody with mass 20
            new RigidBody(20),
            // Todo: add a boxCollider with width 70 and height 140
            new BoxCollider(70, 140)
        ]);
        var stoneObstacleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementStone017")).Build(),
            // Todo: add a rigidbody with mass 40
            new RigidBody(40),
            // Todo: add a boxCollider with width 70 and height 140
            new BoxCollider(70, 140)
        ]);
        var alienPinkTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Aliens/alienPink_round")).WithScale(0.8f).Build(),
            // Todo: add a rigidbody with mass 6
            new RigidBody(6),
            // Todo: add a circleCollider with radius 28
            new CircleCollider(28)
        ]);
        var woodenTriangleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood054")).Build(),
            // Todo: add a rigidbody with mass 10
            new RigidBody(10),
            // Todo: add a triangleCollider with the corners (-70, 35), (70, 35) and (0, -35)
            new TriangleCollider(new Vector2(-70, 35), new Vector2(0, -35), new Vector2(70, 35))
        ]);

        var baseY = Graphics.GraphicsDevice.Viewport.Height - 300;
        
        stoneObstacleTemplate.Instantiate(new Vector2(1000, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1140, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1280, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1420, baseY));
        
        woodObstacleTemplate.Instantiate(new Vector2(1350, baseY - 105), MathHelper.ToRadians(90));
        alienPinkTemplate.Instantiate(new Vector2(1210, baseY - 20));
        
        woodenTriangleTemplate.Instantiate(new Vector2(1070, baseY - 150), MathHelper.ToRadians(90));
    }
    
    private void CreateMonkeyCannon()
    {
        var flyingMonkeyTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Monkey")).WithScale(0.2f).Build(),
            // Todo: add a rigidbody with mass 50
            new RigidBody(50),
            // Todo: add a circleCollider with radius 26
            new CircleCollider(26)
        ]); 
        var monkeyTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Monkey")).WithScale(0.2f).Build(),
            new MonkeyController(Content, flyingMonkeyTemplate)
        ]);
        monkeyTemplate.Instantiate(new Vector2(200, Graphics.GraphicsDevice.Viewport.Height - 500));
    }
}