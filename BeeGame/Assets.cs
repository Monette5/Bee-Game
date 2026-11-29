using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace BeeGame;

/// <summary>Loads PNG/WAV files from the Content folder next to the executable.</summary>
static class Assets
{
    static string ContentPath(string file) => Path.Combine(AppContext.BaseDirectory, "Content", file);

    public static Texture2D Texture(GraphicsDevice device, string name)
    {
        var texture = Texture2D.FromFile(device, ContentPath(name + ".png"));

        // SpriteBatch's default blend state expects premultiplied alpha.
        var pixels = new Color[texture.Width * texture.Height];
        texture.GetData(pixels);
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.FromNonPremultiplied(pixels[i].R, pixels[i].G, pixels[i].B, pixels[i].A);
        texture.SetData(pixels);
        return texture;
    }

    public static Texture2D[] Textures(GraphicsDevice device, params string[] names) =>
        names.Select(n => Texture(device, n)).ToArray();

    /// <summary>Returns null when the sound can't be loaded or there is no audio device.</summary>
    public static SoundEffect TrySound(string name)
    {
        try { return SoundEffect.FromFile(ContentPath(name + ".wav")); }
        catch (Exception) { return null; }
    }
}
