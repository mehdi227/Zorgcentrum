using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain.DomainServices {
    public class AfspraakDomainService {
        public Result ValideerAfspraak(
        Afspraak afspraak,
        bool artsIngeschreven,
        bool patientIngeschreven,
        bool artsHeeftOverlap,
        bool patientHeeftOverlap,
        bool patientHeeftAfspraakBijArts) {
            List<Error> errors = new();

            if (!artsIngeschreven)
                errors.Add(Error.Create(
                    "De arts is niet ingeschreven op deze afdeling."));

            if (!patientIngeschreven)
                errors.Add(Error.Create(
                    "De patiënt is niet ingeschreven op deze afdeling."));

            if (artsHeeftOverlap)
                errors.Add(Error.Create(
                    "De arts heeft al een afspraak die overlapt in tijd."));

            if (patientHeeftOverlap)
                errors.Add(Error.Create(
                    "De patiënt heeft al een afspraak die overlapt in tijd."));

            if (patientHeeftAfspraakBijArts)
                errors.Add(Error.Create(
                    "Een patiënt mag maar één afspraak hebben bij dezelfde arts op dezelfde dag."));

            return errors.Any()
                ? Result.Failure(errors)
                : Result.Success();
        }
    }
}
