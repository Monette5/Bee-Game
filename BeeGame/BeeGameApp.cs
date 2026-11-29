using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BeeGame;

public class BeeGameApp : Game
{
    const int ScreenWidth = 800;
    const int ScreenHeight = 640;
    const int FlowerCount = 14;
    const int GullDamage = 25;
    const int DroppingDamage = 15;
    const float SecondsToMaxDifficulty = 120f;
    static readonly float[] GullUnlockTimes = { 0f, 40f, 90f };   // extra seagulls join over time
    const float BuzzVolume = 0.2f;
    static readonly Color Gold = new(255, 214, 64);

    enum State { Title, Playing, Paused, GameOver }

    readonly GraphicsDeviceManager graphics;
    readonly Random rng = new();
    readonly Rectangle screen = new(0, 0, ScreenWidth, ScreenHeight);
    SpriteBatch batch;
    PixelFont font;
    Texture2D pixel, background, titleScreen, gameOverScreen, droppingTexture;
    SoundEffectInstance buzz;

    Bee bee;
    readonly List<Flower> flowers = new();
    readonly List<Seagull> gulls = new();
    readonly List<Dropping> droppings = new();
    readonly List<(Vector2 Position, float Age)> popups = new();
    Texture2D[] daisyTextures, gullFrames;

    State state = State.Title;
    int pollen;
    int highScore;
    bool newHighScore;
    float elapsed;
    float stateTime;
    float shake;
    bool muted;
    readonly bool skipAudio;
    MouseState previousMouse;
    KeyboardState previousKeys;

    public BeeGameApp(bool muted = false)
    {
        this.muted = muted;
        skipAudio = muted;
        graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = ScreenWidth,
            PreferredBackBufferHeight = ScreenHeight,
            SynchronizeWithVerticalRetrace = true,
        };
        Window.Title = "Bee Game";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        batch = new SpriteBatch(GraphicsDevice);
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        font = new PixelFont(pixel);

        background = Assets.Texture(GraphicsDevice, "background");
        titleScreen = Assets.Texture(GraphicsDevice, "titleScreen");
        gameOverScreen = Assets.Texture(GraphicsDevice, "gameover1");
        droppingTexture = Assets.Texture(GraphicsDevice, "seagullPoop");
        daisyTextures = Assets.Textures(GraphicsDevice, "Daisy", "Daisy1");

        var beeFrames = Assets.Textures(GraphicsDevice,
            "bee", "bee1", "bee2", "bee3", "bee4", "bee5", "bee6", "bee7", "bee8", "bee9");
        // seagull1 and seagull5 have a dropping baked into the image; real droppings are spawned instead.
        gullFrames = Assets.Textures(GraphicsDevice,
            "seagull", "seagull2", "seagull3", "seagull4", "seagull6", "seagull7");

        bee = new Bee(beeFrames, screen);

        var buzzSound = skipAudio ? null : Assets.TrySound("fly");
        if (buzzSound != null)
        {
            buzz = buzzSound.CreateInstance();
            buzz.IsLooped = true;
            buzz.Volume = BuzzVolume;
        }

