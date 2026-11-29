// Pass --mute to skip audio entirely (useful where the sound system is broken, e.g. some WSL setups).
using var game = new BeeGame.BeeGameApp(muted: args.Contains("--mute"));
game.Run();
