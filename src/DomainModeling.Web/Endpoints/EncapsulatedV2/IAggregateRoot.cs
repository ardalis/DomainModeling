namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Marks the entity that is the single entry point for changes to its aggregate.
/// </summary>
// Rule 6 (The aggregate root guards its children): the marker makes the boundary explicit,
// and lets the architecture tests check that only roots have public behavior methods.
public interface IAggregateRoot;
