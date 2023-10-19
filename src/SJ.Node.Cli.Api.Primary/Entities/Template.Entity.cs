using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SJ.Node.Cli.Api.Primary.Entities.Bases;

namespace SJ.Node.Cli.Api.Primary.Entities;

public class Template : IEfDbEntity<Template>, IMainEntity
{
    public Template()
    {
        this.InitPropertyValues();
    }

    public static void ConfigureEntityMapping(EntityTypeBuilder<Template> builder)
    {
        builder.AutoConfigure();
        builder.Property(e => e.IsPublic)
            .HasDefaultValue(false);
    }

    public Guid Id { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset? UpdatedOn { get; set; }
    public Guid? UpdatedBy { get; set; }
    public Guid? CreatedBy { get; set; }
    public string Name { get; set; }
    public string GitUrl { get; set; }
    public string? Replaced { get; set; }
    public string? SetupScriptFileName { get; set; }
    public string Label { get; set; }
    public bool IsPublic { get; set; }
}