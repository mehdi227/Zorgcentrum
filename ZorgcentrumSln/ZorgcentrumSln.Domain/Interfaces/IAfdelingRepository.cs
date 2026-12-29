using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IAfdelingRepositoryReadOnly {
    Afdeling? GetById(AfdelingId id);
    IEnumerable<Afdeling> GetAll();
}
public interface IAfdelingRepository : IAfdelingRepositoryReadOnly {
    void Insert(Afdeling afdeling);
    void Update(Afdeling afdeling);
    void Delete(AfdelingId id);
}
