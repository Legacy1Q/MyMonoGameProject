using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace MyMonoGameProject;

public class Player
{
    private Texture2D[] idleFrames;
    private Texture2D[] walkFrames;
    private Texture2D[] jumpFrames;
    private Vector2 position;
    private float speed = 200f;

    private int width;
    private int height;

    private int screenWidth;
    private int screenHeight;

    private int currentFrame = 0;
    private int totalFrames;

    private double animationTimer = 0;
    private double animationInterval = 0.15;

    private bool isMoving = false;

    private bool isJumping = false;
    private float jumpOffset = 0f;
    private float jumpVelocity = 0f;
    private float gravity = 900f;
    private float jumpStrength = -350f;

    private KeyboardState previousKeyboard;

    private SpriteEffects spriteEffect = SpriteEffects.None;

    public Player(Texture2D[] idleFrames, Texture2D[] walkFrames, Texture2D[] jumpFrames, Vector2 startPosition, int screenWidth, int screenHeight)
    {   
        this.idleFrames = idleFrames;
        this.walkFrames = walkFrames;
        this.jumpFrames = jumpFrames;
        position = startPosition;

        totalFrames = idleFrames.Length;

        float scale = 0.07f;
        width = (int)(idleFrames[0].Width * scale);
        height = (int)(idleFrames[0].Height * scale);

        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
    }

    public void Update(GameTime gameTime, List<Rectangle> walls)
    {
       Movement(gameTime, walls);
       Jump(gameTime, walls);
       Animate(gameTime);

       previousKeyboard = Keyboard.GetState();
    }

    public void Movement(GameTime gameTime, List<Rectangle> walls)
    {
        KeyboardState keyboard = Keyboard.GetState();

        Vector2 direction = Vector2.Zero;

        if (keyboard.IsKeyDown(Keys.W))
            direction.Y -= 1;
        if (keyboard.IsKeyDown(Keys.S))
            direction.Y += 1;
        if (keyboard.IsKeyDown(Keys.A))
        {
            direction.X -= 1;
            spriteEffect = SpriteEffects.FlipHorizontally;
        }
        if (keyboard.IsKeyDown(Keys.D))
        {
            direction.X += 1;
            spriteEffect = SpriteEffects.None;
        }

        isMoving = direction != Vector2.Zero;

        if (direction != Vector2.Zero)
            direction.Normalize();
        
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 velocity = direction * speed * deltaTime;

        Vector2 nextPositionX = new Vector2(position.X + velocity.X, position.Y);

        Rectangle nextHitboxX = new Rectangle(
            (int)nextPositionX.X,
            (int)(position.Y + jumpOffset),
            width,
            height
        );

        bool hitX = false;
        

        foreach (Rectangle wall in walls)
        {
            if (nextHitboxX.Intersects(wall))
            {
                hitX = true;
                break;
            }
        }

        if (!hitX)
        {
            position.X = nextPositionX.X;
        }

        Vector2 nextPositionY = new Vector2(position.X, position.Y + velocity.Y);
        
        Rectangle nextHitboxY = new Rectangle(
            (int)nextPositionY.X, 
            (int)(nextPositionY.Y + jumpOffset), 
            width, height
        );

        bool hitY = false;

        foreach (Rectangle wall in walls)
        {
            if (nextHitboxY.Intersects(wall))
            {
                hitY = true;
                break;
            }
        }

        if (!hitY)
            position.Y = nextPositionY.Y;

        position.X = MathHelper.Clamp(position.X, 0, screenWidth - width);
        position.Y = MathHelper.Clamp(position.Y, 0, screenHeight - height);
    }

    private void Jump(GameTime gameTime, List<Rectangle> walls)
    {
        KeyboardState keyboard = Keyboard.GetState();
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        bool spacePressed = keyboard.IsKeyDown(Keys.Space) && !previousKeyboard.IsKeyDown(Keys.Space);

        if (spacePressed && !isJumping)
        {
            isJumping = true;
            jumpVelocity = jumpStrength;
        }

        if (isJumping)
        {
            jumpVelocity += gravity * deltaTime;
            
            float nextJumpOffset = jumpOffset + jumpVelocity * deltaTime;

            Rectangle nexjumpHitbox = new Rectangle(
                (int)position.X,
                (int)(position.Y + nextJumpOffset),
                width,
                height
            );

            bool hitWall = false;

            foreach (Rectangle wall in walls)
            {
                if (nexjumpHitbox.Intersects(wall))
                {
                    hitWall = true;
                    break;
                }
            }

            if (!hitWall)
            {
                jumpOffset = nextJumpOffset;
            }
            else
            {
                jumpVelocity = 0;
            }

            if (jumpOffset >= 0)
            {
                jumpOffset = 0;
                jumpVelocity = 0;
                isJumping = false;
            }
        }
    }

    private void Animate(GameTime gameTime)
    {
        Texture2D[] currentAnimation =
            isJumping ? jumpFrames :
            isMoving ? walkFrames :
            idleFrames;
        
        totalFrames = currentAnimation.Length;

        animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

        if (animationTimer >= animationInterval)
        {
            currentFrame = (currentFrame + 1) % totalFrames;
            animationTimer = 0;
        }
    }

    public Rectangle Hitbox
    {
        get
        {
            return new Rectangle(
                (int)position.X,
                (int)(position.Y + jumpOffset),
                width,
                height
            );
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Texture2D[] currentAnimation =
            isJumping ? jumpFrames :
            isMoving ? walkFrames :
            idleFrames;
        
        spriteBatch.Draw(
            currentAnimation[currentFrame],
            new Rectangle(
                (int)position.X,
                (int)(position.Y + jumpOffset),
                width,
                height),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            spriteEffect,
            0f
        );
    }
}