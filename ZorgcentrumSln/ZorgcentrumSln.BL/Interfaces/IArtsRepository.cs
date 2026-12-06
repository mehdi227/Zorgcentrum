using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IArtsReposityReadOnly {
    Arts? GetById(PersoonId id);

    IEnumerable<Arts> GetAll();
}

public interface IArtsRepository : IArtsReposityReadOnly {
    bool Insert(Arts arts);
    bool Update(Arts arts);
    bool Delete(PersoonId id);
}
