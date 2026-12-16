using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IArtsReposityReadOnly {
    Arts? GetById(PersoonId id);

    IEnumerable<Arts> GetAll();
}

public interface IArtsRepository : IArtsReposityReadOnly {
    void Insert(Arts arts);
    void Update(Arts arts);
    void Delete(PersoonId id);
}
