using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IPatientReposityReadOnly {
    Patient? GetById(PersoonId id);

    IEnumerable<Patient> GetAll();
}

public interface IPatientRepository : IPatientReposityReadOnly {
    void Insert(Patient patient);
    void Update(Patient patient);
    void Delete(PersoonId id);
}

