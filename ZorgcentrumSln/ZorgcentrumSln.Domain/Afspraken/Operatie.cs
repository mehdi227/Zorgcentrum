using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Afspraken;

public class Operatie : Afspraak {
    public string Beschrijving { get; }

    public Operatie(
        AfspraakId id,
        DateTime datumTijdStart,
        int duurMin,
        AfdelingId afdelingId,
        PatientId patientId,
        ArtsId artsId,
        string beschrijving)
        : base(id, datumTijdStart, duurMin, afdelingId, patientId, artsId) {
        Beschrijving = beschrijving;
    }

    public static Result<Operatie> Create(
        AfspraakId id,
        DateTime datumTijdStart,
        int duurMin,
        AfdelingId afdelingId,
        PatientId patientId,
        ArtsId artsId,
        string beschrijving) 
    {
        List<Error> errors = new();

        var createcommons = GetValidationErrors(id, datumTijdStart, duurMin, afdelingId, patientId, artsId);
        if (createcommons.IsFailure) {
            errors.AddRange(createcommons.Errors);
        }

        if (!(duurMin >= 30)) {
            errors.Add(Error.Create("Een operatie heeft een duurtijd van minstens 30 minuten."));
        }

        if (string.IsNullOrWhiteSpace(beschrijving)) {
            errors.Add(Error.Create("De beschrijving mag niet leeg zijn."));
        }

        if (errors.Any()) {
            return Result<Operatie>.Failure(errors);
        }

        return Result<Operatie>.Success(new Operatie(id, datumTijdStart, duurMin, afdelingId, patientId, artsId, beschrijving));
    }
}
