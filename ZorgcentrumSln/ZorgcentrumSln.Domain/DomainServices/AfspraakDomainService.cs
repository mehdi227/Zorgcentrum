using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Domain.Afspraken;

namespace ZorgcentrumSln.Domain.DomainServices {
    public class AfspraakDomainService {
        public Result ValideerGlobaleRegels(
        Afspraak nieuweAfspraak,
        IEnumerable<Afspraak> bestaandeAfspraken) {
            List<Error> errors = new();

            bool artsHeeftOverlap = bestaandeAfspraken.Any(a =>
                a.ArtsId == nieuweAfspraak.ArtsId &&
                Overlapt(a, nieuweAfspraak));

            bool patientHeeftOverlap = bestaandeAfspraken.Any(a =>
                a.PatientId == nieuweAfspraak.PatientId &&
                Overlapt(a, nieuweAfspraak));

            bool patientHeeftAfspraakBijArts =
                bestaandeAfspraken.Any(a =>
                    a.PatientId == nieuweAfspraak.PatientId &&
                    a.ArtsId == nieuweAfspraak.ArtsId &&
                    a.DatumTijdStart.Date ==
                        nieuweAfspraak.DatumTijdStart.Date);

            if (artsHeeftOverlap)
                errors.Add(Error.Create(
                    "De arts heeft al een overlappende afspraak."));

            if (patientHeeftOverlap)
                errors.Add(Error.Create(
                    "De patiënt heeft al een overlappende afspraak."));

            if (patientHeeftAfspraakBijArts)
                errors.Add(Error.Create(
                    "Een patiënt mag maar één afspraak hebben bij dezelfde arts op dezelfde dag."));

            return errors.Any()
                ? Result.Failure(errors)
                : Result.Success();
        }

        private bool Overlapt(Afspraak a, Afspraak b) {
            var eindeA = a.DatumTijdStart.AddMinutes(a.DuurMin);
            var eindeB = b.DatumTijdStart.AddMinutes(b.DuurMin);

            return a.DatumTijdStart < eindeB &&
                   b.DatumTijdStart < eindeA;
        }
    }
}
