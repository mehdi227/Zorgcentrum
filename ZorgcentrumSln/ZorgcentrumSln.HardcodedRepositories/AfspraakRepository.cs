using ZorgcentrumSln.BL.Afspraken;
using ZorgcentrumSln.BL.Interfaces;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.HardcodedRepositories {
    public class AfspraakRepository : IAfspraakRepository {
        public bool Delete(AfspraakId? id) {
            throw new NotImplementedException();
        }

        public IEnumerable<Afspraak?> GetAll() {
            throw new NotImplementedException();
        }

        public Afspraak? GetById(AfspraakId id) {
            throw new NotImplementedException();
        }

        public bool Insert(Afspraak? afspraak) {
            throw new NotImplementedException();
        }

        public bool Update(Afspraak? afspraak) {
            throw new NotImplementedException();
        }
    }
}
