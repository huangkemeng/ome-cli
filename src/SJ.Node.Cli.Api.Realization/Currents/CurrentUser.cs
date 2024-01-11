using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Currents;

[AsType(LifetimeEnum.Scope)]
public class CurrentUser : ICurrent<User>
{
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly DbSet<User> userSet;

    public CurrentUser(IHttpContextAccessor httpContextAccessor, DbSet<User> userSet)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.userSet = userSet;
    }

    public async Task<User?> QueryAsync(CancellationToken cancellationToken = default)
    {
        var userId = await GetCurrentUserIdAsync();
        return await userSet.FirstOrDefaultAsync(e => e.Id == userId, cancellationToken);
    }

    public async Task<Guid?> GetCurrentUserIdAsync()
    {
        if (httpContextAccessor.HttpContext?.User.Identity is { IsAuthenticated: true })
        {
            var userId = httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is not null)
            {
                return await ValueTask.FromResult(Guid.Parse(userId));
            }
        }

        return null;
    }
}