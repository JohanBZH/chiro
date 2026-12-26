using System.Runtime.InteropServices;
using Chiro.App.Data;

namespace Chiro.App.Services;

/// <summary>
/// Snapshot of the dataset state, served to the frontend through GET /api/status.
/// </summary>
/// <param name="State">One of <see cref="Ready"/>, <see cref="Rebuilding"/>, <see cref="Failed"/>.</param>
/// <param name="Reason">
/// Why a rebuild was needed: <see cref="ReasonEmpty"/> or <see cref="ReasonIncomplete"/>.
/// Null when the dataset was complete from the start.
/// </param>
/// <param name="Step">User-facing name of the import step in progress.</param>
/// <param name="Progress">Progress of the rebuild, from 0 to 1.</param>
/// <param name="Error">What went wrong, when <paramref name="State"/> is <see cref="Failed"/>.</param>
/// <param name="ErrorDetails">
/// Everything needed to diagnose the failure remotely: stack trace, failing step, paths,
/// runtime. Meant to be copied by the user and sent as is.
/// </param>
public record DatasetStatus(
    string State,
    string? Reason = null,
    string? Step = null,
    double Progress = 0,
    string? Error = null,
    string? ErrorDetails = null)
{
    public const string Ready = "ready";
    public const string Rebuilding = "rebuilding";
    public const string Failed = "failed";

    public const string ReasonEmpty = "empty";
    public const string ReasonIncomplete = "incomplete";
}

/// <summary>
/// Makes sure the database holds a complete dataset before the app queries it.
/// The check itself is immediate. A rebuild takes minutes, so it runs in the
/// background: the window can open and show the progress instead of the app
/// looking frozen (see DatabaseRebuildDialog.vue).
/// </summary>
public class DatasetInitializer
{
    private readonly string _connectionString;
    private readonly string _dataDir;

    // Replaced as a whole on every update, so readers on other threads always
    // see a consistent snapshot without locking.
    private volatile DatasetStatus _status = new(DatasetStatus.Rebuilding);

    public DatasetInitializer(string connectionString, string dataDir)
    {
        _connectionString = connectionString;
        _dataDir = dataDir;
    }

    public DatasetStatus Status => _status;

    /// <summary>True once the dataset can be queried.</summary>
    public bool IsReady => _status.State == DatasetStatus.Ready;

    /// <summary>
    /// Completes when the dataset is ready or the rebuild has failed.
    /// It never faults: a failure is reported through <see cref="Status"/>.
    /// </summary>
    public Task Completion { get; private set; } = Task.CompletedTask;

    /// <summary>
    /// Checks the dataset and, if it is empty or incomplete, starts rebuilding it
    /// in the background. Returns as soon as the check is done.
    /// </summary>
    public void Start()
    {
        bool interrupted;
        using (var db = new ChiroDbContext(_connectionString))
        {
            db.Database.EnsureCreated();
            Console.WriteLine("Database initialized successfully.");

            if (DataImportService.IsImportComplete(db))
            {
                Console.WriteLine($"Database already seeded: {db.EcologicalZones.Count()} zones, {db.Taxons.Count()} taxa.");
                _status = new DatasetStatus(DatasetStatus.Ready);
                return;
            }

            // No completion marker: a brand-new file, or an import that stopped
            // part-way. Zones are written first, so "some zones exist" proves nothing.
            interrupted = db.EcologicalZones.Any();
        }

        Console.WriteLine(interrupted
            ? "Incomplete dataset detected (a previous import never finished)."
            : "Empty database detected.");

        var reason = interrupted ? DatasetStatus.ReasonIncomplete : DatasetStatus.ReasonEmpty;
        _status = new DatasetStatus(DatasetStatus.Rebuilding, reason);
        Completion = Task.Factory.StartNew(() => Rebuild(reason), TaskCreationOptions.LongRunning);
    }

    private void Rebuild(string reason)
    {
        try
        {
            // Checked before anything is deleted: without the source data the
            // dataset cannot be rebuilt, so a partial one is left on disk.
            if (!Directory.Exists(_dataDir))
            {
                throw new DirectoryNotFoundException(
                    $"The source data directory was not found: {Path.GetFullPath(_dataDir)}. " +
                    "Set DataDirectory, or place a complete chiro.sqlite next to the executable.");
            }

            // Restart from an empty schema, so rows left by an interrupted run
            // can never be mixed into the new import.
            Console.WriteLine("Rebuilding the database from scratch — starting data import...");
            using var db = new ChiroDbContext(_connectionString);
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            var import = new DataImportService(db, _dataDir, progress =>
                _status = new DatasetStatus(DatasetStatus.Rebuilding, reason, progress.Label, progress.Fraction));
            import.ImportAll();

            _status = new DatasetStatus(DatasetStatus.Ready, reason, Progress: 1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Dataset] Rebuild failed: {ex}");

            // Keep the step and progress reached: where it stopped is half the diagnosis.
            var reached = _status;
            _status = reached with
            {
                State = DatasetStatus.Failed,
                Error = ex.Message,
                ErrorDetails = DescribeFailure(ex, reached)
            };
        }
    }

    /// <summary>
    /// Builds the report a user can copy from the failure dialog. It has to stand
    /// on its own: whoever reads it has no access to the machine it came from.
    /// </summary>
    private string DescribeFailure(Exception ex, DatasetStatus reached)
    {
        var step = reached.Step == null
            ? "before the import started"
            : $"{reached.Step} ({reached.Progress:P0})";

        return string.Join(Environment.NewLine,
            "Chiro - dataset rebuild failed",
            $"Date:        {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}",
            $"Version:     {typeof(DatasetInitializer).Assembly.GetName().Version}",
            $"System:      {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture}), .NET {Environment.Version}",
            $"Reason:      {reached.Reason}",
            $"Step:        {step}",
            $"Database:    {_connectionString}",
            $"Source data: {Path.GetFullPath(_dataDir)}",
            "",
            ex.ToString());
    }
}
