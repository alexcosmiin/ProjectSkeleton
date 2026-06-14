using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TheAdventure.Models;

namespace TheAdventure.Systems;

// clasa responsabila de salvarea si incarcarea asincrona a datelor in format JSON
public class SaveManager
{
    private const string SaveFile = "savegame.json";

    // AI-generated
    public async Task<PlayerState> LoadGameAsync()
    {
        if (!File.Exists(SaveFile)) return new PlayerState();

        try
        {
            string json = await File.ReadAllTextAsync(SaveFile);
            var state = JsonSerializer.Deserialize<PlayerState>(json);
            return state ?? new PlayerState();
        }
        catch (Exception)
        {
            return new PlayerState();
        }
    }

    public async Task SaveGameAsync(PlayerState state)
    {
        try
        {
            // serializam json-ul pentru a pastra progresul
            string json = JsonSerializer.Serialize(state);
            await File.WriteAllTextAsync(SaveFile, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save: {ex.Message}");
        }
    }
    // end AI-generated
}
