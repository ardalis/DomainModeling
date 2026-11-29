namespace DomainModeling.Web.Tests.Infrastructure;

/// <summary>
/// For tests that redirect the process-wide <see cref="Console.Out"/>; they must not run in parallel with each other.
/// </summary>
[CollectionDefinition(nameof(ConsoleCapture), DisableParallelization = true)]
public class ConsoleCapture;
