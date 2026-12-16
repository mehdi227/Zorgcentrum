using ZorgcentrumSln.Buildingblocks.Exceptions;
using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Interfaces;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Infrastructuur.ArtsRepoInMemory {
    public class ArtsRepository : IArtsRepository {
        private HashSet<Arts> _artsen = new() {

        };

        public Arts? GetById(PersoonId id) {
            Arts? arts = null;

            foreach (Arts a in _artsen) {
                if (a.Id == id) {
                    arts = a;
                    break;
                }
            }

            return arts;
        }

        public IEnumerable<Arts?> GetAll() {
            return _artsen;
        }

        public void Insert(Arts? arts) {
            if (arts is null)
                throw new InfrastructuurException();

            _artsen.Add(arts);
        }

        public void Update(Arts? arts) {
            Arts? oldArts = GetById(arts.Id);

            if (oldArts is null)
                throw new InfrastructuurException();

            Delete(arts.Id);
            Insert(arts);
        }

        public void Delete(PersoonId id) {
            Arts? oldArts = GetById(id);

            if (oldArts is null)
                throw new InfrastructuurException();

            _artsen.Remove(oldArts);
        }
    }
}
