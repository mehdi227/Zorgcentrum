using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IPatientReposityReadOnly {
    Patient? GetById(PersoonId id);

    IEnumerable<Patient> GetAll();
}

public interface IPatientRepository : IPatientReposityReadOnly {
    bool Insert(Patient patient);
    bool Update(Patient patient);
    bool Delete(PersoonId id);
}

