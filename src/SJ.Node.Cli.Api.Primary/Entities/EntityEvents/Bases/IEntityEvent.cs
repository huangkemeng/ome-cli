using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace SJ.Node.Cli.Api.Primary.Entities.EntityEvents.Bases;

public interface IEntityEvent
{
    Task Handle(EntityEntry entry, CancellationToken cancellationToken);
}