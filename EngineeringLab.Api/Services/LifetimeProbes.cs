
namespace EngineeringLab.Api.Services;

public class TransientProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class ScopedProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class SingletonProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}
