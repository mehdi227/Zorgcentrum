using ZorgcentrumSln.Buildingblocks.Results;
using ZorgcentrumSln.Buildingblocks.ValueObjects;

namespace ZorgcentrumSln.Domain.Afspraken;

public abstract class Afspraak {
    public AfspraakId Id { get; }
    public DateTime DatumTijdStart { get; }
    public int DuurMin { get; }
    public AfdelingId AfdelingId { get; }
    public PatientId PatientId { get; }
    public ArtsId ArtsId { get; }

    protected Afspraak(AfspraakId id, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId) {
        Id = id;
        DatumTijdStart = datumTijdStart;
        DuurMin = duurMin;
        AfdelingId = afdelingId;
        PatientId = patientId;
        ArtsId = artsId;
    }

    public static Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, AfdelingId AfdelingId, PatientId PatientId, ArtsId ArtsId)> GetValidationErrors(
        AfspraakId afspraakId, DateTime datumTijdStart, int duurMin, AfdelingId afdelingId, PatientId patientId, ArtsId artsId) {

        List<Error> errors = new();

        var createAfspraakId = AfspraakId.Create(afspraakId.Value);
        if (createAfspraakId.IsFailure) {
            errors.AddRange(createAfspraakId.Errors);
        }

        if (datumTijdStart > DateTime.Now) {
            errors.Add(Error.Create("start van afspraak mag niet in de toekomst liggen"));
        }

        if (duurMin < 0) {
            errors.Add(Error.Create("duur van afspraak mag niet negatief zijn"));
        }

        var createPatientIdResult = PatientId.Create(patientId.Value);
        if (createPatientIdResult.IsFailure) {
            errors.AddRange(createPatientIdResult.Errors);
        }

        var createArtsIdResult = ArtsId.Create(artsId.Value);
        if (createArtsIdResult.IsFailure) {
            errors.AddRange(createArtsIdResult.Errors);
        }

        var createAfdelingIdResult = AfdelingId.Create(afdelingId.Value);
        if (createAfdelingIdResult.IsFailure) {
            errors.AddRange(createAfdelingIdResult.Errors);
        }

        if (errors.Any()) {
            return Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, AfdelingId AfdelingId, PatientId PatientId, ArtsId ArtsId)>.Failure(errors);
        }
        return Result<(AfspraakId AfspraakID, DateTime DatumTijdStart, int DuurMin, AfdelingId AfdelingId, PatientId PatientId, ArtsId ArtsId)>.Success((afspraakId, datumTijdStart, duurMin, afdelingId, patientId, artsId));
    }

    public override bool Equals(object? obj) {
        return Equals(obj as Afspraak);
    }

    public bool Equals(Afspraak? other) {
        return other is not null &&
            this.Id == other.Id; //vergelijk op basis van de identiteit
    }
    public override int GetHashCode() {
        return Id.GetHashCode();
    }
}
