using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain;

public class Zorgcentrum {
    public Zorgcentrum(ZorgcentrumId id) {
        Id = id;
    }
    public ZorgcentrumId Id { get; }
    public string? Naam { get; set; }
    private readonly HashSet<AfdelingId> _afdelingen;
    public IReadOnlyCollection<AfdelingId> Afdelingen => _afdelingen.AsReadOnly();
}
