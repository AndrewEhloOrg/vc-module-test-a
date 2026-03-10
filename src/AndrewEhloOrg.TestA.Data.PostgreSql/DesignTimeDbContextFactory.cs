using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestA.Data.Repositories;

namespace AndrewEhloOrg.TestA.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestADbContext>
{
    public TestADbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestADbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestADbContext(builder.Options);
    }
}
