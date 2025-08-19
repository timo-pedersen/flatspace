using FlatSpace.GameObjects;
using FlatSpace.SpaceObjects;
using FlatSpace.Factories;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace FlatSpace;
public class Game : Microsoft.Xna.Framework.Game
{
    public static SpriteBatch? SpriteBatch;
    private GraphicsDeviceManager _graphics;

    private Spaceship? _player;
    private List<StarSystem> _starSystems = new();
    private Vector2D _cameraPos = new(0, 0);
    private double _zoomLevel = 1.0;
    
    // Camera settings
    private bool _cameraFollowsPlayer = true;
    private const double CameraSmoothness = 0.05; // How smoothly camera follows (0.0 = instant, 1.0 = never)
    
    // Zoom settings
    private const double MinZoom = 1e-12; // Very zoomed out to see star systems
    private const double MaxZoom = 100.0;  // Very zoomed in for spaceship details
    private const double ZoomSpeed = 1.5;  // Multiplicative zoom factor per scroll
    
    // Adaptive zoom thresholds (in zoom levels)
    private const double StarSystemZoom = 1e-9;  // Switch to star system view
    private const double StarZoom = 1e-6;        // Switch to individual star view
    private const double PlanetZoom = 1e-3;      // Switch to planet view
    private const double SpaceshipZoom = 1.0;    // Switch to spaceship view
    
    // Input state tracking
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;

