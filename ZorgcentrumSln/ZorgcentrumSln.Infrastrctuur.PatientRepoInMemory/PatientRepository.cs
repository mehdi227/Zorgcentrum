using ZorgcentrumSln.Buildingblocks.Exceptions;
using ZorgcentrumSln.Buildingblocks.ValueObjects;
using ZorgcentrumSln.Domain.Interfaces;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.Infrastrctuur.PatientRepoInMemory {
    public class PatientRepository : IPatientRepository {
        private HashSet<Patient> _patienten = new() {

        };
        public Patient? GetById(PatientId id) {
            Patient? patient = null;

            foreach (Patient p in _patienten) {
                if (p.Id == id) {
                    patient = p;
                    break;
                }
            }

            return patient;
        }
        public IEnumerable<Patient> GetAll() {
            return _patienten;
        }
        public void Insert(Patient? patient) {
            if (patient is null)
                throw new ArgumentNullException();

            _patienten.Add(patient);
        }
        public void Update(Patient patient) {
            Patient? oldPatient = GetById(patient.Id);

            if (oldPatient is null)
                throw new InfrastructuurException("Fout bij updaten patient");

            Delete(patient.Id);
            Insert(patient);
        }
        public void Delete(PatientId id) {
            Patient? oldPatient = GetById(id);

            if (oldPatient is null)
                throw new InfrastructuurException("Fout bij deleten patient");

            _patienten.Remove(oldPatient);
        }
    }
}
