using ZorgcentrumSln.ApplicationServices.Dtos;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.ApplicationServices.Factories {
    internal class PatientDtoFactory {
        public static PatientDto CreatePersoonDto(Patient patient) {
            return new PatientDto(
                     patient.Id,
                     patient.Rrn,
                     patient.Birthdate,
                     patient.Naam,
                     patient.Voornaam);
        }
    }
}
