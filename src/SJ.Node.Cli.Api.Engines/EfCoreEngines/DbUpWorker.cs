using Autofac;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SJ.Node.Cli.Api.Infrastructure.EfCore;
using SJ.Node.Cli.Api.Infrastructure.MD5Tools;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Engines.EfCoreEngines;

public class DbUpWorker : IHostedService
{
    private readonly ILifetimeScope lifetimeScope;

    public DbUpWorker(ILifetimeScope lifetimeScope)
    {
        this.lifetimeScope = lifetimeScope;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = lifetimeScope.BeginLifetimeScope();
        await using var dbContext = scope.Resolve<SqlDbContext>();
        var connectString = dbContext.Database.GetConnectionString();
        if (!string.IsNullOrWhiteSpace(connectString))
        {
            if (await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                var migrations = dbContext.Database.GetMigrations();
                if (migrations.Any())
                {
                    await dbContext.Database.MigrateAsync(cancellationToken);
                }

                var userSet = dbContext.Set<User>();
                var matt = await userSet.FirstOrDefaultAsync(e => e.Username == "matt.h", cancellationToken);
                if (matt is null)
                {
                    var mattId = Guid.NewGuid();
                    var password = MD5EncryptionUtil.GetMD5Hash("888888");
                    var newMatt = new User()
                    {
                        Id = mattId,
                        Enable = true,
                        CreatedBy = mattId,
                        Password = password,
                        Username = "matt.h",
                        CreatedOn = DateTimeOffset.Now,
                    };
                    await userSet.AddAsync(newMatt, cancellationToken);
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}