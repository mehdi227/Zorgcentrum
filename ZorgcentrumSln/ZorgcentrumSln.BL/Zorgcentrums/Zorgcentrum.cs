using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Zorgcentrums;

public class Zorgcentrum {
    public Zorgcentrum() { }
    public int ID { get; }
    public string Naam { get; set; }
    private readonly HashSet<AfdelingId> _afdelingen;
    public IReadOnlyCollection<AfdelingId> Afdelingen => _afdelingen.AsReadOnly();
}
