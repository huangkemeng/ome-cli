using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SJ.Node.Cli.Api.Primary.Entities.Bases;

namespace SJ.Node.Cli.Api.Primary.Entities;

public class Script : IEfDbEntity<Script>, IMainEntity
{
    public Script()
    {
        this.InitPropertyValues();
    }

    public static void ConfigureEntityMapping(EntityTypeBuilder<Script> builder)
    {
        builder.AutoConfigure();
        builder.Property(e => e.IsPublic)
            .HasDefaultValue(false);

        builder.Property(e => e.Content)
            .HasColumnType("nvarchar(max)");
    }

    public Guid Id { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset? UpdatedOn { get; set; }
    public Guid? UpdatedBy { get; set; }
    public Guid? CreatedBy { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public string? Platform { get; set; }
    public string? Label { get; set; }

    public bool AllowOthersViewContent { get; set; }

    public ScriptLanguageEnum Language { get; set; }
    public bool IsPublic { get; set; }
}

public enum ScriptLanguageEnum
{
    PowerShell,
    Shell,
    NodeJs,
    Dockerfile
}