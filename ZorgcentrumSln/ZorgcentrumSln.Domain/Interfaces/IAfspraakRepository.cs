using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IAfspraakRepositoryReadOnly {
    Afspraak? GetById(AfspraakId id);
    IEnumerable<Afspraak> GetAll();
    IEnumerable<Afspraak> GetByDepartment(AfdelingId id);
    IEnumerable<Afspraak> GetByArts(ArtsId artsId);
    IEnumerable<Afspraak> GetByPatient(PatientId patientId);
    IEnumerable<Afspraak> GetToday();
    IEnumerable<Afspraak> GetInFuture();
    IEnumerable<Afspraak> GetInPast();
    IEnumerable<Afspraak> GetBetweenDates(DateOnly startDatum, DateOnly eindDatum);
}

public interface IAfspraakRepository : IAfspraakRepositoryReadOnly {
    void Insert(Afspraak afspraak);
    void Update(Afspraak afspraak);
    void Delete(AfspraakId id);
}
