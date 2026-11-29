using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BeeGame;

/// <summary>Something unpleasant that a seagull let go of. Falls under gravity.</summary>
class Dropping
{
    const float Gravity = 520f;

    readonly Texture2D texture;
    Vector2 velocity;

    public Vector2 Position { get; private set; }
    public float Radius => 8f;

    public Dropping(Texture2D texture, Vector2 position, Vector2 velocity)
    {
        this.texture = texture;
        Position = position;
        this.velocity = velocity;
    }

    public void Update(float dt)
    {
        velocity.Y += Gravity * dt;
        Position += velocity * dt;
    }

    public bool IsBelow(float y) => Position.Y - texture.Height > y;

    public void Draw(SpriteBatch batch)
    {
        var origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
        batch.Draw(texture, Position, null, Color.White, 0, origin, 0.8f, SpriteEffects.None, 0);
    }
}
