namespace SJ.Node.Cli.Api.Primary.Bases;

public interface ICurrent<TEntity>
{
    Task<TEntity?> QueryAsync(CancellationToken cancellationToken = default);
    Task<Guid?> GetCurrentUserIdAsync();
}