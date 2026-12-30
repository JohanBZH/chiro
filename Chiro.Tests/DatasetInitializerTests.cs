using Chiro.App.Data;
using Chiro.App.Models;
using Chiro.App.Services;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Xunit;

namespace Chiro.Tests;

/// <summary>
/// Each test gets its own database file rather than the shared fixture:
/// the initializer is allowed to delete and recreate the file it is given.
/// </summary>
public class DatasetInitializerTests : IDisposable
{
    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"chiro-init-tests-{Guid.NewGuid():N}.sqlite");

    // Never created: stands for a machine that has no source datasets.
    private readonly string _missingDataDir =
        Path.Combine(Path.GetTempPath(), $"chiro-no-source-data-{Guid.NewGuid():N}");

    private string ConnectionString => $"Data Source={_dbPath}";

    public void Dispose()
    {
        // Pooled connections keep the file handle open, which blocks deletion on Windows.
        using (var connection = new SqliteConnection(ConnectionString))
        {
            SqliteConnection.ClearPool(connection);
        }

        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }

    [Fact]
    public void Start_WithCompleteDataset_IsReadyWithoutRebuilding()
    {
        // Arrange: a dataset carrying the marker that ImportAll writes when it finishes
        CreateDatabase(zoneCount: 1, markComplete: true);
        var initializer = new DatasetInitializer(ConnectionString, _missingDataDir);

        // Act
        initializer.Start();

        // Assert
        initializer.IsReady.Should().BeTrue();
        initializer.Status.State.Should().Be(DatasetStatus.Ready);
        initializer.Status.Reason.Should().BeNull("nothing had to be rebuilt");
        CountZones().Should().Be(1, "a complete dataset must be left untouched");
    }

    [Fact]
    public async Task Start_WithEmptyDatabaseAndNoSourceData_ReportsTheFailure()
    {
        // Arrange: no database file at all
        var initializer = new DatasetInitializer(ConnectionString, _missingDataDir);

        // Act
        initializer.Start();
        await initializer.Completion;

        // Assert
        initializer.IsReady.Should().BeFalse();
        initializer.Status.State.Should().Be(DatasetStatus.Failed);
        initializer.Status.Reason.Should().Be(DatasetStatus.ReasonEmpty);
        initializer.Status.Error.Should().Contain(_missingDataDir);

        // The report the user copies must be enough to diagnose the failure remotely
        initializer.Status.ErrorDetails.Should()
            .Contain(nameof(DirectoryNotFoundException), "the exception type identifies the failure")
            .And.Contain("   at ", "a stack trace locates it")
            .And.Contain(_missingDataDir)
            .And.Contain("before the import started");
    }

    [Fact]
    public async Task Start_WithInterruptedImportAndNoSourceData_FailsAndKeepsTheExistingRows()
    {
        // Arrange: zones were written but the import never reached its end
        CreateDatabase(zoneCount: 2, markComplete: false);
        var initializer = new DatasetInitializer(ConnectionString, _missingDataDir);

        // Act
        initializer.Start();
        initializer.Status.State.Should().NotBe(DatasetStatus.Ready, "zones alone do not make a dataset");
        await initializer.Completion;

        // Assert
        initializer.Status.State.Should().Be(DatasetStatus.Failed);
        initializer.Status.Reason.Should().Be(DatasetStatus.ReasonIncomplete);
        CountZones().Should().Be(2, "the file must not be wiped when it cannot be rebuilt");
    }

    private void CreateDatabase(int zoneCount, bool markComplete)
    {
        using var db = new ChiroDbContext(ConnectionString);
        db.Database.EnsureCreated();

        var factory = new GeometryFactory(new PrecisionModel(), ChiroDbContext.Srid);
        for (var i = 0; i < zoneCount; i++)
        {
            db.EcologicalZones.Add(new EcologicalZone
            {
                Code = $"Z{i}",
                Name = $"Zone {i}",
                Type = ZoneType.Znieff1,
                Geometry = factory.CreatePoint(new Coordinate(600000 + i, 6500000))
            });
        }
        db.SaveChanges();

        if (markComplete)
        {
            db.Database.ExecuteSqlRaw("PRAGMA user_version = 1;");
        }
    }

    private int CountZones()
    {
        using var db = new ChiroDbContext(ConnectionString);
        return db.EcologicalZones.Count();
    }
}
