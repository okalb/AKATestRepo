using System.Collections.Immutable;
using System.Text.Json;
using Forecast.Web.Models;

namespace Forecast.Web.Services;

/// <summary>Atomically persists small immutable state under one process and an exclusive lifetime file lock.</summary>
public sealed class StateStore : IDisposable
{
    private readonly object gate = new();
    private readonly string path;
    private readonly FileStream ownership;
    private Database state;

    /// <summary>Opens durable storage and refuses concurrent processes instead of risking lost audit writes.</summary>
    public StateStore(string directory)
    {
        Directory.CreateDirectory(directory);
        ownership = new FileStream(Path.Combine(directory, "state.lock"), FileMode.OpenOrCreate,
            FileAccess.ReadWrite, FileShare.None);
        path = Path.Combine(directory, "state.json");
        state = File.Exists(path)
            ? JsonSerializer.Deserialize<Database>(File.ReadAllText(path), ContractJson.Options)
                ?? throw new InvalidDataException("Application state is invalid.")
            : new([], []);
    }

    /// <summary>Reads an immutable snapshot under the state lock.</summary>
    public T Read<T>(Func<Database, T> select)
    {
        lock (gate) return select(state);
    }

    /// <summary>Persists a transaction before exposing its result.</summary>
    public T Transact<T>(Func<Database, (Database State, T Result)> change)
    {
        lock (gate)
        {
            var (next, result) = change(state);
            var temporary = path + ".tmp";
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None,
                4096, FileOptions.WriteThrough))
            {
                JsonSerializer.Serialize(stream, next, ContractJson.Options);
                stream.Flush(true);
            }
            File.Move(temporary, path, true);
            state = next;
            return result;
        }
    }

    /// <summary>Marks an interrupted in-flight investigation as failed without inventing later findings.</summary>
    public void RecoverInterrupted()
    {
        if (!Read(database => database.Investigations.Any(item => item.Status == "Running"))) return;
        Transact(database => (database with
        {
            Investigations = database.Investigations.Select(item => item.Status == "Running"
                ? item with { Status = "Failed", Error = "Process restarted before investigation completed." }
                : item).ToImmutableArray()
        }, true));
    }

    /// <summary>Releases the process-ownership lock.</summary>
    public void Dispose() => ownership.Dispose();
}
