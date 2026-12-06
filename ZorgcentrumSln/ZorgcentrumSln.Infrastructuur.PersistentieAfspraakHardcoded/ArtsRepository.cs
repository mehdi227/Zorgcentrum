using ZorgcentrumSln.Domain.Interfaces;
using ZorgcentrumSln.Domain.Personen;
using ZorgcentrumSln.Buildingblocks.ValueObjects;


namespace ZorgcentrumSln.Infrastructuur.AfspraakRepoInMemory {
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

        public bool Insert(Arts? arts) {
            if (arts is null)
                throw new ArgumentNullException();

            return _artsen.Add(arts);
        }

        public bool Update(Arts? arts) {
            Arts? oldArts = GetById(arts.Id);

            if (oldArts is null)
                return false;

            Delete(arts.Id);
            Insert(arts);

            return true;
        }

        public bool Delete(PersoonId id) {
            Arts? oldArts = GetById(id);

            if (oldArts is null)
                return false;

            return _artsen.Remove(oldArts);
        }
    }
}