    public Game()
    {
        // Set the window title
        Window.Title = "FlatSpace";
        // Set the preferred back buffer size
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 800,
            PreferredBackBufferHeight = 600
        };
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        // Use the StellarFactory to create all star systems
        _starSystems = StellarFactory.CreateDefaultStarSystems();
    }

    protected override void Update(GameTime gameTime)
    {
        HandleInput();
        
        // Update logic here
        _player?.Update(gameTime);

        // Update camera
        UpdateCamera();

        // Update all star systems
        foreach (var starSystem in _starSystems)
        {
            starSystem.Update(DateTime.Now);
        }

        base.Update(gameTime);
    }

    private void HandleInput()
    {
        var currentMouseState = Mouse.GetState();
        var currentKeyboardState = Keyboard.GetState();

        // Toggle camera follow with F key
        if (currentKeyboardState.IsKeyDown(Keys.F) && !_previousKeyboardState.IsKeyDown(Keys.F))
        {
            _cameraFollowsPlayer = !_cameraFollowsPlayer;
            Window.Title = $"FlatSpace Game - Camera Follow: {(_cameraFollowsPlayer ? "ON" : "OFF")}";
        }

        // Handle mouse wheel zoom
        int scrollDelta = currentMouseState.ScrollWheelValue - _previousMouseState.ScrollWheelValue;
        if (scrollDelta != 0)
        {
            // Get mouse position in world coordinates before zoom
            Vector2 mouseScreen = new(currentMouseState.X, currentMouseState.Y);
            Vector2D mouseWorldBefore = ScreenToWorld(mouseScreen);

            // Apply zoom
            if (scrollDelta > 0)
            {
                _zoomLevel = Math.Min(_zoomLevel * ZoomSpeed, MaxZoom);
            }
            else
            {
                _zoomLevel = Math.Max(_zoomLevel / ZoomSpeed, MinZoom);
            }

            // Get mouse position in world coordinates after zoom
            Vector2D mouseWorldAfter = ScreenToWorld(mouseScreen);
            
            // Adjust camera to keep mouse position fixed in world space
            if (!_cameraFollowsPlayer)
            {
                _cameraPos += mouseWorldBefore - mouseWorldAfter;
            }
        }

        // Handle keyboard zoom controls (alternative to mouse wheel)
        if (currentKeyboardState.IsKeyDown(Keys.Q))
        {
            _zoomLevel = Math.Max(_zoomLevel / Math.Pow(ZoomSpeed, 0.5), MinZoom);
        }
        if (currentKeyboardState.IsKeyDown(Keys.E))
        {
            _zoomLevel = Math.Min(_zoomLevel * Math.Pow(ZoomSpeed, 0.5), MaxZoom);
        }

        // Handle camera movement with arrow keys (only when not following player)
        if (!_cameraFollowsPlayer)
        {
            double cameraSpeed = 1000 / _zoomLevel; // Adaptive camera speed based on zoom
            
            if (currentKeyboardState.IsKeyDown(Keys.Up))
                _cameraPos.Y -= cameraSpeed;
            if (currentKeyboardState.IsKeyDown(Keys.Down))
                _cameraPos.Y += cameraSpeed;
            if (currentKeyboardState.IsKeyDown(Keys.Left))
                _cameraPos.X -= cameraSpeed;
            if (currentKeyboardState.IsKeyDown(Keys.Right))
                _cameraPos.X += cameraSpeed;
        }

        // Center camera on player with Space key
        if (currentKeyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space))
        {
            if (_player != null)
            {
                _cameraPos = new Vector2D(_player.Position.X, _player.Position.Y);
                _cameraFollowsPlayer = true;
            }
        }

        _previousMouseState = currentMouseState;
        _previousKeyboardState = currentKeyboardState;
    }

    private void UpdateCamera()
    {
        if (_cameraFollowsPlayer && _player != null)
        {
            Vector2D targetPos = new(_player.Position.X, _player.Position.Y);
            
            // Smooth camera following
            Vector2D cameraDelta = new(
                targetPos.X - _cameraPos.X,
                targetPos.Y - _cameraPos.Y
            );
            
            _cameraPos = new Vector2D(
                _cameraPos.X + cameraDelta.X * CameraSmoothness,
                _cameraPos.Y + cameraDelta.Y * CameraSmoothness
            );
        }
    }

    private Vector2D ScreenToWorld(Vector2 screenPos)
    {
        Vector2 center = new(_graphics.PreferredBackBufferWidth / 2f, _graphics.PreferredBackBufferHeight / 2f);
        Vector2 offset = screenPos - center;
        
        return new Vector2D(
            _cameraPos.X + offset.X / _zoomLevel,
            _cameraPos.Y + offset.Y / _zoomLevel
        );
    }

    private Vector2 WorldToScreen(Vector2D worldPos)
    {
        Vector2D offset = new(worldPos.X - _cameraPos.X, worldPos.Y - _cameraPos.Y);
        Vector2 center = new(_graphics.PreferredBackBufferWidth / 2f, _graphics.PreferredBackBufferHeight / 2f);
        
        return new Vector2(
            center.X + (float)(offset.X * _zoomLevel),
            center.Y + (float)(offset.Y * _zoomLevel)
        );
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        SpriteBatch.Begin();

        // Draw all star systems using camera position
        foreach (var starSystem in _starSystems)
        {
            starSystem.Draw(SpriteBatch, _cameraPos, _zoomLevel);
        }

        // Draw player with proper screen transformation
        DrawPlayer();

        SpriteBatch.End();
        base.Draw(gameTime);
    }

    private void DrawPlayer()
    {
        if (_player == null) return;

        Vector2D playerWorldPos = new(_player.Position.X, _player.Position.Y);
        Vector2 screenPos = WorldToScreen(playerWorldPos);

        // Check if player is on screen
        if (screenPos.X < -50 || screenPos.X > _graphics.PreferredBackBufferWidth + 50 ||
            screenPos.Y < -50 || screenPos.Y > _graphics.PreferredBackBufferHeight + 50)
        {
            return; // Don't draw if off screen
        }

        // Scale spaceship size based on zoom
        float shipSize = (float)(10 * _zoomLevel);
        shipSize = Math.Max(2f, Math.Min(shipSize, 50f)); // Clamp size

        // Draw scaled spaceship triangle
        float rotation = _player.Rotation;
        Vector2 tip = screenPos + new Vector2((float)Math.Cos(rotation), (float)Math.Sin(rotation)) * shipSize;
        Vector2 left = screenPos + new Vector2((float)Math.Cos(rotation + MathF.PI * 0.75f), (float)Math.Sin(rotation + MathF.PI * 0.75f)) * shipSize * 0.7f;
        Vector2 right = screenPos + new Vector2((float)Math.Cos(rotation - MathF.PI * 0.75f), (float)Math.Sin(rotation - MathF.PI * 0.75f)) * shipSize * 0.7f;

        Engine.DrawLine(SpriteBatch, tip, left, Color.White, 2f);
        Engine.DrawLine(SpriteBatch, left, right, Color.White, 2f);
        Engine.DrawLine(SpriteBatch, right, tip, Color.White, 2f);
    }

    protected override void Initialize()
    {
        base.Initialize();

        Engine.Initialize(this, GraphicsDevice);
        SpriteBatch = new SpriteBatch(GraphicsDevice);

        _player = new Spaceship(new Vector2(400, 300)); // Center of screen
        _cameraPos = new Vector2D(_player.Position.X, _player.Position.Y); // Start camera at player position
        _previousMouseState = Mouse.GetState();
        _previousKeyboardState = Keyboard.GetState();
    }

    public static void Main()
    {
        using (var game = new Game())
        {
            game.Run();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Engine.Dispose();
            SpriteBatch?.Dispose();
        }

        base.Dispose(disposing);
    }
}