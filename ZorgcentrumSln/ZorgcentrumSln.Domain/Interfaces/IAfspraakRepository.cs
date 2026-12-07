using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain.Interfaces;

public interface IAfspraakRepositoryReadOnly {
    Afspraak? GetById(AfspraakId id);
    IEnumerable<Afspraak> GetAll();
    IEnumerable<Afspraak> GetByDepartment(AfdelingId id);
    IEnumerable<Afspraak> GetByArts(RizivNr rizivNr);
    IEnumerable<Afspraak> GetByPatient(RijksRegisterNr rrn);
    IEnumerable<Afspraak> GetToday();
    IEnumerable<Afspraak> GetInFuture();
    IEnumerable<Afspraak> GetInPast();
    IEnumerable<Afspraak> GetBetweenDates(DateOnly startDatum, DateOnly eindDatum);
}

public interface IAfspraakRepository : IAfspraakRepositoryReadOnly {
    public bool Insert(Afspraak afspraak);
    public bool Update(Afspraak afspraak);
    public bool Delete(AfspraakId id);
}
