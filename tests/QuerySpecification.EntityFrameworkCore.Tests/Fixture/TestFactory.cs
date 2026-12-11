using MartinCostello.SqlLocalDb;
using Microsoft.Data.SqlClient;
using Respawn;
using Testcontainers.MsSql;

namespace Tests.Fixture;

public class TestFactory : IAsyncLifetime
{
    // Flag to force using Docker SQL Server. Update it manually if you want to avoid localDb locally.
    private const bool _forceDocker = false;

    private SqlConnection _dbConnection = default!;
    private string _connectionString = default!;
    private Respawner _respawner = default!;
    private MsSqlContainer? _dbContainer = null;

    public DbContextOptions<TestDbContext> DbContextOptions { get; private set; } = default!;

    public Task ResetDatabase() => _respawner.ResetAsync(_dbConnection);

    public async ValueTask InitializeAsync()
    {
        using (var localDB = new SqlLocalDbApi())
        {
            if (_forceDocker || !localDB.IsLocalDBInstalled())
            {
                _dbContainer = CreateContainer();
                await _dbContainer.StartAsync();
                _connectionString = _dbContainer.GetConnectionString();
                _dbConnection = new SqlConnection(_connectionString);
            }
            else
            {
#if NET10_0
                var dbName = "QuerySpecificationTestsDB" + "_net10";
#else
                var dbName = "QuerySpecificationTestsDB" + "_net11";
#endif
                _connectionString = $"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog={dbName};Integrated Security=SSPI;TrustServerCertificate=True;";
                _dbConnection = new SqlConnection(_connectionString);
            }
        }

        Console.WriteLine($"Connection string: {_connectionString}");

        DbContextOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlServer(_connectionString, o => o.UseCompatibilityLevel(150)) // LocalDB may be SQL Server 2019, which lacks LEAST
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging()
            .Options;

        using var dbContext = new TestDbContext(DbContextOptions);

        //await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        await _dbConnection.OpenAsync();
        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            SchemasToInclude = ["dbo"],
        });

        await ResetDatabase();
    }

    public async ValueTask DisposeAsync()
    {
        if (_dbConnection is not null)
        {
            await _dbConnection.CloseAsync();
            await _dbConnection.DisposeAsync();
        }

        if (_dbContainer is not null)
        {
            await _dbContainer.StopAsync();
        }
        else
        {
            //using var dbContext = new TestDbContext(DbContextOptions);
            //await dbContext.Database.EnsureDeletedAsync();
        }

        GC.SuppressFinalize(this);
    }

    private static MsSqlContainer CreateContainer() =>
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("P@ssW0rd!")
            .Build();
}
