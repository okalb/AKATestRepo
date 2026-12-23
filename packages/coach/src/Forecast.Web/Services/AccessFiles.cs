using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace Forecast.Web.Services;

/// <summary>Generates deployment-specific private access notes and salted startup configuration.</summary>
public static class AccessFiles
{
    /// <summary>Creates files only in a pre-secured directory, reusing an existing complete credential set.</summary>
    public static void Generate(string directory)
    {
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException("Create and restrict the private directory before generating credentials.");
        var names = new[] { "participant-access.json", "coach-access.json", "bootstrap-settings.json" };
        var existing = names.Count(name => File.Exists(Path.Combine(directory, name)));
        if (existing == names.Length) return;
        if (existing != 0)
            throw new InvalidOperationException("Incomplete access files; recover them before generating new deployment credentials.");
        var participant = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
        var coach = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
        var hasher = new PasswordHasher<string>();
        File.WriteAllText(Path.Combine(directory, names[0]), JsonSerializer.Serialize(
            new { username = "participant", password = participant, role = "Participant", loginPath = "/Login" }));
        File.WriteAllText(Path.Combine(directory, names[1]), JsonSerializer.Serialize(
            new { username = "coach", password = coach, role = "Coach", loginPath = "/Login" }));
        File.WriteAllText(Path.Combine(directory, names[2]), JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["Bootstrap__ParticipantHash"] = hasher.HashPassword("participant", participant),
            ["Bootstrap__CoachHash"] = hasher.HashPassword("coach", coach)
        }));
        Console.WriteLine("Private participant/coach access files generated; passwords were not printed.");
    }
}
