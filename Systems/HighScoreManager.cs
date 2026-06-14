using System;
using System.IO;
using System.Threading.Tasks;

namespace TheAdventure.Systems;

// exceptie custom folosita cand fisierul de salvare nu poate fi citit corect
public class SaveFileCorruptedException : Exception
{
    public SaveFileCorruptedException(string message) : base(message) { }
}

// clasa care se ocupa de salvarea si incarcarea celui mai mare scor in fisier
public class HighScoreManager
{
    private const string HighScoreFile = "highscore.txt";

    // incarca scorul maxim folosind programare asincrona si verifica daca fisierul e corupt
    public async Task<int> LoadHighScoreAsync()
    {
        if (!File.Exists(HighScoreFile))
        {
            return 1;
        }

        try
        {
            string content = await File.ReadAllTextAsync(HighScoreFile);
            if (int.TryParse(content, out int score))
            {
                return score;
            }
            throw new SaveFileCorruptedException("Could not parse high score file content as an integer.");
        }
        catch (Exception ex) when (ex is not SaveFileCorruptedException)
        {
            throw new SaveFileCorruptedException($"Error reading high score file: {ex.Message}");
        }
    }

    // salveaza un nou scor maxim
    public async Task SaveHighScoreAsync(int score)
    {
        try
        {
            await File.WriteAllTextAsync(HighScoreFile, score.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to save high score. {ex.Message}");
        }
    }
}
