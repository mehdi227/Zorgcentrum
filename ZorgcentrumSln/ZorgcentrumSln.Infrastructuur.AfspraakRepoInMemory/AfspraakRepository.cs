using ZorgcentrumSln.Buildingblocks.Exceptions;
using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;
using ZorgcentrumSln.Domain.Interfaces;

namespace ZorgcentrumSln.Infrastructuur.AfspraakRepoInMemory {
    public class AfspraakRepository : IAfspraakRepository {
        private HashSet<Afspraak> _afspraken = new() {

        };

        public IEnumerable<Afspraak?> GetAll() {
            return _afspraken;
        }

        public Afspraak? GetById(AfspraakId id) {
            Afspraak? afspraak = null;

            foreach (Afspraak a in _afspraken) {
                if (a.Id == id) {
                    afspraak = a;
                    break;
                }
            }

            return afspraak;
        }

        public void Insert(Afspraak? afspraak) {
            if (afspraak is null)
                throw new ArgumentNullException();

            if (_afspraken.Contains(afspraak)) {
                throw new InfrastructuurException("Een afspraak met hetzelfde Id bestaat al.");
            }

            if (!_afspraken.Add(afspraak)) {
                throw new InfrastructuurException("Afspraak kon niet toegevoegd worden.");
            }
        }

        public void Update(Afspraak afspraak) {
            Afspraak? oldAfspraak = GetById(afspraak.Id);

            if (oldAfspraak is null)
                throw new InfrastructuurException($"Afspraak werd niet teruggevonden. ({afspraak.Id.Value})");

            Delete(afspraak.Id);
            Insert(afspraak);
        }

        public void Delete(AfspraakId id) {
            Afspraak? oldAfspraak = GetById(id);

            if (oldAfspraak is null)
                throw new InfrastructuurException($"Afspraak werd niet teruggevonden, ({id.Value})");

            if (!_afspraken.Remove(oldAfspraak)) {
                throw new InfrastructuurException($"Afspraak kon niet verwijderd worden. ({id.Value})");
            }
        }
        public IEnumerable<Afspraak> GetByDepartment(AfdelingId id) {
            return _afspraken.Where(a => a.AfdelingId == id);
        }

        public IEnumerable<Afspraak> GetByArts(ArtsId artsId) {
            return _afspraken.Where(a => a.ArtsId == artsId);
        }

        public IEnumerable<Afspraak> GetByPatient(PatientId patientId) {
            return _afspraken.Where(a => a.PatientId == patientId);
        }
        public IEnumerable<Afspraak> GetToday() {
            DateTime vandaag = DateTime.Today;
            DateTime morgen = vandaag.AddDays(1);

            return _afspraken.Where(a =>
            a.DatumTijdStart >= vandaag &&
            a.DatumTijdStart < morgen);
        }

        public IEnumerable<Afspraak> GetInFuture() {
            return _afspraken.Where(a => a.DatumTijdStart > DateTime.Now);
        }

        public IEnumerable<Afspraak> GetInPast() {
            return _afspraken.Where(a => a.DatumTijdStart < DateTime.Now);
        }

        public IEnumerable<Afspraak> GetBetweenDates(DateOnly startDatum, DateOnly eindDatum) {
            return _afspraken.Where(a =>
            DateOnly.FromDateTime(a.DatumTijdStart) >= startDatum &&
            DateOnly.FromDateTime(a.DatumTijdStart) <= eindDatum);
        }
    }
}
