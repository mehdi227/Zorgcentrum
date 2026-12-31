using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Afspraken {
    public class Consultatie : Afspraak {
        private Consultatie(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId)
            : base(id, datumTijdStart, duurMin, afdelingId, patientId, artsId) {

        }
        public static Result<Consultatie> Create(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId) {
            List<Error> errors = new();

            var createcommons = GetValidationErrors(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);
            if (createcommons.IsFailure) {
                errors.AddRange(createcommons.Errors);
            }

            if (!(duurMin >= 10)) {
                errors.Add(Error.Create("een consultatie heeft een duurtijd van minstens 10 minuten."));
            }

            if (errors.Any()) {
                return Result<Consultatie>.Failure(errors);
            }
            return Result<Consultatie>.Success(new Consultatie(id, datumTijdStart, duurMin, afdelingId, patientId, artsId));
        }
    }
}
