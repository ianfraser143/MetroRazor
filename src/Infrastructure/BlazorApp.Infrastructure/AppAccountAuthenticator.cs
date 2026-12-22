using BlazorApp.Application.Common.v2.Interfaces;
using BlazorApp.Application.Common.v2.Interfaces.Services;
using BlazorApp.Domain.Models.v2;
using Konscious.Security.Cryptography;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BlazorApp.Infrastructure;

public sealed class AppAccountAuthenticator : IAppAccountAuthenticator
{
    private const int ArgonMemorySize = 65_536;
    private const int ArgonIterations = 3;
    private const int ArgonDegreeOfParallelism = 4;
    private const int ArgonHashLength = 32;

    private readonly IApplicationDbContext _context;
    private readonly ILogger<AppAccountAuthenticator> _logger;

    public AppAccountAuthenticator(
        IApplicationDbContext context,
        ILogger<AppAccountAuthenticator> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<AppAccounts?> AuthenticateAsync(
        string identifier,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var escapedIdentifier = Regex.Escape(identifier.Trim());
        var filter = Builders<AppAccounts>.Filter.Regex(
                         account => account.email,
                         new BsonRegularExpression($"^{escapedIdentifier}$", "i")) |
                     Builders<AppAccounts>.Filter.Regex(
                         account => account.username,
                         new BsonRegularExpression($"^{escapedIdentifier}$", "i"));

        _logger.LogInformation("AUTH_MONGO_LOOKUP_START collection=appAccounts identifier={Identifier}", identifier.Trim());
        var account = await _context.AppAccounts
            .Find(filter)
            .FirstOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            _logger.LogInformation("AUTH_MONGO_LOOKUP_RESULT collection=appAccounts found=false identifier={Identifier}", identifier.Trim());
            return null;
        }

        var passwordValid = VerifyPassword(password, account.passwordHash);
        _logger.LogInformation(
            "AUTH_MONGO_LOOKUP_RESULT collection=appAccounts found=true accountId={AccountId} active={IsActive} passwordValid={PasswordValid}",
            account.Id,
            account.isActive == true,
            passwordValid);

        if (account.isActive != true || !passwordValid)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        account.lastLoginAt = now;
        account.UpdatedAt = now;

        await _context.AppAccounts.UpdateOneAsync(
            Builders<AppAccounts>.Filter.Eq(candidate => candidate.Id, account.Id),
            Builders<AppAccounts>.Update
                .Set(candidate => candidate.lastLoginAt, now)
                .Set(candidate => candidate.UpdatedAt, now),
            cancellationToken: cancellationToken);

        _logger.LogInformation("AUTH_MONGO_LOGIN_UPDATE collection=appAccounts accountId={AccountId}", account.Id);

        return account;
    }

    private static bool VerifyPassword(string password, string? encodedHash)
    {
        if (!TryDecodeHash(
                encodedHash,
                out var salt,
                out var expectedHash,
                out var memorySize,
                out var iterations,
                out var degreeOfParallelism))
        {
            return false;
        }

        var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memorySize,
            Iterations = iterations,
            DegreeOfParallelism = degreeOfParallelism
        };

        var actualHash = argon2.GetBytes(ArgonHashLength);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static bool TryDecodeHash(
        string? encodedHash,
        out byte[] salt,
        out byte[] expectedHash,
        out int memorySize,
        out int iterations,
        out int degreeOfParallelism)
    {
        salt = [];
        expectedHash = [];
        memorySize = ArgonMemorySize;
        iterations = ArgonIterations;
        degreeOfParallelism = ArgonDegreeOfParallelism;

        if (string.IsNullOrWhiteSpace(encodedHash))
        {
            return false;
        }

        encodedHash = encodedHash.Trim();
        if (encodedHash.Length >= 2 && encodedHash[0] == '"' && encodedHash[^1] == '"')
        {
            encodedHash = encodedHash[1..^1];
        }

        var parts = encodedHash.Split('$');
        if (parts.Length == 3 && parts[0] == "1")
        {
            return TryDecodeBase64Parts(parts[1], parts[2], out salt, out expectedHash);
        }

        if (parts.Length != 6 || parts[1] != "argon2id" || parts[2] != "v=19")
        {
            return false;
        }

        var parameters = parts[3].Split(',');
        if (parameters.Length != 3 ||
            !TryParseArgonParameter(parameters[0], "m", out memorySize) ||
            !TryParseArgonParameter(parameters[1], "t", out iterations) ||
            !TryParseArgonParameter(parameters[2], "p", out degreeOfParallelism) ||
            memorySize <= 0 ||
            iterations <= 0 ||
            degreeOfParallelism <= 0)
        {
            return false;
        }

        return TryDecodeBase64Parts(parts[4], parts[5], out salt, out expectedHash);
    }

    private static bool TryDecodeBase64Parts(
        string encodedSalt,
        string encodedHash,
        out byte[] salt,
        out byte[] expectedHash)
    {
        salt = [];
        expectedHash = [];

        try
        {
            salt = Convert.FromBase64String(AddBase64Padding(encodedSalt));
            expectedHash = Convert.FromBase64String(AddBase64Padding(encodedHash));
            return salt.Length > 0 && expectedHash.Length == ArgonHashLength;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static bool TryParseArgonParameter(string parameter, string name, out int value)
    {
        value = 0;
        var parts = parameter.Split('=');
        return parts.Length == 2 &&
               parts[0] == name &&
               int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static string AddBase64Padding(string value)
    {
        return value.PadRight(value.Length + ((4 - value.Length % 4) % 4), '=');
    }
}
