using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BeeGame;

/// <summary>The player: glides towards the mouse pointer, collects pollen and takes hits.</summary>
class Bee
{
    public const int MaxHealth = 100;
    const float Scale = 0.65f;
    const float FollowSharpness = 14f;     // higher = snappier follow
    const float FrameTime = 1f / 24f;
    const float InvulnerableTime = 1.2f;

    readonly Texture2D[] frames;
    readonly Rectangle bounds;
    readonly Vector2 origin;
    float frameTimer;
    int frame;
    bool facingLeft;
    float hurtTimer;

    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; private set; }
    public int Health { get; private set; }
    public float Radius => 22f;
    public bool IsDead => Health <= 0;
    bool IsInvulnerable => hurtTimer > 0;

    public Bee(Texture2D[] frames, Rectangle bounds)
    {
        this.frames = frames;
        this.bounds = bounds;
        // All frames share the first frame's centre so the animation doesn't jitter.
        origin = new Vector2(frames[0].Width / 2f, frames[0].Height / 2f);
        Reset();
    }

    public void Reset()
    {
        Position = bounds.Center.ToVector2();
        Velocity = Vector2.Zero;
        Health = MaxHealth;
        hurtTimer = 0;
    }

    public void Update(float dt, Vector2 target)
    {
        target.X = Math.Clamp(target.X, bounds.Left + Radius, bounds.Right - Radius);
        target.Y = Math.Clamp(target.Y, bounds.Top + Radius, bounds.Bottom - Radius);

        var previous = Position;
        Position += (target - Position) * (1f - MathF.Exp(-FollowSharpness * dt));
        Velocity = dt > 0 ? (Position - previous) / dt : Vector2.Zero;

        if (Velocity.X < -30) facingLeft = true;
        else if (Velocity.X > 30) facingLeft = false;

        frameTimer += dt;
        while (frameTimer >= FrameTime)
        {
            frameTimer -= FrameTime;
            frame = (frame + 1) % frames.Length;
        }

        if (hurtTimer > 0) hurtTimer -= dt;
    }

    /// <summary>Applies damage unless the bee is still recovering from the last hit.</summary>
    public bool TryHurt(int amount)
    {
        if (IsInvulnerable || IsDead) return false;
        Health = Math.Max(0, Health - amount);
        hurtTimer = InvulnerableTime;
        return true;
    }

    public void Draw(SpriteBatch batch)
    {
        var tint = Color.White;
        if (IsInvulnerable)
        {
            bool blinkOff = (int)(hurtTimer * 12) % 2 == 0;
            tint = blinkOff ? Color.White * 0.35f : new Color(255, 150, 150);
        }

        float tilt = Math.Clamp(Velocity.X / 2500f, -0.3f, 0.3f);
        batch.Draw(frames[frame], Position, null, tint, tilt, origin, Scale,
            facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
    }
}
