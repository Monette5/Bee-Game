using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BeeGame;

/// <summary>A daisy that holds pollen. It fades as it's drained and slowly regrows when left alone.</summary>
class Flower
{
    public const int MaxPollen = 10;
    const float Scale = 1.3f;
    const float HitRadius = 30f;
    const float CollectInterval = 0.12f;  // seconds per pollen while the bee hovers
    const float RegrowDelay = 3f;         // seconds untouched before regrowing starts
    const float RegrowInterval = 1.2f;    // seconds per pollen when regrowing

    readonly Texture2D texture;
    readonly Vector2 basePosition;        // bottom centre of the stem
    readonly Vector2 origin;
    readonly Vector2 headOffset;          // head centre relative to the origin, in texture pixels
    readonly float swayPhase;
    float rotation;
    float collectTimer;
    float regrowTimer;
    float sinceVisited;

    public int Pollen { get; private set; } = MaxPollen;

    public Flower(Texture2D texture, Vector2 basePosition, float swayPhase)
    {
        this.texture = texture;
        this.basePosition = basePosition;
        this.swayPhase = swayPhase;
        origin = new Vector2(texture.Width / 2f, texture.Height);
        headOffset = new Vector2(15, 13) - origin;
    }

    public Vector2 Head
    {
        get
        {
            var offset = headOffset * Scale;
            float cos = MathF.Cos(rotation), sin = MathF.Sin(rotation);
            return basePosition + new Vector2(offset.X * cos - offset.Y * sin, offset.X * sin + offset.Y * cos);
        }
    }

    /// <summary>Returns how much pollen the bee collected this frame.</summary>
    public int Update(float dt, float time, Vector2 beePosition)
    {
        rotation = MathF.Sin(time * 1.6f + swayPhase) * 0.05f;

        int collected = 0;
        if (Pollen > 0 && Vector2.Distance(beePosition, Head) < HitRadius)
        {
            sinceVisited = 0;
            regrowTimer = 0;
            collectTimer += dt;
            while (collectTimer >= CollectInterval && Pollen > 0)
            {
                collectTimer -= CollectInterval;
                Pollen--;
                collected++;
            }
            return collected;
        }

        collectTimer = 0;
        sinceVisited += dt;
        if (sinceVisited >= RegrowDelay && Pollen < MaxPollen)
        {
            regrowTimer += dt;
            if (regrowTimer >= RegrowInterval)
            {
                regrowTimer = 0;
                Pollen++;
            }
        }
        return 0;
    }

    public void Draw(SpriteBatch batch)
    {
        var tint = Color.Lerp(new Color(120, 120, 110), Color.White, Pollen / (float)MaxPollen);
        batch.Draw(texture, basePosition, null, tint, rotation, origin, Scale, SpriteEffects.None, 0);
    }
}
