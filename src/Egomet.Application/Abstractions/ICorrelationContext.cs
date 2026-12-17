namespace Egomet.Application.Abstractions;

public interface ICorrelationContext
{
    string? CorrelationId { get; }
    void Set(string correlationId);
    void Reset();
}
