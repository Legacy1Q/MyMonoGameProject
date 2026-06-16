using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace MyMonoGameProject;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player player;
    private List<Rectangle> walls;
    private Texture2D wallTexture;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        wallTexture = new Texture2D(GraphicsDevice, 1, 1);
        wallTexture.SetData(new[] { Color.White });

        walls = new List<Rectangle>
        {
            new Rectangle(300, 200, 200, 50),
            new Rectangle(100, 350, 400, 50)
        };

        Texture2D[] idleFrames =
        {
            Content.Load<Texture2D>("Images/player_idle1"),
            Content.Load<Texture2D>("Images/player_idle2"),
            Content.Load<Texture2D>("Images/player_idle3"),
            Content.Load<Texture2D>("Images/player_idle4")
        };

        Texture2D[] walkFrames =
        {
            Content.Load<Texture2D>("Images/player_walk1"),
            Content.Load<Texture2D>("Images/player_walk2"),
            Content.Load<Texture2D>("Images/player_walk3"),
            Content.Load<Texture2D>("Images/player_walk4")
        };

        Texture2D[] jumpFrames =
        {
            Content.Load<Texture2D>("Images/player_jump1"),
            Content.Load<Texture2D>("Images/player_jump2"),
            Content.Load<Texture2D>("Images/player_jump3"),
            Content.Load<Texture2D>("Images/player_jump4")
        };

        player = new Player(
            idleFrames,
            walkFrames,
            jumpFrames,
            new Vector2(100, 100),
            GraphicsDevice.Viewport.Width,
            GraphicsDevice.Viewport.Height
        );
    }

    protected override void Update(GameTime gameTime)
    {
        if(Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        
        player.Update(gameTime, walls);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        foreach (Rectangle wall in walls)
        {
            _spriteBatch.Draw(wallTexture, wall, Color.DarkSlateGray);
        }

        player.Draw(_spriteBatch);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
