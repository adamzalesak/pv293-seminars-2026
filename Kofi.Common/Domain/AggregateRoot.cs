namespace Kofi.Common.Domain;

// The entry point of a consistency boundary. Everything inside it is loaded,
// changed and saved together, and other aggregates refer to it by Id.
public abstract class AggregateRoot
{
    // Domain events: facts the aggregate decided, named in the past tense.
    // Wolverine publishes them with the transaction that saves the aggregate.
    private readonly List<object> _domainEvents = new();

    public Guid Id { get; protected set; }

    // Persistence moves it on whenever any part of the aggregate changes; the
    // domain itself never touches it.
    public int Version { get; private set; }

    public IReadOnlyList<object> DomainEvents => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void Raise(object domainEvent) => _domainEvents.Add(domainEvent);
}
