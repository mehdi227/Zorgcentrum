using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Afspraken;
using ZorgcentrumSln.Domain.Interfaces;

namespace ZorgcentrumSln.Infrastructuur.AfspraakRepoInMemory {
    public class AfspraakRepository : IAfspraakRepository {
        private HashSet<Afspraak> _afspraken = new() {

        };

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

        public IEnumerable<Afspraak?> GetAll() {
            return _afspraken;
        }

        public void Insert(Afspraak? afspraak) {
            if (afspraak is null)
                throw new ArgumentNullException();

            _afspraken.Add(afspraak);
        }

        public void Update(Afspraak? afspraak) {
            Afspraak? oldAfspraak = GetById(afspraak.Id);

            if (oldAfspraak is null)
                throw new ArgumentNullException();

            Delete(afspraak.Id);
            Insert(afspraak);
        }

        public void Delete(AfspraakId? id) {
            Afspraak? oldAfspraak = GetById(id);

            if (oldAfspraak is null)
                throw new ArgumentNullException();

            _afspraken.Remove(oldAfspraak);
        }
        public IEnumerable<Afspraak> GetByDepartment(AfdelingId id) {
            return _afspraken.Where(a => a.AfdelingId == id);
        }

        public IEnumerable<Afspraak> GetByArts(RizivNr rizivNr) {
            return _afspraken.Where(a => a.ArtsRizivNr == rizivNr);
        }

        public IEnumerable<Afspraak> GetByPatient(RijksRegisterNr rrn) {
            return _afspraken.Where(a => a.PatientRrn == rrn);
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
