

using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain;
using ZorgcentrumSln.Domain.Interfaces;

namespace ZorgcentumSln.Infrastructuur.AfdelingRepoInMemory {
    public class AfdelingRepository : IAfdelingRepository {
        private HashSet<Afdeling> _afdelingen = new HashSet<Afdeling> {

        };
        public Afdeling? GetById(AfdelingId id) {
            throw new NotImplementedException();
        }
        public IEnumerable<Afdeling> GetAll() {
            throw new NotImplementedException();
        }
        public void Insert(Afdeling afdeling) {
            throw new NotImplementedException();
        }
        public void Update(Afdeling afdeling) {
            throw new NotImplementedException();
        }
        public void Delete(AfdelingId id) {
            throw new NotImplementedException();
        }
    }
}
