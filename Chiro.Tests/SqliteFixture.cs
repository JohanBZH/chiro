using Chiro.App.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chiro.Tests;

/// <summary>
/// Provides a throwaway SQLite database for the test suite.
/// Backed by a temp file rather than :memory: because each test opens several
/// DbContext instances, and an in-memory database would not be shared between them.
/// </summary>
public class SqliteFixture : IAsyncLifetime
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"chiro-tests-{Guid.NewGuid():N}.sqlite");

    public string ConnectionString => $"Data Source={_dbPath}";

    public async Task InitializeAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.EnsureCreatedAsync();
    }

    public Task DisposeAsync()
    {
        // Pooled connections keep the file handle open, which blocks deletion on Windows.
        SqliteConnection.ClearAllPools();

        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Creates a fresh DbContext for isolated testing.
    /// </summary>
    public ChiroDbContext CreateDbContext()
    {
        return new ChiroDbContext(ConnectionString);
    }
}
