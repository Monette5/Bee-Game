namespace BeeGame;

/// <summary>Stores the best pollen score in the user's local app-data folder.</summary>
static class HighScore
{
    static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BeeGame", "highscore.txt");

    public static int Load()
    {
        try
        {
            if (File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath).Trim(), out int score))
                return Math.Max(0, score);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 0;
    }

    public static void Save(int score)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, score.ToString());
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
