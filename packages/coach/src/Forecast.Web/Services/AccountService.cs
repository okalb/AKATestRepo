using Forecast.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace Forecast.Web.Services;

/// <summary>Authenticates fixed-role local accounts with durable failed-attempt tracking.</summary>
public sealed class AccountService(StateStore store)
{
    private readonly PasswordHasher<string> hasher = new();
    private readonly string dummyHash = new PasswordHasher<string>()
        .HashPassword("unknown", Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));

    /// <summary>Installs salted bootstrap hashes once; plaintext passwords never enter application state.</summary>
    public void Initialize(IConfiguration configuration)
    {
        if (store.Read(database => database.Accounts.Length != 0)) return;
        var participant = configuration["Bootstrap:ParticipantHash"];
        var coach = configuration["Bootstrap:CoachHash"];
        if (string.IsNullOrWhiteSpace(participant) || string.IsNullOrWhiteSpace(coach))
            throw new InvalidOperationException("Run the private access generator and configure bootstrap password hashes.");
        store.Transact(database => (database with
        {
            Accounts = [new(1, "participant", "Participant", participant, 0, null),
                new(2, "coach", "Coach", coach, 0, null)]
        }, true));
    }

    /// <summary>Verifies a local password, locking an account for 15 minutes after five failed attempts.</summary>
    public Account? Authenticate(string username, string password, DateTimeOffset now)
    {
        return store.Transact<Account?>(database =>
        {
            var account = database.Accounts.SingleOrDefault(item => item.Username == username);
            if (account is null || account.LockedUntil > now)
            {
                hasher.VerifyHashedPassword("unknown", dummyHash, password);
                return (database, null);
            }
            var correct = hasher.VerifyHashedPassword(username, account.PasswordHash, password)
                != PasswordVerificationResult.Failed;
            var failures = account.LockedUntil is not null && account.LockedUntil <= now
                ? 0 : account.FailedAttempts;
            var updated = correct
                ? account with { FailedAttempts = 0, LockedUntil = null }
                : account with
                {
                    FailedAttempts = failures + 1,
                    LockedUntil = failures + 1 >= 5 ? now.AddMinutes(15) : null
                };
            return (database with { Accounts = database.Accounts.Replace(account, updated) }, correct ? updated : null);
        });
    }

    /// <summary>Rejects sessions for removed or currently locked accounts.</summary>
    public bool IsActive(string username) => store.Read(database =>
        database.Accounts.Any(item => item.Username == username &&
            (item.LockedUntil is null || item.LockedUntil <= DateTimeOffset.UtcNow)));
}
