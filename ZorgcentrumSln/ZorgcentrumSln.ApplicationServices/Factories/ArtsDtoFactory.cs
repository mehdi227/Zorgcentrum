using ZorgcentrumSln.ApplicationServices.Dtos;
using ZorgcentrumSln.Domain.Personen;

namespace ZorgcentrumSln.ApplicationServices.Factories {
    internal class ArtsDtoFactory {
        public static ArtsDto CreatePersoonDto(Arts arts) {
            return new ArtsDto(
                     arts.Id,
                     arts.Rrn,
                     arts.Birthdate,
                     arts.Naam,
                     arts.Voornaam,
                     arts.Specialisatie,
                     arts.RizivNr);
        }
    }
}
