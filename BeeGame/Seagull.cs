using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BeeGame;

/// <summary>Flies across the sky from either side, bobbing up and down and dropping on the bee.</summary>
class Seagull
{
    const float FrameTime = 1f / 12f;
    const float OffscreenMargin = 80f;

    readonly Texture2D[] frames;
    readonly Rectangle bounds;
    readonly Random rng;
    readonly Vector2 origin;
    float frameTimer;
    int frame;
    float baseY;
    float bobPhase;
    float time;
    float waitTimer;
    float dropCooldown;
    bool aimsThisPass;

    public bool Active { get; private set; }
    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; private set; }
    public float Radius => 26f;
    public Vector2 DropPoint => Position + new Vector2(0, 18);

    public Seagull(Texture2D[] frames, Rectangle bounds, Random rng, float initialDelay)
    {
        this.frames = frames;
        this.bounds = bounds;
        this.rng = rng;
        origin = new Vector2(frames[0].Width / 2f, frames[0].Height / 2f);
        waitTimer = initialDelay;
    }

    /// <param name="difficulty">0 at the start of a round, rising to 1.</param>
    /// <returns>True when the gull wants to drop something this frame.</returns>
    public bool Update(float dt, float difficulty, Vector2 beePosition)
    {
        time += dt;
        if (!Active)
        {
            waitTimer -= dt;
            if (waitTimer <= 0) StartPass(difficulty);
            return false;
        }

        var position = Position;
        position.X += Velocity.X * dt;
        position.Y = baseY + MathF.Sin(time * 3f + bobPhase) * 12f;
        Position = position;

        frameTimer += dt;
        while (frameTimer >= FrameTime)
        {
            frameTimer -= FrameTime;
            frame = (frame + 1) % frames.Length;
        }

        bool leftScreen = Velocity.X > 0
            ? position.X > bounds.Right + OffscreenMargin
            : position.X < bounds.Left - OffscreenMargin;
        if (leftScreen)
        {
            Active = false;
            waitTimer = MathHelper.Lerp(2.2f, 0.5f, difficulty) + (float)rng.NextDouble();
            return false;
        }

        dropCooldown -= dt;
        bool overScreen = position.X > bounds.Left + 20 && position.X < bounds.Right - 20;
        if (dropCooldown > 0 || !overScreen) return false;

        bool beeBelow = beePosition.Y > position.Y + 40;
        bool aimed = aimsThisPass && beeBelow && MathF.Abs(beePosition.X - position.X) < 30;
        bool random = rng.NextDouble() < MathHelper.Lerp(0.15f, 0.7f, difficulty) * dt;
        if (!aimed && !random) return false;

        dropCooldown = MathHelper.Lerp(1.2f, 0.5f, difficulty);
        return true;
    }

    void StartPass(float difficulty)
    {
        bool fromLeft = rng.Next(2) == 0;
        float speed = MathHelper.Lerp(170f, 380f, difficulty) * (0.85f + 0.3f * (float)rng.NextDouble());
        baseY = 50 + (float)rng.NextDouble() * 180;
        bobPhase = (float)rng.NextDouble() * MathHelper.TwoPi;
        Position = new Vector2(fromLeft ? bounds.Left - OffscreenMargin : bounds.Right + OffscreenMargin, baseY);
        Velocity = new Vector2(fromLeft ? speed : -speed, 0);
        aimsThisPass = rng.NextDouble() < MathHelper.Lerp(0.3f, 0.9f, difficulty);
        dropCooldown = 0.4f;
        Active = true;
    }

    public void Draw(SpriteBatch batch)
    {
        if (!Active) return;
        // The art faces left, so mirror it when flying right.
        var effects = Velocity.X > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        batch.Draw(frames[frame], Position, null, Color.White, 0, origin, 1f, effects, 0);
    }
}
