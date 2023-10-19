using Autofac;

namespace SJ.Node.Cli.Api.UnitTests;

public static class TestEnvironmentCache
{
    public static ILifetimeScope? LifetimeScope { get; set; }
}