// File: backend/OrderMind.Tests/Helpers/SqlTestDatabase.cs
// Owner: Mehreen
// Tests that need a REAL database (transactions, check constraints) use a separate
// test database on your own SQL Server. It is created fresh when the tests start and
// deleted when they finish. Your real OrderMindDev database is never touched.
//
// The server name below is YOUR laptop's. A teammate with another server name sets an
// environment variable instead of changing this file:
//   $env:ORDERMIND_TEST_SERVER = "localhost\SQLEXPRESS"

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Tests.Helpers;

public abstract class SqlTestDatabase : IDisposable
{
    private const string DefaultServer = @"localhost\MSSQLSERVER01";
    private static int _nextBusinessId = 1000;

    private readonly DbContextOptions<AppDbContext> _options;

    protected SqlTestDatabase(string databaseName)
    {
        string server = Environment.GetEnvironmentVariable("ORDERMIND_TEST_SERVER") ?? DefaultServer;
        string connection = $"Server={server};Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True";

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection)
            .Options;

        using AppDbContext db = CreateContext();
        db.Database.EnsureDeleted();   // start from an empty database
        db.Database.EnsureCreated();   // build all tables from the entity configurations
    }

    // A NEW context each time, so checks read from the database, not from memory.
    public AppDbContext CreateContext() => new(_options);

    // Each test uses its own business, so tests never see each other's data.
    public static int NewBusinessId() => Interlocked.Increment(ref _nextBusinessId);

    public void Dispose()
    {
        using AppDbContext db = CreateContext();
        db.Database.EnsureDeleted();
    }
}

// A fixed "logged in" business for tests.
public sealed class TestCurrentUser : ICurrentUser
{
    public TestCurrentUser(int businessId) => BusinessId = businessId;
    public int BusinessId { get; }
}
