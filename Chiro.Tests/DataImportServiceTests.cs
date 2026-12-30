using Chiro.App.Data;
using Chiro.App.Models;
using Chiro.App.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Chiro.Tests;

[Collection("Database collection")]
public class DataImportServiceTests : IClassFixture<SqliteFixture>, IAsyncLifetime
{
    private readonly SqliteFixture _fixture;
    private string _tempDataDir = null!;

    public DataImportServiceTests(SqliteFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        _tempDataDir = Path.Combine(Path.GetTempPath(), "ChiroTests_" + Guid.NewGuid());
        Directory.CreateDirectory(_tempDataDir);

        // The database is shared with the other test classes, which insert taxons
        // under the same CD_NOMs (a unique key), so start from empty tables.
        await using var db = _fixture.CreateDbContext();
        db.ZoneSpecies.RemoveRange(db.ZoneSpecies);
        db.TaxonStatuses.RemoveRange(db.TaxonStatuses);
        db.Taxons.RemoveRange(db.Taxons);
        await db.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        if (Directory.Exists(_tempDataDir))
        {
            Directory.Delete(_tempDataDir, true);
        }
        await Task.CompletedTask;
    }

    [Fact]
    public async Task ImportTaxref_WithReferencedCdNoms_InsertsOnlyReferencedTaxons()
    {
        // Arrange
        await using var db = _fixture.CreateDbContext();
        var service = new DataImportService(db, _tempDataDir);
        
        // The importer reads the TAXREF v18 layout: the taxon table, plus the
        // vernacular name table whose French entry overrides NOM_VERN.
        var taxrefDir = Path.Combine(_tempDataDir, "TAXREF_v18_2025");
        Directory.CreateDirectory(taxrefDir);

        File.WriteAllText(Path.Combine(taxrefDir, "TAXREFv18.txt"),
            "CD_NOM\tCD_REF\tLB_NOM\tNOM_VERN\tRANG\tGROUP1_INPN\tGROUP2_INPN\n" +
            "123\t123\tLynx lynx\tLynx\tES\tChordés\tMammifères\n" +
            "456\t456\tRana temporaria\tGrenouille rousse\tES\tChordés\tAmphibiens\n" +
            "999\t999\tIgnore me\t\tES\tChordés\tOiseaux\n");

        File.WriteAllText(Path.Combine(taxrefDir, "TAXVERNv18.txt"),
            "CD_NOM\tLB_VERN\tLANGUE\n" +
            "123\tEurasian Lynx\tAnglais\n" +
            "123\tLynx boréal\tFrançais\n" +
            "999\tIgnoré\tFrançais\n");

        var referencedCdNoms = new HashSet<int> { 123, 456 };

        // Act: ImportTaxref is private, so it is called through reflection.
        var method = typeof(DataImportService).GetMethod("ImportTaxref", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var result = (Dictionary<int, int>)method!.Invoke(service, new object[] { referencedCdNoms })!;

        // Assert
        result.Keys.Should().BeEquivalentTo(new[] { 123, 456 }, "only referenced CD_NOMs are imported");

        await using var verify = _fixture.CreateDbContext();
        var taxons = verify.Taxons.Where(t => t.CdNom == 123 || t.CdNom == 456 || t.CdNom == 999)
            .ToDictionary(t => t.CdNom);

        taxons.Keys.Should().BeEquivalentTo(new[] { 123, 456 });
        taxons[123].Id.Should().Be(result[123]);
        taxons[123].ScientificName.Should().Be("Lynx lynx");
        taxons[123].VernacularName.Should().Be("Lynx boréal", "the French TAXVERN name overrides NOM_VERN");
        taxons[123].Group2Inpn.Should().Be("Mammifères");
        taxons[456].VernacularName.Should().Be("Grenouille rousse", "NOM_VERN is kept when TAXVERN has no entry");
    }
}