        highScore = HighScore.Load();
    }

    void StartRound()
    {
        bee.Reset();
        pollen = 0;
        elapsed = 0;
        newHighScore = false;
        shake = 0;
        droppings.Clear();
        popups.Clear();

        flowers.Clear();
        float spacing = (ScreenWidth - 80f) / (FlowerCount - 1);
        for (int i = 0; i < FlowerCount; i++)
        {
            var basePosition = new Vector2(
                40 + i * spacing + rng.Next(-12, 13),
                530 + rng.Next(0, 90));
            flowers.Add(new Flower(daisyTextures[rng.Next(daisyTextures.Length)], basePosition,
                (float)rng.NextDouble() * MathHelper.TwoPi));
        }
        // Draw the nearer (lower) flowers on top.
        flowers.Sort((a, b) => a.Head.Y.CompareTo(b.Head.Y));

        gulls.Clear();
        for (int i = 0; i < GullUnlockTimes.Length; i++)
            gulls.Add(new Seagull(gullFrames, screen, rng, initialDelay: 1.5f));

        SetState(State.Playing);
    }

    void SetState(State next)
    {
        state = next;
        stateTime = 0;
        IsMouseVisible = next != State.Playing;   // the bee is the cursor while playing

        if (buzz == null) return;
        if (next == State.Playing)
        {
            if (buzz.State == SoundState.Paused) buzz.Resume();
            else if (buzz.State == SoundState.Stopped) buzz.Play();
        }
        else if (next == State.Paused) buzz.Pause();
        else buzz.Stop();
    }

    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var mouse = Mouse.GetState();
        var keys = Keyboard.GetState();
        bool clicked = IsActive && mouse.LeftButton == ButtonState.Pressed
                                && previousMouse.LeftButton == ButtonState.Released;
        bool Pressed(Keys k) => keys.IsKeyDown(k) && previousKeys.IsKeyUp(k);
        stateTime += dt;

        if (Pressed(Keys.M) && buzz != null)
        {
            muted = !muted;
            buzz.Volume = muted ? 0f : BuzzVolume;
        }

        switch (state)
        {
            case State.Title:
                if (Pressed(Keys.Escape)) Exit();
                else if (clicked || Pressed(Keys.Enter) || Pressed(Keys.Space)) StartRound();
                break;

            case State.Playing:
                if (Pressed(Keys.Escape) || Pressed(Keys.P) || !IsActive) SetState(State.Paused);
                else UpdatePlaying(dt, new Vector2(mouse.X, mouse.Y));
                break;

            case State.Paused:
                if (Pressed(Keys.Q)) SetState(State.Title);
                else if (IsActive && (clicked || Pressed(Keys.P) || Pressed(Keys.Escape) || Pressed(Keys.Space)))
                    SetState(State.Playing);
                break;

            case State.GameOver:
                // A short delay stops a frantic last click from instantly restarting.
                if (Pressed(Keys.Escape)) SetState(State.Title);
                else if (stateTime > 1f && (clicked || Pressed(Keys.Enter) || Pressed(Keys.Space))) StartRound();
                break;
        }

        previousMouse = mouse;
        previousKeys = keys;
        base.Update(gameTime);
    }

    void UpdatePlaying(float dt, Vector2 mousePosition)
    {
        elapsed += dt;
        float difficulty = Math.Min(1f, elapsed / SecondsToMaxDifficulty);
        shake = Math.Max(0, shake - dt * 3f);

        bee.Update(dt, mousePosition);

        foreach (var flower in flowers)
        {
            int gained = flower.Update(dt, elapsed, bee.Position);
            if (gained > 0)
            {
                pollen += gained;
                popups.Add((flower.Head + new Vector2(rng.Next(-8, 9), -10), 0f));
            }
        }

        for (int i = 0; i < gulls.Count; i++)
        {
            if (elapsed < GullUnlockTimes[i]) continue;
            var gull = gulls[i];
            if (gull.Update(dt, difficulty, bee.Position))
                droppings.Add(new Dropping(droppingTexture, gull.DropPoint, gull.Velocity * 0.35f));

            if (gull.Active && Vector2.Distance(gull.Position, bee.Position) < gull.Radius + bee.Radius)
                Hurt(GullDamage);
        }

        for (int i = droppings.Count - 1; i >= 0; i--)
        {
            var dropping = droppings[i];
            dropping.Update(dt);
            if (Vector2.Distance(dropping.Position, bee.Position) < dropping.Radius + bee.Radius)
            {
                if (Hurt(DroppingDamage)) droppings.RemoveAt(i);
            }
            else if (dropping.IsBelow(ScreenHeight))
            {
                droppings.RemoveAt(i);
            }
        }

        for (int i = popups.Count - 1; i >= 0; i--)
        {
            var (position, age) = popups[i];
            age += dt;
            if (age > 0.7f) popups.RemoveAt(i);
            else popups[i] = (position - new Vector2(0, 50 * dt), age);
        }

        if (bee.IsDead) EndRound();
    }

    bool Hurt(int damage)
    {
        if (!bee.TryHurt(damage)) return false;
        shake = 1f;
        return true;
    }

    void EndRound()
    {
        if (pollen > highScore)
        {
            highScore = pollen;
            newHighScore = true;
            HighScore.Save(highScore);
        }
        SetState(State.GameOver);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        switch (state)
        {
            case State.Title:
                batch.Begin();
                batch.Draw(titleScreen, screen, Color.White);
                DrawPanel(new Rectangle(40, 488, ScreenWidth - 80, highScore > 0 ? 116 : 76));
                font.DrawCentered(batch, "COLLECT POLLEN FROM THE DAISIES", ScreenWidth / 2f, 500, 3, Color.White);
                font.DrawCentered(batch, "DODGE THE SEAGULLS AND WHAT THEY DROP!", ScreenWidth / 2f, 530, 3, Color.White);
                if (highScore > 0)
                    font.DrawCentered(batch, $"BEST: {highScore}", ScreenWidth / 2f, 575, 3, Gold);
                font.DrawShadowed(batch, "ESC TO QUIT   M TO MUTE", new Vector2(12, ScreenHeight - 24), 2, Color.White, 0.8f);
                batch.End();
                break;

            case State.Playing:
            case State.Paused:
                DrawWorld();
                batch.Begin();
                DrawHud();
                if (state == State.Paused)
                {
                    batch.Draw(pixel, screen, Color.Black * 0.45f);
                    font.DrawCentered(batch, "PAUSED", ScreenWidth / 2f, 250, 6, Color.White);
                    font.DrawCentered(batch, "CLICK OR PRESS P TO RESUME", ScreenWidth / 2f, 320, 3, Color.White);
                    font.DrawCentered(batch, "Q FOR TITLE SCREEN", ScreenWidth / 2f, 352, 2, Color.White, 0.8f);
                }
                batch.End();
                break;

            case State.GameOver:
                batch.Begin();
                batch.Draw(gameOverScreen, screen, Color.White);
                DrawPanel(new Rectangle(200, 338, ScreenWidth - 400, 140));
                if (stateTime > 1f) DrawPanel(new Rectangle(200, 506, ScreenWidth - 400, 46));
                font.DrawCentered(batch, $"POLLEN: {pollen}", ScreenWidth / 2f, 350, 4, Color.White);
                font.DrawCentered(batch, $"SURVIVED {FormatTime(elapsed)}", ScreenWidth / 2f, 395, 3, Color.White);
                if (newHighScore)
                {
                    float pulse = 0.75f + 0.25f * MathF.Sin(stateTime * 6f);
                    font.DrawCentered(batch, "NEW BEST!", ScreenWidth / 2f, 435, 4, Gold * pulse);
                }
                else
                {
                    font.DrawCentered(batch, $"BEST: {highScore}", ScreenWidth / 2f, 440, 3, Gold);
                }
                if (stateTime > 1f)
                    font.DrawCentered(batch, "CLICK TO PLAY AGAIN", ScreenWidth / 2f, 520, 3, Color.White,
                        Math.Min(1f, stateTime - 1f));
                batch.End();
                break;
        }

        base.Draw(gameTime);
    }

    void DrawWorld()
    {
        var offset = shake > 0
            ? new Vector2(rng.Next(-6, 7), rng.Next(-6, 7)) * shake
            : Vector2.Zero;

        batch.Begin(transformMatrix: Matrix.CreateTranslation(offset.X, offset.Y, 0));
        batch.Draw(background, new Rectangle(-8, -8, ScreenWidth + 16, ScreenHeight + 16), Color.White);
        foreach (var flower in flowers) flower.Draw(batch);
        foreach (var dropping in droppings) dropping.Draw(batch);
        bee.Draw(batch);
        foreach (var gull in gulls) gull.Draw(batch);
        foreach (var (position, age) in popups)
            font.DrawShadowed(batch, "+1", position, 2, Gold, 1f - age / 0.7f);
        batch.End();
    }

    void DrawHud()
    {
        font.DrawShadowed(batch, $"POLLEN {pollen}", new Vector2(16, 14), 3, Color.White);
        font.DrawShadowed(batch, $"BEST {Math.Max(highScore, pollen)}", new Vector2(16, 42), 2, Gold);
        font.DrawCentered(batch, FormatTime(elapsed), ScreenWidth / 2f, 14, 3, Color.White);

        const int barWidth = 160, barHeight = 16;
        var bar = new Rectangle(ScreenWidth - barWidth - 16, 18, barWidth, barHeight);
        font.DrawShadowed(batch, "LIFE", new Vector2(bar.X - 56, bar.Y), 2, Color.White);
        batch.Draw(pixel, new Rectangle(bar.X - 2, bar.Y - 2, bar.Width + 4, bar.Height + 4), new Color(20, 30, 50) * 0.75f);
        float health = bee.Health / (float)Bee.MaxHealth;
        var fill = health > 0.5f
            ? Color.Lerp(Color.Yellow, new Color(80, 220, 80), (health - 0.5f) * 2)
            : Color.Lerp(new Color(230, 50, 40), Color.Yellow, health * 2);
        batch.Draw(pixel, new Rectangle(bar.X, bar.Y, (int)(bar.Width * health), bar.Height), fill);
    }

    void DrawPanel(Rectangle area) => batch.Draw(pixel, area, new Color(20, 30, 50) * 0.55f);

    static string FormatTime(float seconds) => $"{(int)seconds / 60}:{(int)seconds % 60:00}";
}
